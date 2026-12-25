using Microsoft.EntityFrameworkCore;
using MVC.Entities;
using MVC.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC.Repositories.Classes
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly GymDbContext dbContext;

        public TrainerRepository(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbContext.Trainers.AsNoTracking().ToListAsync(ct);
        }

        public async Task<int> AddAsync(Trainer entity, CancellationToken ct = default)
        {
            dbContext.Trainers.Add(entity);
            return await SaveAsync(ct);
        }
        public async Task<Trainer?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Trainers.FindAsync(new object[] { id }, ct);
        }

        public async Task<bool> CheckEmailPhoneAsync(Expression<Func<Trainer, bool>> exp, CancellationToken ct = default)
        {
            return await dbContext.Trainers.AnyAsync(exp, ct);
        }

        public async Task<int> UpdateAsync(Trainer entity, CancellationToken ct = default)
        {
            dbContext.Trainers.Update(entity);

            return await SaveAsync(ct);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var trainer = await GetByIdAsync(id, ct);

            if (trainer is null)
                return false;

            dbContext.Trainers.Remove(trainer);

            return await SaveAsync(ct) > 0;
        }

        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {
                return await dbContext.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }
    }
}
