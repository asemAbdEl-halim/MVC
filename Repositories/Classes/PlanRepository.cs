using Microsoft.EntityFrameworkCore;
using MVC.Entities;
using MVC.Repositories.Interfaces;

namespace MVC.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext dbContext = new();
        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbContext.Plans.AsNoTracking().ToListAsync();
        }
    }
}
