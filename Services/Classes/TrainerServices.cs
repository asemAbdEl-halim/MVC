using MVC.Repositories.Interfaces;
using MVC.Services.Interfaces;
using MVC.ViewModels.Trainer;

namespace MVC.Services.Classes
{
    public class TrainerServices : ITrainerServices
    {
        private readonly ITrainerRepository trainerRepo;

        public TrainerServices(ITrainerRepository trainerRepo)
        {
            this.trainerRepo = trainerRepo;
        }
        public async Task<IEnumerable<TrainerViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var trainers = await trainerRepo.GetAllAsync(ct);
            var trainerVM = trainers.Select(t => new TrainerViewModel
            {
                Id = t.Id,
                Name = t.Name,
                Email = t.Email,
                Phone = t.Phone,
                Gender = t.Gender.ToString(),
                DateOfBirth = t.DateOfBirth.ToString("yyyy-MM-dd"),
                Address = $"{t.Address.BuildingNumber} - {t.Address.Street} - {t.Address.City}",
                Specialties = t.Specialty.ToString()
            });

            return trainerVM;
        }
    }
}
