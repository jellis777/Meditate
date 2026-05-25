import type { BiblePlan } from '../../types/plans';

type PlanSetupCardProps = {
  planSetupMessage: string | null;
  plans: BiblePlan[];
  selectedPlanId: number | null;
  isAssigningPlan: boolean;
  assignError: string | null;
  assignSuccess: string | null;
  onSelectPlan: (planId: number) => void;
  onAssignPlan: () => void;
};

function PlanSetupCard({
  planSetupMessage,
  plans,
  selectedPlanId,
  isAssigningPlan,
  assignError,
  assignSuccess,
  onSelectPlan,
  onAssignPlan,
}: PlanSetupCardProps) {
  return (
    <div className="rounded-lg border border-slate-200 bg-white p-6 shadow-sm">
      <h1 className="text-3xl font-semibold text-slate-900">Dashboard</h1>
      <p className="mt-2 text-base text-slate-600">
        {planSetupMessage ?? 'Choose a plan to get started.'}
      </p>

      <div className="mt-5 space-y-3">
        {plans.map((plan) => (
          <label
            key={plan.id}
            className="flex cursor-pointer items-start gap-3 rounded-md border border-slate-200 p-4"
          >
            <input
              type="radio"
              name="plan"
              value={plan.id}
              checked={selectedPlanId === plan.id}
              onChange={() => onSelectPlan(plan.id)}
              className="mt-1"
            />
            <div>
              <p className="text-base font-medium text-slate-900">
                {plan.name}
              </p>
              <p className="text-base text-slate-600">{plan.description}</p>
              <p className="mt-1 text-sm text-slate-500">
                {plan.durationDays} days
              </p>
            </div>
          </label>
        ))}
      </div>

      {assignError ? (
        <p className="mt-4 text-base text-red-700">{assignError}</p>
      ) : null}
      {assignSuccess ? (
        <p className="mt-4 text-base text-emerald-700">{assignSuccess}</p>
      ) : null}

      <button
        type="button"
        onClick={onAssignPlan}
        disabled={isAssigningPlan || !selectedPlanId}
        className="mt-4 rounded-md bg-slate-900 px-4 py-2 text-base font-medium text-white hover:bg-slate-700 disabled:opacity-70"
      >
        {isAssigningPlan ? 'Assigning plan...' : 'Assign plan and continue'}
      </button>
    </div>
  );
}

export default PlanSetupCard;
