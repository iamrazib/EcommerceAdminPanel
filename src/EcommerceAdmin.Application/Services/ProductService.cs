using EcommerceAdmin.Application.Interfaces;
using EcommerceAdmin.Domain.Entities;

namespace EcommerceAdmin.Application.Services;

public class ProductService(IProductRepository repo) : IProductService
{
    public async Task<List<Product>> GetAllAsync(bool includeCategory = true)
        => includeCategory ? await repo.GetAllWithCategoryAsync() : await repo.GetAllAsync();

    public async Task<Product?> GetByIdAsync(int id, bool includeCategory = true)
        => includeCategory ? await repo.GetByIdWithCategoryAsync(id) : await repo.GetByIdAsync(id);

    public async Task CreateAsync(Product product)
    {
        await repo.AddAsync(product);
        await repo.SaveChangesAsync();
    }

    public async Task UpdateAsync(Product product)
    {
        repo.Update(product);
        await repo.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var item = await repo.GetByIdAsync(id);
        if (item is null) return;

        repo.Remove(item);
        await repo.SaveChangesAsync();
    }

    public Task<int> CountAsync() => repo.CountAsync();
}
