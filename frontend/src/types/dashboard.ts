export type DashboardReading = {
  book: string;
  startChapter: number;
  startVerse: number | null;
  endChapter: number | null;
  endVerse: number | null;
  referenceLabel: string;
};

export type WeekDashboard = {
  dayNumber: number;
  planDate: string;
  title: string;
  theme: string | null;
  readings: DashboardReading[];
};

export type TodayDashboard = {
  userPlanId: number;
  biblePlanId: number;
  biblePlanName: string;
  currentDayNumber: number;
  todayDate: string;
  title: string;
  theme: string | null;
  readings: DashboardReading[];
  weekPreview: WeekDashboard[];
};
