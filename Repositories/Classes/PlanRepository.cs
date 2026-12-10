using Microsoft.EntityFrameworkCore;
using MVC.Entities;
using MVC.Repositories.Interfaces;

namespace MVC.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        public PlanRepository(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        } 

        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbContext.Plans.AsNoTracking().ToListAsync();
        }
    }
}
