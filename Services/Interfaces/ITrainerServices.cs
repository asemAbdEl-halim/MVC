using MVC.ViewModels.Trainer;

namespace MVC.Services.Interfaces
{
    public interface ITrainerServices
    {
       Task<IEnumerable<TrainerViewModel>> GetAllMembersAsync(CancellationToken ct = default);
    }
}
