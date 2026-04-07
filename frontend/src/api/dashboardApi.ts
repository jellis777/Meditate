import { apiClient } from './client';
import type { TodayDashboard } from '../types/dashboard';

export async function getTodayDashboard(): Promise<TodayDashboard> {
  const response = await apiClient.get<TodayDashboard>('/api/dashboard/today');
  return response.data;
}
