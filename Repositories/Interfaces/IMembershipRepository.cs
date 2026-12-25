using MVC.Entities;
using System.Linq.Expressions;

namespace MVC.Repositories.Interfaces
{
    public interface IMembershipRepository
    {
        Task<IEnumerable<Membership>> GetAllAsync(CancellationToken ct = default);

        Task<bool> AnyAsync(Expression<Func<Membership, bool>>? expression, CancellationToken ct = default);
    }
}
