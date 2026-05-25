import type { JournalEntry } from '../../types/journal';

type JournalCardProps = {
  journalEntries: JournalEntry[];
  journalInput: string;
  isSavingJournal: boolean;
  journalError: string | null;
  journalSuccess: string | null;
  onJournalInputChange: (value: string) => void;
  onAddJournalEntry: () => void;
};

function JournalCard({
  journalEntries,
  journalInput,
  isSavingJournal,
  journalError,
  journalSuccess,
  onJournalInputChange,
  onAddJournalEntry,
}: JournalCardProps) {
  return (
    <div className="rounded-lg border border-slate-200 bg-white p-6 shadow-sm">
      <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
        <div>
          <p className="text-2xl font-semibold text-slate-900">Journal</p>
          <p className="mt-1 text-lg text-slate-700">
            Add your thoughts so AI reflections can stay personal and specific.
          </p>
        </div>
        <p className="text-sm font-medium text-slate-500">
          {journalEntries.length} saved for today
        </p>
      </div>

      <div className="mt-4 space-y-3">
        <label
          htmlFor="journal-input"
          className="text-base font-medium text-slate-700"
        >
          Today&apos;s reflection
        </label>
        <textarea
          id="journal-input"
          value={journalInput}
          onChange={(event) => onJournalInputChange(event.target.value)}
          placeholder="What stood out to you today?"
          rows={4}
          className="w-full rounded-md border border-slate-300 bg-white px-3 py-2 text-base text-slate-800 outline-none ring-slate-900/20 transition focus:ring"
        />
        <div className="flex items-center gap-3">
          <button
            type="button"
            onClick={onAddJournalEntry}
            disabled={isSavingJournal}
            className="rounded-md bg-slate-900 px-4 py-2 text-base font-medium text-white hover:bg-slate-700 disabled:cursor-not-allowed disabled:opacity-70"
          >
            {isSavingJournal ? 'Saving...' : 'Save Journal Entry'}
          </button>
          {journalSuccess ? (
            <p className="text-base text-emerald-700">{journalSuccess}</p>
          ) : null}
        </div>
        {journalError ? (
          <p className="text-base text-red-700">{journalError}</p>
        ) : null}
      </div>

      {journalEntries.length > 0 ? (
        <ul className="mt-5 space-y-3">
          {journalEntries.slice(0, 5).map((entry) => (
            <li
              key={entry.id}
              className="rounded-md border border-slate-200 bg-slate-50 px-4 py-3"
            >
              <p className="text-sm text-slate-500">
                {new Date(entry.createdAt).toLocaleString()}
              </p>
              <p className="mt-2 whitespace-pre-line text-base text-slate-700">
                {entry.content}
              </p>
            </li>
          ))}
        </ul>
      ) : (
        <p className="mt-5 text-base text-slate-600">
          No journal entries yet for today.
        </p>
      )}
    </div>
  );
}

export default JournalCard;
