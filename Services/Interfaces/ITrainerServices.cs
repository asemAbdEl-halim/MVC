using MVC.ViewModels.Trainer;

namespace MVC.Services.Interfaces
{
    public interface ITrainerServices
    {
       Task<IEnumerable<TrainerViewModel>> GetAllMembersAsync(CancellationToken ct = default);
        Task<TrainerViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default);
        Task<TrainerToUpdateViewModel> GetTrainerForUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> AddAsync(CreateTrainerViewModel createTrainer,CancellationToken ct = default);
        Task<bool> UpdateAsync(int id,TrainerToUpdateViewModel updateTrainer,CancellationToken ct = default);
        Task<bool> DeleteAsync(int id,CancellationToken ct = default);
    }
}

