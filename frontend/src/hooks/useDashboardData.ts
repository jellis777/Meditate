import axios from 'axios';
import { useCallback, useEffect, useState } from 'react';
import { generateAiReflection } from '../api/aiApi';
import { getTodayDashboard } from '../api/dashboardApi';
import {
  createJournalEntry,
  getJournalEntriesByMeditation,
} from '../api/journalApi';
import { getTodayMeditation } from '../api/meditationApi';
import { assignPlan, getPlans } from '../api/plansApi';
import { getTodayScripture } from '../api/scriptureApi';
import {
  createVerseSelection,
  deleteVerseSelection,
  getVerseSelectionsByMeditation,
} from '../api/verseSelectionApi';
import type { GenerateAiDayResponse } from '../types/ai';
import type { TodayDashboard } from '../types/dashboard';
import type { JournalEntry } from '../types/journal';
import type { TodayMeditation } from '../types/meditation';
import type { BiblePlan } from '../types/plans';
import type { TodayScripture } from '../types/scripture';

function getErrorMessage(loadError: unknown, fallbackMessage: string): string {
  if (axios.isAxiosError(loadError)) {
    return typeof loadError.response?.data === 'string'
      ? loadError.response.data
      : fallbackMessage;
  }

  return fallbackMessage;
}

export function useDashboardData() {
  const [dashboard, setDashboard] = useState<TodayDashboard | null>(null);
  const [meditation, setMeditation] = useState<TodayMeditation | null>(null);
  const [scripture, setScripture] = useState<TodayScripture | null>(null);
  const [plans, setPlans] = useState<BiblePlan[]>([]);
  const [selectedPlanId, setSelectedPlanId] = useState<number | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [needsPlanSetup, setNeedsPlanSetup] = useState(false);
  const [planSetupMessage, setPlanSetupMessage] = useState<string | null>(null);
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
  const [journalEntries, setJournalEntries] = useState<JournalEntry[]>([]);
  const [journalInput, setJournalInput] = useState('');
  const [isSavingJournal, setIsSavingJournal] = useState(false);
  const [journalError, setJournalError] = useState<string | null>(null);
  const [journalSuccess, setJournalSuccess] = useState<string | null>(null);

  const loadDashboardData = useCallback(async () => {
    try {
      setIsLoading(true);
      setIsScriptureLoading(true);
      setError(null);
      setNeedsPlanSetup(false);
      setPlanSetupMessage(null);
      setScriptureError(null);
      setAssignError(null);
      setAssignSuccess(null);
      setVerseSelectionError(null);
      setAiError(null);
      setJournalError(null);
      setJournalSuccess(null);
      setAiReflection(null);
      setSelectedVerseMap({});
      setJournalEntries([]);

      try {
        const dashboardResponse = await getTodayDashboard();
        setDashboard(dashboardResponse);
      } catch (dashboardLoadError) {
        if (
          axios.isAxiosError(dashboardLoadError) &&
          dashboardLoadError.response?.status === 404
        ) {
          const message = getErrorMessage(
            dashboardLoadError,
            'Choose a plan to get started.',
          );

          setNeedsPlanSetup(true);
          setPlanSetupMessage(message);

          try {
            const availablePlans = await getPlans();
            setPlans(availablePlans);

            if (availablePlans.length > 0) {
              setSelectedPlanId(availablePlans[0].id);
            }
          } catch {
            setAssignError('Unable to load plans. Please try again.');
          }

          return;
        }

        throw dashboardLoadError;
      }

      const meditationResponse = await getTodayMeditation();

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
        const savedJournalEntries = await getJournalEntriesByMeditation(
          meditationResponse.id,
        );
        setJournalEntries(savedJournalEntries);
      } catch (journalLoadError) {
        setJournalEntries([]);
        setJournalError(
          getErrorMessage(
            journalLoadError,
            'Unable to load journal entries for this meditation.',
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
      setJournalEntries([]);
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
        // Optimistically remove selection so the UI toggles immediately.
        setSelectedVerseMap((current) => {
          const next = { ...current };
          delete next[referenceLabel];
          return next;
        });

        await deleteVerseSelection(existingId);
      } else {
        // Use a temporary local id for optimistic highlight while request is in flight.
        const temporaryId = -Date.now();

        setSelectedVerseMap((current) => ({
          ...current,
          [referenceLabel]: temporaryId,
        }));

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
      // Roll back optimistic state if persistence fails.
      if (existingId !== undefined) {
        setSelectedVerseMap((current) => ({
          ...current,
          [referenceLabel]: existingId,
        }));
      } else {
        setSelectedVerseMap((current) => {
          const next = { ...current };
          delete next[referenceLabel];
          return next;
        });
      }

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

  const handleAddJournalEntry = async () => {
    if (!meditation) {
      setJournalError('A daily meditation is required before journaling.');
      return;
    }

    const trimmedInput = journalInput.trim();

    if (!trimmedInput) {
      setJournalError('Write a short reflection before saving.');
      return;
    }

    try {
      setIsSavingJournal(true);
      setJournalError(null);
      setJournalSuccess(null);

      const savedEntry = await createJournalEntry({
        dailyMeditationId: meditation.id,
        content: trimmedInput,
      });

      setJournalEntries((current) => [savedEntry, ...current]);
      setJournalInput('');
      setJournalSuccess('Journal saved. AI can now use this reflection.');
    } catch (saveError) {
      setJournalError(
        getErrorMessage(saveError, 'Unable to save your journal entry.'),
      );
    } finally {
      setIsSavingJournal(false);
    }
  };

  return {
    viewState: {
      isLoading,
      error,
      needsPlanSetup,
      planSetupMessage,
    },
    planState: {
      dashboard,
      meditation,
      plans,
      selectedPlanId,
      isAssigningPlan,
      assignError,
      assignSuccess,
    },
    scriptureState: {
      scripture,
      isScriptureLoading,
      scriptureError,
      selectedVerseMap,
      isSavingVerseLabel,
      verseSelectionError,
    },
    journalState: {
      journalEntries,
      journalInput,
      isSavingJournal,
      journalError,
      journalSuccess,
    },
    aiState: {
      aiReflection,
      isGeneratingAi,
      aiError,
    },
    actions: {
      setSelectedPlanId,
      setJournalInput,
      handleAssignPlan,
      handleVerseClick,
      handleGenerateAiReflection,
      handleAddJournalEntry,
    },
  };
}
