using EcommerceAdmin.Application.Interfaces;
using EcommerceAdmin.Domain.Entities;
using EcommerceAdmin.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EcommerceAdmin.Infrastructure.Repositories;

public class ProductRepository(AppDbContext db) : GenericRepository<Product>(db), IProductRepository
{
    private readonly AppDbContext _db = db;

    public async Task<List<Product>> GetAllWithCategoryAsync()
        => await _db.Products.Include(p => p.Category).AsNoTracking().ToListAsync();

    public async Task<Product?> GetByIdWithCategoryAsync(int id)
        => await _db.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.ProductId == id);

    public Task<int> CountAsync()
        => _db.Products.AsNoTracking().CountAsync();
}
