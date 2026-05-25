import { apiClient } from './client';
import type { CreateJournalEntryPayload, JournalEntry } from '../types/journal';

export async function createJournalEntry(
  payload: CreateJournalEntryPayload,
): Promise<JournalEntry> {
  const response = await apiClient.post<JournalEntry>('/api/journal', payload);
  return response.data;
}

export async function getJournalEntriesByMeditation(
  dailyMeditationId: number,
): Promise<JournalEntry[]> {
  const response = await apiClient.get<JournalEntry[]>(
    `/api/journal/by-meditation/${dailyMeditationId}`,
  );
  return response.data;
}
