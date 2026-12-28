using GYM01.Repositories.Interfaces;
using GYM01.Services.Interfaces;
using GYM01.ViewModels.Plans;
using GYM02.Repositories.Interfaces;

namespace GYM01.Services.Classess
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanService(IPlanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }

        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct: ct);

            return plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Description = p.Description,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive,
                Name = p.Name,
                Price = p.Price
            });
        }

        public async Task<UpdateViewModel?> GetPlanByIdAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(planId, ct);
            if (plan is null)
                return null;

            return new UpdateViewModel
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };
        }

        public async Task<bool> CanEditPlanAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(planId, ct);
            if (plan is null || !plan.IsActive)
                return false;

            var hasCurrentMemberships = await _membershipRepository.AnyAsync(
                m => m.PlanId == planId && m.EndDate > DateTime.Now, ct);

            return !hasCurrentMemberships;
        }

        public async Task<bool> ToggleActivationAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(planId, ct);
            if (plan is null || (!plan.IsActive && await HasCurrentMembershipsAsync(planId, ct)))
                return false;

            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;

            return await _planRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> UpdatePlanAsync(int id, UpdateViewModel model, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
                return false;

            var hasCurrentMemberships = await _membershipRepository.AnyAsync(
                m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (hasCurrentMemberships)
                return false;

            plan.Description = model.Description;
            plan.Price = model.Price;
            plan.DurationDays = model.DurationDays;
            plan.UpdatedAt = DateTime.Now;

            return await _planRepository.UpdateAsync(ct) > 0;
        }
        private Task<bool> HasCurrentMembershipsAsync(int planId, CancellationToken ct)
        {
            return _membershipRepository.AnyAsync(
                m => m.PlanId == planId && m.EndDate > DateTime.Now, ct);
        }
    }
}