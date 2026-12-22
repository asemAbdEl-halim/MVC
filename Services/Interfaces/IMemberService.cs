using MVC.ViewModels.Member;

namespace MVC.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default);
        Task<bool> AddAsync(CreateMemberViewModel createMember, CancellationToken ct = default);
        Task<UpdateMemberViewModel?> GetMemberForUpdateAsync(int id , CancellationToken ct = default);

        Task<bool> UpdateAsync(int id,UpdateMemberViewModel updateMember,CancellationToken ct = default);

        Task<bool> DeleteAsync(int id,CancellationToken ct = default);
    }
}
