using AutoMapper;
using MVC.Entities;
using MVC.Repositories.Interfaces;
using MVC.Services.Interfaces;
using MVC.ViewModels.Trainer;

namespace MVC.Services.Classes
{
    public class TrainerServices : ITrainerServices
    {
        private readonly ITrainerRepository trainerRepo;
        private readonly IMapper mapper;

        public TrainerServices(ITrainerRepository trainerRepo, IMapper mapper)
        {
            this.trainerRepo = trainerRepo;
            this.mapper = mapper;
        }
        public async Task<IEnumerable<TrainerViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var trainers = await trainerRepo.GetAllAsync(ct);

            var trainerVM = mapper.Map<IEnumerable<TrainerViewModel>>(trainers);

            return trainerVM;
        }

        public async Task<bool> AddAsync(CreateTrainerViewModel createTrainer, CancellationToken ct = default)
        {
            if (await trainerRepo.CheckEmailPhoneAsync(
                 m => m.Email == createTrainer.Email, ct))
                return false;

            if (await trainerRepo.CheckEmailPhoneAsync(
                m => m.Phone == createTrainer.Phone, ct))
                return false;

            var trainer = mapper.Map<Trainer>(createTrainer);

            var result = await trainerRepo.AddAsync(trainer, ct) > 0;

            return result;
        }

        public async Task<TrainerViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetByIdAsync(id, ct);

            if (trainer is null)
                return null;

            var trainerVM = mapper.Map<TrainerViewModel>(trainer);

            return trainerVM;
        }

        public async Task<TrainerToUpdateViewModel> GetTrainerForUpdateAsync(int id, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetByIdAsync(id, ct);

            if (trainer is null)
                return null;

            var trainerVM = mapper.Map<TrainerToUpdateViewModel>(trainer);

            return trainerVM;
        }

        public async Task<bool> UpdateAsync(int id, TrainerToUpdateViewModel updateTrainer, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetByIdAsync(id, ct);

            if (trainer is null)
                return false;

            if (await trainerRepo.CheckEmailPhoneAsync(
                m => m.Email == updateTrainer.Email && m.Id != id, ct))
                return false;

            if (await trainerRepo.CheckEmailPhoneAsync(
                m => m.Phone == updateTrainer.Phone && m.Id != id, ct))
                return false;

            mapper.Map(updateTrainer, trainer);

            var result = await trainerRepo.UpdateAsync(trainer, ct) > 0;

            return result;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetByIdAsync(id, ct);

            if (trainer is null)
                return false;

            return await trainerRepo.DeleteAsync(id, ct);
        }
    }
}
