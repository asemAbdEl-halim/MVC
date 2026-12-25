using MVC.Repositories.Interfaces;
using MVC.Services.Interfaces;
using MVC.ViewModels.Membership;

namespace MVC.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository membershipRepo;

        public MembershipService(IMembershipRepository membershipRepo)
        {
            this.membershipRepo = membershipRepo;
        }
        public async Task<IEnumerable<MembershipViewModel>> GetAllPlanAsync(CancellationToken ct = default)
        {
            var memberships = await membershipRepo.GetAllAsync();
            var membershipVM = memberships.Select(m => new MembershipViewModel
            {
              Id = m.Id,
              PlanId = m.PlanId,
              CreatedDate = m.CreatedDate.ToString("yyyy-MM-dd"),
              UpdatedDate = m.UpdatedDate.ToString("yyyy-MM-dd"),
              StartDate = m.StartDate.ToString("yyyy-MM-dd"),
              EndDate = m.EndDate.ToString("yyyy-MM-dd"),

              
            });

            return membershipVM;
        }
    }
}
