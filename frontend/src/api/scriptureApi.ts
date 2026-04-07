import { apiClient } from './client';
import type { TodayScripture } from '../types/scripture';

export async function getTodayScripture(): Promise<TodayScripture> {
  const response = await apiClient.get<TodayScripture>('/api/scripture/today');
  return response.data;
}