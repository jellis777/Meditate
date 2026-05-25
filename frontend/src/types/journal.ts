export type JournalEntry = {
  id: number;
  dailyMeditationId: number;
  content: string;
  createdAt: string;
  updatedAt: string;
};

export type CreateJournalEntryPayload = {
  dailyMeditationId: number;
  content: string;
};
