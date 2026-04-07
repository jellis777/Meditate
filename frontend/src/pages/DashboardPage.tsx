import axios from 'axios';
import { useCallback, useEffect, useState } from 'react';
import { assignPlan, getPlans } from '../api/plansApi';
import { getTodayDashboard } from '../api/dashboardApi';
import { getTodayMeditation } from '../api/meditationApi';
import { getTodayScripture } from '../api/scriptureApi';
import { generateAiReflection } from '../api/aiApi';
import {
  createVerseSelection,
  deleteVerseSelection,
  getVerseSelectionsByMeditation,
} from '../api/verseSelectionApi';
import type { GenerateAiDayResponse } from '../types/ai';
import type { TodayDashboard } from '../types/dashboard';
import type { TodayMeditation } from '../types/meditation';
import type { BiblePlan } from '../types/plans';
import type { TodayScripture } from '../types/scripture';

function DashboardPage() {
  const [dashboard, setDashboard] = useState<TodayDashboard | null>(null);
  const [meditation, setMeditation] = useState<TodayMeditation | null>(null);
  const [scripture, setScripture] = useState<TodayScripture | null>(null);
  const [plans, setPlans] = useState<BiblePlan[]>([]);
  const [selectedPlanId, setSelectedPlanId] = useState<number | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [isScriptureLoading, setIsScriptureLoading] = useState(true);
  const [scriptureError, setScriptureError] = useState<string | null>(null);
  const [isAssigningPlan, setIsAssigningPlan] = useState(false);
  const [assignError, setAssignError] = useState<string | null>(null);
  const [assignSuccess, setAssignSuccess] = useState<string | null>(null);
  const [selectedVerseMap, setSelectedVerseMap] = useState<
    Record<string, number>
  >({});
  const [isSavingVerseLabel, setIsSavingVerseLabel] = useState<string | null>(
    null,
  );
  const [verseSelectionError, setVerseSelectionError] = useState<string | null>(
    null,
  );
  const [aiReflection, setAiReflection] =
    useState<GenerateAiDayResponse | null>(null);
  const [isGeneratingAi, setIsGeneratingAi] = useState(false);
  const [aiError, setAiError] = useState<string | null>(null);

  function getErrorMessage(
    loadError: unknown,
    fallbackMessage: string,
  ): string {
    if (axios.isAxiosError(loadError)) {
      return typeof loadError.response?.data === 'string'
        ? loadError.response.data
        : fallbackMessage;
    }

    return fallbackMessage;
  }

  const loadDashboardData = useCallback(async () => {
    try {
      setIsLoading(true);
      setIsScriptureLoading(true);
      setError(null);
      setScriptureError(null);
      setAssignError(null);
      setAssignSuccess(null);
      setVerseSelectionError(null);
      setAiError(null);
      setAiReflection(null);
      setSelectedVerseMap({});

      const [dashboardResponse, meditationResponse] = await Promise.all([
        getTodayDashboard(),
        getTodayMeditation(),
      ]);

      setDashboard(dashboardResponse);
      setMeditation(meditationResponse);
      setAiReflection(
        meditationResponse.aiSummary
          ? {
              dailyMeditationId: meditationResponse.id,
              summary: meditationResponse.aiSummary,
              prayerSuggestions: meditationResponse.prayerSuggestions,
              actionSuggestions: meditationResponse.actionSuggestions,
              generatedAt: meditationResponse.aiGeneratedAt,
            }
          : null,
      );

      try {
        const savedSelections = await getVerseSelectionsByMeditation(
          meditationResponse.id,
        );

        const selectedMap = savedSelections.reduce<Record<string, number>>(
          (current, selection) => {
            current[selection.referenceLabel] = selection.id;
            return current;
          },
          {},
        );

        setSelectedVerseMap(selectedMap);
      } catch (selectionLoadError) {
        setSelectedVerseMap({});
        setVerseSelectionError(
          getErrorMessage(
            selectionLoadError,
            'Unable to load saved verse selections.',
          ),
        );
      }

      try {
        const scriptureResponse = await getTodayScripture();
        setScripture(scriptureResponse);
      } catch (scriptureLoadError) {
        setScripture(null);
        setScriptureError(
          getErrorMessage(
            scriptureLoadError,
            'Unable to load scripture for today.',
          ),
        );
      }

      setPlans([]);
      setSelectedPlanId(null);
    } catch (loadError) {
      const message = getErrorMessage(
        loadError,
        'Unable to load your dashboard.',
      );

      setError(message);
      setScripture(null);
      setAiReflection(null);
      setSelectedVerseMap({});

      if (message === 'No active plan found for this user.') {
        try {
          const availablePlans = await getPlans();
          setPlans(availablePlans);

          if (availablePlans.length > 0) {
            setSelectedPlanId(availablePlans[0].id);
          }
        } catch {
          setAssignError('Unable to load plans. Please try again.');
        }
      }
    } finally {
      setIsLoading(false);
      setIsScriptureLoading(false);
    }
  }, []);

  useEffect(() => {
    void loadDashboardData();
  }, [loadDashboardData]);

  const handleAssignPlan = async () => {
    if (!selectedPlanId) {
      setAssignError('Please select a plan first.');
      return;
    }

    try {
      setIsAssigningPlan(true);
      setAssignError(null);
      setAssignSuccess(null);

      const today = new Date().toISOString().split('T')[0];

      await assignPlan({
        biblePlanId: selectedPlanId,
        startDate: today,
      });

      setAssignSuccess('Plan assigned successfully. Loading your dashboard...');

      await loadDashboardData();
    } catch (assignPlanError) {
      if (axios.isAxiosError(assignPlanError)) {
        const message =
          typeof assignPlanError.response?.data === 'string'
            ? assignPlanError.response.data
            : 'Unable to assign this plan. Please try again.';

        setAssignError(message);
      } else {
        setAssignError('Unable to assign this plan. Please try again.');
      }
    } finally {
      setIsAssigningPlan(false);
    }
  };

  const handleVerseClick = async (
    referenceLabel: string,
    verseText: string,
  ) => {
    if (!meditation) {
      setVerseSelectionError(
        'A daily meditation is required before selecting verses.',
      );
      return;
    }

    const existingId = selectedVerseMap[referenceLabel];

    try {
      setIsSavingVerseLabel(referenceLabel);
      setVerseSelectionError(null);

      if (existingId !== undefined) {
        await deleteVerseSelection(existingId);
        setSelectedVerseMap((current) => {
          const next = { ...current };
          delete next[referenceLabel];
          return next;
        });
      } else {
        const saved = await createVerseSelection({
          dailyMeditationId: meditation.id,
          referenceLabel,
          verseTextSnapshot: verseText,
        });
        setSelectedVerseMap((current) => ({
          ...current,
          [referenceLabel]: saved.id,
        }));
      }
    } catch (saveError) {
      setVerseSelectionError(
        getErrorMessage(saveError, 'Unable to update that verse selection.'),
      );
    } finally {
      setIsSavingVerseLabel(null);
    }
  };

  const handleGenerateAiReflection = async () => {
    if (!meditation) {
      setAiError('A daily meditation is required before AI generation.');
      return;
    }

    try {
      setIsGeneratingAi(true);
      setAiError(null);

      const response = await generateAiReflection({
        dailyMeditationId: meditation.id,
      });

      setAiReflection(response);
    } catch (generationError) {
      setAiError(
        getErrorMessage(
          generationError,
          'Unable to generate an AI reflection right now.',
        ),
      );
    } finally {
      setIsGeneratingAi(false);
    }
  };

  if (isLoading) {
    return (
      <div className="rounded-lg border border-slate-200 bg-white p-6 shadow-sm">
        <h1 className="text-2xl font-semibold text-slate-900">Dashboard</h1>
        <p className="mt-2 text-sm text-slate-600">
          Loading today&apos;s plan...
        </p>
      </div>
    );
  }

  if (error) {
    const showPlanAssignment =
      error === 'No active plan found for this user.' && plans.length > 0;

    return (
      <div className="space-y-4">
        <div className="rounded-lg border border-red-200 bg-red-50 p-6 shadow-sm">
          <h1 className="text-2xl font-semibold text-slate-900">Dashboard</h1>
          <p className="mt-2 text-sm text-red-700">{error}</p>
        </div>

        {showPlanAssignment ? (
          <div className="rounded-lg border border-slate-200 bg-white p-6 shadow-sm">
            <h2 className="text-lg font-semibold text-slate-900">
              Choose a plan
            </h2>
            <p className="mt-1 text-sm text-slate-600">
              Select a plan to start today and load your dashboard.
            </p>

            <div className="mt-4 space-y-3">
              {plans.map((plan) => (
                <label
                  key={plan.id}
                  className="flex cursor-pointer items-start gap-3 rounded-md border border-slate-200 p-3"
                >
                  <input
                    type="radio"
                    name="plan"
                    value={plan.id}
                    checked={selectedPlanId === plan.id}
                    onChange={() => setSelectedPlanId(plan.id)}
                    className="mt-1"
                  />
                  <div>
                    <p className="text-sm font-medium text-slate-900">
                      {plan.name}
                    </p>
                    <p className="text-sm text-slate-600">{plan.description}</p>
                    <p className="mt-1 text-xs text-slate-500">
                      {plan.durationDays} days
                    </p>
                  </div>
                </label>
              ))}
            </div>

            {assignError ? (
              <p className="mt-4 text-sm text-red-700">{assignError}</p>
            ) : null}

            {assignSuccess ? (
              <p className="mt-4 text-sm text-emerald-700">{assignSuccess}</p>
            ) : null}

            <button
              type="button"
              onClick={handleAssignPlan}
              disabled={isAssigningPlan || !selectedPlanId}
              className="mt-4 rounded-md bg-slate-900 px-4 py-2 text-sm font-medium text-white hover:bg-slate-700 disabled:opacity-70"
            >
              {isAssigningPlan
                ? 'Assigning plan...'
                : 'Assign plan and continue'}
            </button>
          </div>
        ) : null}
      </div>
    );
  }

  if (!dashboard || !meditation) {
    return (
      <div className="rounded-lg border border-slate-200 bg-white p-6 shadow-sm">
        <h1 className="text-2xl font-semibold text-slate-900">Dashboard</h1>
        <p className="mt-2 text-sm text-slate-600">
          No dashboard data is available right now.
        </p>
      </div>
    );
  }

  return (
    <div className="space-y-6">
      <div className="rounded-lg border border-slate-200 bg-white p-6 shadow-sm">
        <p className="text-sm font-medium text-slate-500">Today&apos;s plan</p>
        <h1 className="mt-1 text-2xl font-semibold text-slate-900">
          {dashboard.biblePlanName}
        </h1>
        <div className="mt-4 grid gap-4 sm:grid-cols-2">
          <div>
            <p className="text-sm font-medium text-slate-500">Current day</p>
            <p className="mt-1 text-lg text-slate-900">
              Day {dashboard.currentDayNumber}
            </p>
          </div>
          <div>
            <p className="text-sm font-medium text-slate-500">Meditation ID</p>
            <p className="mt-1 text-lg text-slate-900">{meditation.id}</p>
          </div>
        </div>
      </div>

      <div className="rounded-lg border border-slate-200 bg-white p-6 shadow-sm">
        <p className="text-sm font-medium text-slate-500">
          Today&apos;s Scripture
        </p>

        {isScriptureLoading ? (
          <p className="mt-2 text-sm text-slate-600">Loading scripture...</p>
        ) : scriptureError ? (
          <p className="mt-2 text-sm text-red-700">{scriptureError}</p>
        ) : scripture ? (
          <div className="mt-3 space-y-4">
            <div>
              <p className="text-sm font-medium text-slate-500">Title</p>
              <h2 className="mt-1 text-xl font-semibold text-slate-900">
                {scripture.title}
              </h2>
            </div>

            <div>
              <p className="text-sm font-medium text-slate-500">Theme</p>
              <p className="mt-1 text-sm text-slate-700">
                {scripture.theme ?? 'No theme for today.'}
              </p>
            </div>

            <div>
              <p className="text-sm font-medium text-slate-500">Passages</p>
              {scripture.passages.length > 0 ? (
                <ul className="mt-3 space-y-3">
                  {scripture.passages.map((passage) => (
                    <li
                      key={passage.referenceLabel}
                      className="rounded-md border border-slate-200 bg-slate-50 px-4 py-3"
                    >
                      <p className="text-sm font-medium text-slate-900">
                        {passage.referenceLabel}
                      </p>

                      <div className="mt-3 space-y-2">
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
                                handleVerseClick(
                                  verse.referenceLabel,
                                  verse.text,
                                )
                              }
                              disabled={isSaving}
                              className={`w-full rounded-md border px-3 py-3 text-left text-sm ${
                                isSelected
                                  ? 'border-emerald-300 bg-emerald-50 text-emerald-900'
                                  : 'border-slate-200 bg-white text-slate-700 hover:bg-slate-100'
                              } disabled:cursor-not-allowed disabled:opacity-80`}
                            >
                              <p className="font-medium text-slate-900">
                                Verse {verse.verseNumber}
                              </p>
                              <p className="mt-1 text-xs text-slate-500">
                                {verse.referenceLabel}
                              </p>
                              <p className="mt-2 whitespace-pre-line">
                                {verse.text}
                              </p>
                              {isSaving ? (
                                <p className="mt-2 text-xs text-slate-500">
                                  {verse.referenceLabel in selectedVerseMap
                                    ? 'Removing...'
                                    : 'Saving selection...'}
                                </p>
                              ) : null}
                              {isSelected ? (
                                <p className="mt-2 text-xs text-emerald-700">
                                  Selected — click to deselect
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
                <p className="mt-2 text-sm text-slate-600">
                  No scripture passages for today.
                </p>
              )}

              {verseSelectionError ? (
                <p className="mt-3 text-sm text-red-700">
                  {verseSelectionError}
                </p>
              ) : null}
            </div>
          </div>
        ) : (
          <p className="mt-2 text-sm text-slate-600">
            No scripture data available for today.
          </p>
        )}
      </div>

      <div className="rounded-lg border border-slate-200 bg-white p-6 shadow-sm">
        <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
          <div>
            <p className="text-sm font-medium text-slate-500">AI Reflection</p>
            <p className="mt-1 text-sm text-slate-600">
              Generate a reflection from today&apos;s meditation and selected
              verses.
            </p>
          </div>

          <button
            type="button"
            onClick={handleGenerateAiReflection}
            disabled={isGeneratingAi}
            className="rounded-md bg-slate-900 px-4 py-2 text-sm font-medium text-white hover:bg-slate-700 disabled:cursor-not-allowed disabled:opacity-70"
          >
            {isGeneratingAi ? 'Generating...' : 'Generate AI Reflection'}
          </button>
        </div>

        {aiError ? (
          <p className="mt-4 text-sm text-red-700">{aiError}</p>
        ) : null}

        {aiReflection ? (
          <div className="mt-5 space-y-5">
            {aiReflection.generatedAt ? (
              <p className="text-xs text-slate-500">
                Last generated:{' '}
                {new Date(aiReflection.generatedAt).toLocaleString()}
              </p>
            ) : null}

            <div>
              <p className="text-sm font-medium text-slate-500">Summary</p>
              <p className="mt-2 rounded-md bg-slate-50 px-4 py-3 text-sm text-slate-700">
                {aiReflection.summary}
              </p>
            </div>

            <div>
              <p className="text-sm font-medium text-slate-500">
                Prayer suggestions
              </p>
              {aiReflection.prayerSuggestions.length > 0 ? (
                <ul className="mt-2 space-y-2">
                  {aiReflection.prayerSuggestions.map((suggestion) => (
                    <li
                      key={suggestion}
                      className="rounded-md bg-slate-50 px-4 py-3 text-sm text-slate-700"
                    >
                      {suggestion}
                    </li>
                  ))}
                </ul>
              ) : (
                <p className="mt-2 text-sm text-slate-600">
                  No prayer suggestions were returned.
                </p>
              )}
            </div>

            <div>
              <p className="text-sm font-medium text-slate-500">
                Action suggestions
              </p>
              {aiReflection.actionSuggestions.length > 0 ? (
                <ul className="mt-2 space-y-2">
                  {aiReflection.actionSuggestions.map((suggestion) => (
                    <li
                      key={suggestion}
                      className="rounded-md bg-slate-50 px-4 py-3 text-sm text-slate-700"
                    >
                      {suggestion}
                    </li>
                  ))}
                </ul>
              ) : (
                <p className="mt-2 text-sm text-slate-600">
                  No action suggestions were returned.
                </p>
              )}
            </div>
          </div>
        ) : null}
      </div>
    </div>
  );
}

export default DashboardPage;
