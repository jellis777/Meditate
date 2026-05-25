import type { TodayScripture } from '../../types/scripture';

type ScriptureCardProps = {
  isScriptureLoading: boolean;
  scriptureError: string | null;
  scripture: TodayScripture | null;
  selectedVerseMap: Record<string, number>;
  isSavingVerseLabel: string | null;
  verseSelectionError: string | null;
  onVerseClick: (referenceLabel: string, verseText: string) => void;
};

function ScriptureCard({
  isScriptureLoading,
  scriptureError,
  scripture,
  selectedVerseMap,
  isSavingVerseLabel,
  verseSelectionError,
  onVerseClick,
}: ScriptureCardProps) {
  return (
    <div className="rounded-lg border border-slate-200 bg-white p-6 shadow-sm">
      <p className="text-base font-medium text-slate-500">
        Today&apos;s Scripture
      </p>

      {isScriptureLoading ? (
        <p className="mt-2 text-base text-slate-600">Loading scripture...</p>
      ) : scriptureError ? (
        <p className="mt-2 text-base text-red-700">{scriptureError}</p>
      ) : scripture ? (
        <div className="mt-3 space-y-4">
          <div>
            <p className="text-base font-medium text-slate-500">Reading plan</p>
            <h2 className="mt-1 text-3xl font-semibold text-slate-900">
              {scripture.title}
            </h2>
          </div>

          <div>
            {scripture.passages.length > 0 ? (
              <ul className="mt-3 space-y-4">
                {scripture.passages.map((passage) => (
                  <li
                    key={passage.referenceLabel}
                    className="rounded-xl border border-slate-200 bg-slate-50 px-5 py-4 shadow-sm"
                  >
                    <p className="text-lg font-semibold text-slate-900">
                      {passage.referenceLabel}
                    </p>

                    <div className="mt-4 space-y-3">
                      {passage.verses.map((verse) => {
                        const isSelected =
                          verse.referenceLabel in selectedVerseMap;
                        const isSaving =
                          isSavingVerseLabel === verse.referenceLabel;

                        return (
                          <button
                            key={verse.referenceLabel}
                            type="button"
                            onClick={() =>
                              onVerseClick(verse.referenceLabel, verse.text)
                            }
                            disabled={isSaving}
                            className={`w-full rounded-lg border px-4 py-4 text-left text-base leading-7 ${
                              isSelected
                                ? 'border-emerald-300 bg-emerald-50 text-emerald-900'
                                : 'border-slate-200 bg-white text-slate-700 hover:bg-slate-100'
                            } disabled:cursor-not-allowed disabled:opacity-80`}
                          >
                            <p className="text-base font-semibold text-slate-500">
                              {verse.referenceLabel}
                            </p>
                            <p className="mt-3 whitespace-pre-line text-lg leading-8">
                              {verse.text}
                            </p>
                            {isSaving ? (
                              <p className="mt-3 text-sm text-slate-500">
                                {verse.referenceLabel in selectedVerseMap
                                  ? 'Removing...'
                                  : 'Saving selection...'}
                              </p>
                            ) : null}
                          </button>
                        );
                      })}
                    </div>
                  </li>
                ))}
              </ul>
            ) : (
              <p className="mt-2 text-base text-slate-600">
                No scripture passages for today.
              </p>
            )}

            {verseSelectionError ? (
              <p className="mt-3 text-base text-red-700">
                {verseSelectionError}
              </p>
            ) : null}
          </div>
        </div>
      ) : (
        <p className="mt-2 text-base text-slate-600">
          No scripture data available for today.
        </p>
      )}
    </div>
  );
}

export default ScriptureCard;
