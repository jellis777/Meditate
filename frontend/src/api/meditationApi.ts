import { apiClient } from './client';
import type { TodayMeditation } from '../types/meditation';

export async function getTodayMeditation(): Promise<TodayMeditation> {
  const response = await apiClient.get<TodayMeditation>(
    '/api/meditation/today',
  );
  return response.data;
}
