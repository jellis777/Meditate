export type GenerateAiDayRequest = {
  dailyMeditationId: number;
};

export type GenerateAiDayResponse = {
  dailyMeditationId: number;
  summary: string;
  prayerSuggestions: string[];
  actionSuggestions: string[];
  generatedAt: string | null;
};
