export type TodayMeditation = {
  id: number;
  meditationDate: string;
  biblePlanDayId: number | null;
  planDayTitle: string | null;
  planDayTheme: string | null;
  customSummary: string | null;
  aiSummary: string | null;
  prayerSuggestions: string[];
  actionSuggestions: string[];
  aiGeneratedAt: string | null;
};
