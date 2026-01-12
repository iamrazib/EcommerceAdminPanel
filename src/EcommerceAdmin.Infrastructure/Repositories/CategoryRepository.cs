using EcommerceAdmin.Application.Interfaces;
using EcommerceAdmin.Domain.Entities;
using EcommerceAdmin.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EcommerceAdmin.Infrastructure.Repositories;

public class CategoryRepository(AppDbContext db) : GenericRepository<Category>(db), ICategoryRepository
{
    private readonly AppDbContext _db = db;

    public async Task<List<Category>> GetAllWithProductsAsync()
        => await _db.Categories.Include(c => c.Products).AsNoTracking().ToListAsync();

    public Task<int> CountAsync()
        => _db.Categories.AsNoTracking().CountAsync();

    public Task<bool> HasProductsAsync(int categoryId)
        => _db.Products.AsNoTracking().AnyAsync(p => p.CategoryId == categoryId);

}
