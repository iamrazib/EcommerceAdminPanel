using System.Linq.Expressions;
using EcommerceAdmin.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EcommerceAdmin.Infrastructure.Repositories;

public class GenericRepository<T>(DbContext db) : IGenericRepository<T> where T : class
{
    protected readonly DbContext _db = db;
    protected DbSet<T> Set => _db.Set<T>();

    public async Task<List<T>> GetAllAsync(Expression<Func<T, bool>>? predicate = null)
    {
        IQueryable<T> query = Set;
        if (predicate is not null) query = query.Where(predicate);
        return await query.AsNoTracking().ToListAsync();
    }

    public async Task<T?> GetByIdAsync(object id) => await Set.FindAsync(id);

    public async Task AddAsync(T entity) => await Set.AddAsync(entity);

    public void Update(T entity) => Set.Update(entity);

    public void Remove(T entity) => Set.Remove(entity);

    public async Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate)
        => await Set.AnyAsync(predicate);

    public Task<int> SaveChangesAsync() => _db.SaveChangesAsync();
}
