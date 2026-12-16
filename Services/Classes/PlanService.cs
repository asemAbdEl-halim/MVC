using MVC.Entities;
using MVC.Repositories.Interfaces;
using MVC.Services.Interfaces;
using MVC.ViewModels.Plan;

namespace MVC.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository PlanRepo;
        private readonly IMembershipRepository MembershipRepo;

        public PlanService(IPlanRepository planRepo , IMembershipRepository membershipRepo)
        {
            this.PlanRepo = planRepo;
            this.MembershipRepo = membershipRepo;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlanAsync(CancellationToken ct = default)
        {
            var plans = await PlanRepo.GetAllAsync();

            var planVM = plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Price = p.Price,
                IsActive = p.IsActive
            });
            
            return planVM;
        }

        public async Task<EditPlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await PlanRepo.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive) return null;

            var hasMembership = await MembershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (hasMembership) return null;


            EditPlanViewModel planVM = new EditPlanViewModel()
            {
                Name = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };
            return planVM;
        }


        public async Task<bool> UpdatePlanAsync(int id, EditPlanViewModel plan ,CancellationToken ct = default)
        {
            var planDB = await PlanRepo.GetByIdAsync(id);
            if (planDB is null || !planDB.IsActive) return false;

            var hasMembership = await MembershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (hasMembership) return false;

            planDB.Price = plan.Price;
            planDB.Description = plan.Description;
            planDB.DurationDays = plan.DurationDays;
            planDB.UpdatedDate = DateTime.Now;

            var result = await PlanRepo.UpdateAsync(ct);
            if (result > 0) return true;
            return false;
        }
        public async Task<bool> ToggleActiveStatusAsync(int id, CancellationToken ct = default)
        {
            var plan = await PlanRepo.GetByIdAsync(id, ct);
            if(plan is null) return false;

            var hasMembership = await MembershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now);
            if(hasMembership) return false;

            plan.IsActive = !plan.IsActive;
            plan.UpdatedDate = DateTime.Now;

            return await PlanRepo.UpdateAsync(ct) > 0;

        }
    }
}
