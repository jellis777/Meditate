import type { GenerateAiDayResponse } from '../../types/ai';

type AiReflectionCardProps = {
  isGeneratingAi: boolean;
  aiError: string | null;
  aiReflection: GenerateAiDayResponse | null;
  onGenerateAiReflection: () => void;
};

function AiReflectionCard({
  isGeneratingAi,
  aiError,
  aiReflection,
  onGenerateAiReflection,
}: AiReflectionCardProps) {
  return (
    <div className="rounded-lg border border-slate-200 bg-white p-6 shadow-sm">
      <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
        <div>
          <p className="text-2xl font-semibold text-slate-900">AI Reflection</p>
          <p className="mt-1 text-lg text-slate-700">
            Generate a reflection from today&apos;s meditation, selected verses,
            journal entries, and passage text.
          </p>
        </div>

        <button
          type="button"
          onClick={onGenerateAiReflection}
          disabled={isGeneratingAi}
          className="rounded-md bg-slate-900 px-4 py-2 text-base font-medium text-white hover:bg-slate-700 disabled:cursor-not-allowed disabled:opacity-70"
        >
          {isGeneratingAi ? 'Generating...' : 'Generate AI Reflection'}
        </button>
      </div>

      {aiError ? (
        <p className="mt-4 text-base text-red-700">{aiError}</p>
      ) : null}

      {aiReflection ? (
        <div className="mt-5 space-y-5">
          {aiReflection.generatedAt ? (
            <p className="text-sm text-slate-500">
              Last generated:{' '}
              {new Date(aiReflection.generatedAt).toLocaleString()}
            </p>
          ) : null}

          <div>
            <p className="text-base font-medium text-slate-500">Summary</p>
            <p className="mt-2 rounded-md bg-slate-50 px-4 py-3 text-lg leading-8 text-slate-700">
              {aiReflection.summary}
            </p>
          </div>

          <div>
            <p className="text-base font-medium text-slate-500">
              Prayer suggestions
            </p>
            {aiReflection.prayerSuggestions.length > 0 ? (
              <ul className="mt-2 space-y-2">
                {aiReflection.prayerSuggestions.map((suggestion) => (
                  <li
                    key={suggestion}
                    className="rounded-md bg-slate-50 px-4 py-3 text-base text-slate-700"
                  >
                    {suggestion}
                  </li>
                ))}
              </ul>
            ) : (
              <p className="mt-2 text-base text-slate-600">
                No prayer suggestions were returned.
              </p>
            )}
          </div>

          <div>
            <p className="text-base font-medium text-slate-500">
              Action suggestions
            </p>
            {aiReflection.actionSuggestions.length > 0 ? (
              <ul className="mt-2 space-y-2">
                {aiReflection.actionSuggestions.map((suggestion) => (
                  <li
                    key={suggestion}
                    className="rounded-md bg-slate-50 px-4 py-3 text-base text-slate-700"
                  >
                    {suggestion}
                  </li>
                ))}
              </ul>
            ) : (
              <p className="mt-2 text-base text-slate-600">
                No action suggestions were returned.
              </p>
            )}
          </div>
        </div>
      ) : null}
    </div>
  );
}

export default AiReflectionCard;
