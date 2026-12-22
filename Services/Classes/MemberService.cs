using AutoMapper;
using MVC.Entities;
using MVC.Repositories.Interfaces;
using MVC.Services.Interfaces;
using MVC.ViewModels.Member;

namespace MVC.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository memberRepo;
        private readonly IMapper mapper;
        private readonly IMembershipRepository membershipRepo;

        public MemberService(IMemberRepository memberRepo , IMapper mapper , IMembershipRepository membershipRepo)
        {
            this.memberRepo = memberRepo;
            this.mapper = mapper;
            this.membershipRepo = membershipRepo;
        }

        public async Task<bool> AddAsync(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
            if (await memberRepo.CheckEmailPhoneAsync(m => m.Email == createMember.Email)) 
                return false;

            if (await memberRepo.CheckEmailPhoneAsync(m => m.Phone == createMember.Phone)) 
                return false;

            var member = mapper.Map<Member>(createMember);

            var result = await memberRepo.AddAsync(member, ct) > 0;
            return result;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await memberRepo.GetAllAsync(ct);

            var memberVM = mapper.Map<IEnumerable<MemberViewModel>>(members);
            return memberVM;
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetByIdAsync(id, ct);
            if(member is null) return null;

            var memberVM = new MemberDetailsViewModel
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToString("yyyy-MM-dd"),
                Address = $"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.City}"
            };
            return memberVM;
        }

        public async Task<bool> DeleteAsync(int id,CancellationToken ct = default)
        {
            var member = await memberRepo.GetByIdAsync(id, ct);

            if (member is null)
                return false;

            var flag = await membershipRepo.AnyAsync(M => M.MemberId == id && M.EndDate > DateTime.Now , ct);
            if(flag)
                return false;
            return await memberRepo.DeleteAsync(member, ct) > 0;
            //var result = await memberRepo.DeleteAsync(member, ct) > 0;
            //return result;
        }

        public async Task<UpdateMemberViewModel?> GetMemberForUpdateAsync(int id,CancellationToken ct = default)
        {
            var member = await memberRepo.GetByIdAsync(id, ct);

            if (member is null)
                return null;

            var memberVM = new UpdateMemberViewModel
            {
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,

                BuildingNumber = int.Parse(
                    member.Address.BuildingNumber),

                City = member.Address.City,
                Street = member.Address.Street
            };

            return memberVM;
        }

        public async Task<bool> UpdateAsync(
           int id,
           UpdateMemberViewModel updateMember,
           CancellationToken ct = default)
        {
            var member = await memberRepo.GetByIdAsync(id, ct);

            if (member is null)
                return false;

            // Check Email

            if (await memberRepo.CheckEmailPhoneAsync(
                m => m.Email == updateMember.Email && m.Id != id, ct))
                return false;

            // Check Phone

            if (await memberRepo.CheckEmailPhoneAsync(
                m => m.Phone == updateMember.Phone && m.Id != id, ct))
                return false;

            // Update Data

            member.Email = updateMember.Email;
            member.Phone = updateMember.Phone;

            member.Address.BuildingNumber =
                updateMember.BuildingNumber.ToString();

            member.Address.City = updateMember.City;
            member.Address.Street = updateMember.Street;

            var result = await memberRepo.UpdateAsync(member, ct) > 0;

            return result;
        }
    }
}
