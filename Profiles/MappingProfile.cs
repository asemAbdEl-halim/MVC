using AutoMapper;
using MVC.Entities;
using MVC.ViewModels.Member;
using MVC.ViewModels.Trainer;

namespace MVC.Profiles
{
    public class MappingProfile : Profile   
    {
        public MappingProfile()
        {
            MemberMapping();
            TrainerMapping();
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

        private void TrainerMapping()
        {
            // Entity To ViewModel
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(d => d.Gender,
                    opt => opt.MapFrom(s => s.Gender.ToString()))

                .ForMember(d => d.Specialties,
                    opt => opt.MapFrom(s => s.Specialty.ToString()))

                .ForMember(d => d.DateOfBirth,
                    opt => opt.MapFrom(s => s.DateOfBirth.ToString("yyyy-MM-dd")))

                .ForMember(d => d.Address,
                    opt => opt.MapFrom(s =>
                        $"{s.Address.BuildingNumber} - {s.Address.Street} - {s.Address.City}"));


            // Create ViewModel To Entity
            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(d => d.Address,
                    opt => opt.MapFrom(s => new Address
                    {
                        BuildingNumber = s.BuildingNumber.ToString(),
                        City = s.City,
                        Street = s.Street
                    }));


            // Entity To Update ViewModel
            CreateMap<Trainer, TrainerToUpdateViewModel>()
                .ForMember(d => d.BuildingNumber,
                    opt => opt.MapFrom(s => int.Parse(s.Address.BuildingNumber)));


            // Update ViewModel To Entity
            CreateMap<TrainerToUpdateViewModel, Trainer>()
                .ForMember(d => d.Id, opt => opt.Ignore())

                .ForMember(d => d.DateOfBirth, opt => opt.Ignore())

                .ForMember(d => d.Gender, opt => opt.Ignore())

                .ForMember(d => d.Address,
                    opt => opt.MapFrom(s => new Address
                    {
                        BuildingNumber = s.BuildingNumber.ToString(),
                        City = s.City,
                        Street = s.Street
                    }));
        }
    }
}
