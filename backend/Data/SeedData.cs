using Meditate.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Meditate.Api.Data;

public static class SeedData
{
    public static async Task SeedPlansAsync(AppDbContext context)
    {
        if (await context.BiblePlans.AnyAsync())
        {
            return;
        }

        var plan = new BiblePlan
        {
            Name = "7 Day Sample Plan",
            Description = "A simple 7-day reading plan to help you begin a daily meditation habit.",
            DurationDays = 7,
            IsActive = true,
            Days = new List<BiblePlanDay>
            {
                new()
                {
                    DayNumber = 1,
                    Title = "In the Beginning",
                    Theme = "Creation",
                    Readings = new List<BiblePlanDayReading>
                    {
                        CreateReading(1, "Genesis", 1, null, 1, null, "Genesis 1"),
                        CreateReading(2, "Psalm", 8, null, 8, null, "Psalm 8")
                    }
                },
                new()
                {
                    DayNumber = 2,
                    Title = "Rooted in Wisdom",
                    Theme = "Delight in God's Word",
                    Readings = new List<BiblePlanDayReading>
                    {
                        CreateReading(1, "Psalm", 1, null, 1, null, "Psalm 1"),
                        CreateReading(2, "Proverbs", 3, 1, 3, 12, "Proverbs 3:1-12")
                    }
                },
                new()
                {
                    DayNumber = 3,
                    Title = "The Word and the Light",
                    Theme = "Jesus Revealed",
                    Readings = new List<BiblePlanDayReading>
                    {
                        CreateReading(1, "John", 1, 1, 1, 18, "John 1:1-18"),
                        CreateReading(2, "Isaiah", 9, 2, 9, 7, "Isaiah 9:2-7")
                    }
                },
                new()
                {
                    DayNumber = 4,
                    Title = "Trust in the Shepherd",
                    Theme = "Peace",
                    Readings = new List<BiblePlanDayReading>
                    {
                        CreateReading(1, "Psalm", 23, null, 23, null, "Psalm 23"),
                        CreateReading(2, "John", 10, 1, 10, 18, "John 10:1-18")
                    }
                },
                new()
                {
                    DayNumber = 5,
                    Title = "Strength for Today",
                    Theme = "Courage",
                    Readings = new List<BiblePlanDayReading>
                    {
                        CreateReading(1, "Joshua", 1, 1, 1, 9, "Joshua 1:1-9"),
                        CreateReading(2, "Philippians", 4, 4, 4, 13, "Philippians 4:4-13")
                    }
                },
                new()
                {
                    DayNumber = 6,
                    Title = "Prayer and Mercy",
                    Theme = "Seeking God",
                    Readings = new List<BiblePlanDayReading>
                    {
                        CreateReading(1, "Matthew", 6, 5, 6, 15, "Matthew 6:5-15"),
                        CreateReading(2, "Psalm", 103, 1, 103, 14, "Psalm 103:1-14")
                    }
                },
                new()
                {
                    DayNumber = 7,
                    Title = "Hope and New Life",
                    Theme = "Resurrection",
                    Readings = new List<BiblePlanDayReading>
                    {
                        CreateReading(1, "John", 20, 1, 20, 18, "John 20:1-18"),
                        CreateReading(2, "Romans", 8, 31, 8, 39, "Romans 8:31-39"),
                        CreateReading(3, "Revelation", 21, 1, 21, 5, "Revelation 21:1-5")
                    }
                }
            }
        };

        context.BiblePlans.Add(plan);
        await context.SaveChangesAsync();
    }

    private static BiblePlanDayReading CreateReading(
        int sortOrder,
        string book,
        int startChapter,
        int? startVerse,
        int? endChapter,
        int? endVerse,
        string referenceLabel)
    {
        return new BiblePlanDayReading
        {
            SortOrder = sortOrder,
            Book = book,
            StartChapter = startChapter,
            StartVerse = startVerse,
            EndChapter = endChapter,
            EndVerse = endVerse,
            ReferenceLabel = referenceLabel
        };
    }
}
