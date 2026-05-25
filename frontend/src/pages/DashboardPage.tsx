import AiReflectionCard from '../components/dashboard/AiReflectionCard';
import PlanSetupCard from '../components/dashboard/PlanSetupCard';
import PlanSummaryCard from '../components/dashboard/PlanSummaryCard';
import ScriptureCard from '../components/dashboard/ScriptureCard';
import JournalCard from '../components/journal/JournalCard';
import { useDashboardData } from '../hooks/useDashboardData';

function DashboardPage() {
  const {
    viewState,
    planState,
    scriptureState,
    journalState,
    aiState,
    actions,
  } = useDashboardData();

  const { isLoading, error, needsPlanSetup, planSetupMessage } = viewState;
  const {
    dashboard,
    meditation,
    plans,
    selectedPlanId,
    isAssigningPlan,
    assignError,
    assignSuccess,
  } = planState;
  const {
    scripture,
    isScriptureLoading,
    scriptureError,
    selectedVerseMap,
    isSavingVerseLabel,
    verseSelectionError,
  } = scriptureState;
  const {
    journalEntries,
    journalInput,
    isSavingJournal,
    journalError,
    journalSuccess,
  } = journalState;
  const { aiReflection, isGeneratingAi, aiError } = aiState;
  const {
    setSelectedPlanId,
    setJournalInput,
    handleAssignPlan,
    handleVerseClick,
    handleGenerateAiReflection,
    handleAddJournalEntry,
  } = actions;

  if (isLoading) {
    return (
      <div className="rounded-lg border border-slate-200 bg-white p-6 shadow-sm">
        <h1 className="text-3xl font-semibold text-slate-900">Dashboard</h1>
        <p className="mt-2 text-base text-slate-600">
          Loading today&apos;s plan...
        </p>
      </div>
    );
  }

  if (error) {
    return (
      <div className="space-y-4">
        <div className="rounded-lg border border-red-200 bg-red-50 p-6 shadow-sm">
          <h1 className="text-3xl font-semibold text-slate-900">Dashboard</h1>
          <p className="mt-2 text-base text-red-700">{error}</p>
        </div>
      </div>
    );
  }

  if (needsPlanSetup && !dashboard && !meditation) {
    return (
      <PlanSetupCard
        planSetupMessage={planSetupMessage}
        plans={plans}
        selectedPlanId={selectedPlanId}
        isAssigningPlan={isAssigningPlan}
        assignError={assignError}
        assignSuccess={assignSuccess}
        onSelectPlan={setSelectedPlanId}
        onAssignPlan={handleAssignPlan}
      />
    );
  }

  if (!dashboard || !meditation) {
    return (
      <div className="rounded-lg border border-slate-200 bg-white p-6 shadow-sm">
        <h1 className="text-3xl font-semibold text-slate-900">Dashboard</h1>
        <p className="mt-2 text-base text-slate-600">
          No dashboard data is available right now.
        </p>
      </div>
    );
  }

  return (
    <div className="space-y-6">
      <PlanSummaryCard
        biblePlanName={dashboard.biblePlanName}
        currentDayNumber={dashboard.currentDayNumber}
        todayTheme={
          dashboard.theme ?? meditation.planDayTheme ?? 'No theme for today.'
        }
      />

      <ScriptureCard
        isScriptureLoading={isScriptureLoading}
        scriptureError={scriptureError}
        scripture={scripture}
        selectedVerseMap={selectedVerseMap}
        isSavingVerseLabel={isSavingVerseLabel}
        verseSelectionError={verseSelectionError}
        onVerseClick={handleVerseClick}
      />

      <JournalCard
        journalEntries={journalEntries}
        journalInput={journalInput}
        isSavingJournal={isSavingJournal}
        journalError={journalError}
        journalSuccess={journalSuccess}
        onJournalInputChange={setJournalInput}
        onAddJournalEntry={handleAddJournalEntry}
      />

      <AiReflectionCard
        isGeneratingAi={isGeneratingAi}
        aiError={aiError}
        aiReflection={aiReflection}
        onGenerateAiReflection={handleGenerateAiReflection}
      />
    </div>
  );
}

export default DashboardPage;
