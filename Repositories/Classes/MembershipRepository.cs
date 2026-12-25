using Microsoft.EntityFrameworkCore;
using MVC.Entities;
using MVC.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC.Repositories.Classes
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly GymDbContext dbContext;

        public MembershipRepository(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> expression, CancellationToken ct = default)
        {
           return await dbContext.Memberships.AnyAsync(expression, ct);
        }

        public async Task<IEnumerable<Membership>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbContext.Memberships.AsNoTracking().ToListAsync();
        }
    }
}
