using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Meditate.Api.Data;
using Meditate.Api.DTOs.AI;
using Meditate.Api.DTOs.Scripture;
using Meditate.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Meditate.Api.Services;

public class AiService : IAiService
{
    private const string OpenAiModel = "gpt-4.1-mini";
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly AppDbContext _context;
    private readonly IBibleTextService _bibleTextService;
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public AiService(
        AppDbContext context,
        IBibleTextService bibleTextService,
        HttpClient httpClient,
        IConfiguration configuration)
    {
        _context = context;
        _bibleTextService = bibleTextService;
        _httpClient = httpClient;
        _apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY")
            ?? configuration["OpenAI:ApiKey"]
            ?? string.Empty;
    }

    public async Task<GenerateDayResponseDto?> GenerateDayAsync(string userId, GenerateDayRequestDto dto)
    {
        var meditation = await _context.DailyMeditations
            .Include(item => item.VerseSelections)
            .Include(item => item.JournalEntries)
            .Include(item => item.BiblePlanDay)
                .ThenInclude(planDay => planDay!.Readings)
            .FirstOrDefaultAsync(item => item.Id == dto.DailyMeditationId);

        if (meditation is null)
        {
            return null;
        }

        if (meditation.UserId != userId)
        {
            throw new UnauthorizedAccessException();
        }

        if (string.IsNullOrWhiteSpace(_apiKey))
        {
            throw new InvalidOperationException(
                "OpenAI API key is missing. Set OPENAI_API_KEY or OpenAI:ApiKey in configuration.");
        }

        var prompt = await BuildPromptAsync(meditation);
        var openAiResult = await RequestGeneratedDayAsync(prompt);

        var prayerSuggestions = openAiResult.PrayerSuggestions ?? new List<string>();
        var actionSuggestions = openAiResult.ActionSuggestions ?? new List<string>();

        meditation.AiSummary = openAiResult.Summary;
        meditation.AiPrayerSuggestionsJson = JsonSerializer.Serialize(prayerSuggestions, JsonOptions);
        meditation.AiActionSuggestionsJson = JsonSerializer.Serialize(actionSuggestions, JsonOptions);
        meditation.AiGeneratedAt = DateTime.UtcNow;
        meditation.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return new GenerateDayResponseDto
        {
            DailyMeditationId = meditation.Id,
            Summary = meditation.AiSummary ?? string.Empty,
            PrayerSuggestions = prayerSuggestions,
            ActionSuggestions = actionSuggestions,
            GeneratedAt = meditation.AiGeneratedAt
        };
    }

    private async Task<GeneratedDayResult> RequestGeneratedDayAsync(string prompt)
    {
        var requestBody = new
        {
            model = OpenAiModel,
            temperature = 0.7,
            response_format = new { type = "json_object" },
            messages = new[]
            {
                new
                {
                    // Policy
                    role = "system",
                    content = "You generate concise Christian meditation summaries plus practical prayer and action suggestions. Return valid JSON only."
                },
                new
                {
                    // Payload
                    role = "user",
                    content = prompt
                }
            }
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/chat/completions");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
        request.Content = new StringContent(
            JsonSerializer.Serialize(requestBody),
            Encoding.UTF8,
            "application/json");

        using var response = await _httpClient.SendAsync(request);
        var responseContent = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"OpenAI request failed: {responseContent}");
        }

        var completion = JsonSerializer.Deserialize<ChatCompletionResponse>(
            responseContent,
            JsonOptions);

        var content = completion?.Choices.FirstOrDefault()?.Message.Content;

        if (string.IsNullOrWhiteSpace(content))
        {
            throw new InvalidOperationException("OpenAI returned an empty response.");
        }

        var result = JsonSerializer.Deserialize<GeneratedDayResult>(
            content,
            JsonOptions);

        if (result is null)
        {
            throw new InvalidOperationException("Unable to parse OpenAI response.");
        }

        result.PrayerSuggestions ??= new List<string>();
        result.ActionSuggestions ??= new List<string>();

        return result;
    }

    private async Task<string> BuildPromptAsync(Models.DailyMeditation meditation)
    {
        var readings = meditation.BiblePlanDay?.Readings
            .OrderBy(reading => reading.SortOrder)
            .ToList() ?? new List<Models.BiblePlanDayReading>();

        var passageBlocks = new List<string>();

        foreach (var reading in readings)
        {
            var passageVerses = await _bibleTextService.GetPassageVersesAsync(
                reading.Book,
                reading.StartChapter,
                reading.StartVerse,
                reading.EndChapter,
                reading.EndVerse);

            if (passageVerses.Count == 0)
            {
                passageBlocks.Add($"{reading.ReferenceLabel}: No passage text available");
                continue;
            }

            passageBlocks.Add(
                string.Join(
                    Environment.NewLine,
                    passageVerses.Select(verse => $"{verse.ReferenceLabel}: {verse.Text}")));
        }

        var verses = meditation.VerseSelections
            .OrderBy(selection => selection.Id)
            .Take(5)
            .Select(selection =>
                $"{selection.ReferenceLabel}: {selection.VerseTextSnapshot ?? "No verse text provided"}")
            .ToList();

        var journals = meditation.JournalEntries
            .OrderBy(entry => entry.CreatedAt)
            .Take(3)
            .Select(entry => entry.Content)
            .ToList();

        var promptBuilder = new StringBuilder();
        promptBuilder.AppendLine("Generate one JSON object with this exact shape:");
        promptBuilder.AppendLine("{");
        promptBuilder.AppendLine("  \"summary\": \"string\",");
        promptBuilder.AppendLine("  \"prayerSuggestions\": [\"string\"],");
        promptBuilder.AppendLine("  \"actionSuggestions\": [\"string\"]");
        promptBuilder.AppendLine("}");
        promptBuilder.AppendLine("Rules: write one short summary, 2-3 prayer suggestions, and 2-3 action suggestions.");
        promptBuilder.AppendLine("Keep responses biblically grounded and practical.");
        promptBuilder.AppendLine();
        promptBuilder.AppendLine($"Plan day title: {meditation.BiblePlanDay?.Title ?? "None"}");
        promptBuilder.AppendLine($"Plan day theme: {meditation.BiblePlanDay?.Theme ?? "None"}");
        promptBuilder.AppendLine($"Plan readings: {FormatList(readings.Select(reading => reading.ReferenceLabel).ToList())}");
        promptBuilder.AppendLine("Passage text:");
        promptBuilder.AppendLine(FormatList(passageBlocks));
        promptBuilder.AppendLine($"Selected verses: {FormatList(verses)}");
        promptBuilder.AppendLine($"Journal entries: {FormatList(journals)}");

        return promptBuilder.ToString();
    }

    private static string FormatList(List<string> values)
    {
        return values.Count == 0
            ? "None"
            : string.Join(" | ", values);
    }

    private class ChatCompletionResponse
    {
        public List<ChatChoice> Choices { get; set; } = new();
    }

    private class ChatChoice
    {
        public ChatMessage Message { get; set; } = new();
    }

    private class ChatMessage
    {
        public string Content { get; set; } = string.Empty;
    }

    private class GeneratedDayResult
    {
        public string Summary { get; set; } = string.Empty;

        public List<string>? PrayerSuggestions { get; set; }

        public List<string>? ActionSuggestions { get; set; }
    }
}
