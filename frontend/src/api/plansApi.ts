import { apiClient } from './client';
import type { AssignPlanPayload, BiblePlan, UserPlan } from '../types/plans';

export async function getPlans(): Promise<BiblePlan[]> {
  const response = await apiClient.get<BiblePlan[]>('/api/plans');
  return response.data;
}

export async function assignPlan(
  payload: AssignPlanPayload,
): Promise<UserPlan> {
  const response = await apiClient.post<UserPlan>('/api/plans/assign', payload);
  return response.data;
}
