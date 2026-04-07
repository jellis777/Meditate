export type BiblePlan = {
  id: number;
  name: string;
  description: string;
  durationDays: number;
  isActive: boolean;
};

export type AssignPlanPayload = {
  biblePlanId: number;
  startDate: string;
};

export type UserPlan = {
  id: number;
  biblePlanId: number;
  biblePlanName: string;
  startDate: string;
  isActive: boolean;
};
