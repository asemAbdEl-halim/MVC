using Microsoft.EntityFrameworkCore;
using MVC.Entities;
using MVC.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<int> AddAsync(Member entity, CancellationToken ct = default)
        {
            dbContext.Members.Add(entity);
            return await SaveAsync(ct);
        }

        public async Task<bool> CheckEmailPhoneAsync(Expression<Func<Member, bool>> exp, CancellationToken ct = default)
        {
            return await dbContext.Members.AnyAsync(exp, ct);
        }


        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbContext.Members.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Members.FindAsync(id,ct);
        }
        public async Task<int> DeleteAsync(Member entity, CancellationToken ct = default)
        {
            dbContext.Members.Remove(entity);

            return await SaveAsync(ct);
        }

        public async Task<int> UpdateAsync(Member entity, CancellationToken ct = default)
        {
            dbContext.Members.Update(entity);

            return await SaveAsync(ct);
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
