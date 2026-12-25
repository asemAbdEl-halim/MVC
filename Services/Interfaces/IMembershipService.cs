using MVC.ViewModels.Membership;

namespace MVC.Services.Interfaces
{
    public interface IMembershipService
    {
        Task<IEnumerable<MembershipViewModel>> GetAllPlanAsync(CancellationToken ct = default);

    }
}
