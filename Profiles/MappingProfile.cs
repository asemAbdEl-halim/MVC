using AutoMapper;
using MVC.Entities;
using MVC.ViewModels.Member;

namespace MVC.Profiles
{
    public class MappingProfile : Profile   
    {
        public MappingProfile()
        {
            MemberMapping();
        }
        private void MemberMapping()
        {
            CreateMap<Member, MemberViewModel>()
                .ForMember(D => D.Gender , opt => opt.MapFrom(S => S.Gender.ToString()));

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(D => D.Address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber.ToString(),
                    City = src.City,
                    Street = src.Street
                }));
        }
    }
}
