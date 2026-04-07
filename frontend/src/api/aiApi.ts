import { apiClient } from './client';
import type { GenerateAiDayRequest, GenerateAiDayResponse } from '../types/ai';

export async function generateAiReflection(
  payload: GenerateAiDayRequest,
): Promise<GenerateAiDayResponse> {
  const response = await apiClient.post<GenerateAiDayResponse>(
    '/api/ai/generate-day',
    payload,
  );

  return response.data;
}
