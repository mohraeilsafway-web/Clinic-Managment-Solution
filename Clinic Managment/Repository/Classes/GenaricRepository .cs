using Clinic_Managment.Contexts;
using Clinic_Managment.Entities;
using Clinic_Managment.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Clinic_Managment.Repository.Classes
{
    public class GenaricRepository<TEntity> : IGenaricRepository<TEntity> where TEntity : BaseEntity
    {
        private readonly ClinicDBContext _dBContext;
        private readonly DbSet<TEntity> _set;

        public GenaricRepository(ClinicDBContext dBContext)
        {
           _dBContext = dBContext;
            _set = dBContext.Set<TEntity>();
        }

        public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
           _set.Add(entity);
            return await _dBContext.SaveChangesAsync(ct);
             
        }

        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        {
            return await _set.AnyAsync(predicate, ct);
        }

        public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
        {
            _set.Remove(entity);
            return await _dBContext.SaveChangesAsync(ct);

        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
            return await _set.AsNoTracking().ToListAsync();
        }

        public async Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _set.FindAsync([id], ct);
        }

        public async Task<int> UpdateAsync(TEntity entity, CancellationToken ct = default)
        {
            _set.Update(entity);
            return await _dBContext.SaveChangesAsync(ct);
        }
    }
}
