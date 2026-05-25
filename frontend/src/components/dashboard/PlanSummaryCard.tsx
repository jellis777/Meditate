type PlanSummaryCardProps = {
  biblePlanName: string;
  currentDayNumber: number;
  todayTheme: string;
};

function PlanSummaryCard({
  biblePlanName,
  currentDayNumber,
  todayTheme,
}: PlanSummaryCardProps) {
  return (
    <div className="rounded-lg border border-slate-200 bg-white p-6 shadow-sm">
      <p className="text-base font-medium text-slate-500">Today&apos;s plan</p>
      <h1 className="mt-1 text-3xl font-semibold text-slate-900">
        {biblePlanName}
      </h1>
      <div className="mt-4 grid gap-4 sm:grid-cols-2">
        <div>
          <p className="text-base font-medium text-slate-500">Current day</p>
          <p className="mt-1 text-xl text-slate-900">Day {currentDayNumber}</p>
        </div>
        <div>
          <p className="text-base font-medium text-slate-500">
            Today&apos;s theme
          </p>
          <p className="mt-1 text-xl text-slate-900">{todayTheme}</p>
        </div>
      </div>
    </div>
  );
}

export default PlanSummaryCard;
