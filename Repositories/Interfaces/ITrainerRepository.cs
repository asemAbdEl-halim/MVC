using MVC.Entities;
using System.Linq.Expressions;

namespace MVC.Repositories.Interfaces
{
    public interface ITrainerRepository
    {
        Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default);
        Task<Trainer?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> AddAsync(Trainer entity, CancellationToken ct = default);
        Task<int> UpdateAsync(Trainer entity, CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);
        Task<bool> CheckEmailPhoneAsync(Expression<Func<Trainer, bool>> exp,CancellationToken ct = default);

    }
}
