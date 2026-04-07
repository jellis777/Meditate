import { apiClient } from './client';

export type CreateVerseSelectionPayload = {
  dailyMeditationId: number;
  referenceLabel: string;
  verseTextSnapshot: string;
};

export type VerseSelectionResponse = {
  id: number;
  dailyMeditationId: number;
  referenceLabel: string;
  verseTextSnapshot: string | null;
  note: string | null;
};

export async function createVerseSelection(
  payload: CreateVerseSelectionPayload,
): Promise<VerseSelectionResponse> {
  const response = await apiClient.post<VerseSelectionResponse>(
    '/api/verses',
    payload,
  );

  return response.data;
}

export async function deleteVerseSelection(id: number): Promise<void> {
  await apiClient.delete(`/api/verses/${id}`);
}

export async function getVerseSelectionsByMeditation(
  dailyMeditationId: number,
): Promise<VerseSelectionResponse[]> {
  const response = await apiClient.get<VerseSelectionResponse[]>(
    `/api/verses/by-meditation/${dailyMeditationId}`,
  );

  return response.data;
}
