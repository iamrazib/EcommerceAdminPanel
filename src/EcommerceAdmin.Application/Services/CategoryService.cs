using EcommerceAdmin.Application.Interfaces;
using EcommerceAdmin.Domain.Entities;

namespace EcommerceAdmin.Application.Services;

public class CategoryService(ICategoryRepository repo) : ICategoryService
{
    public async Task<List<Category>> GetAllAsync() => await repo.GetAllAsync();

    public async Task<Category?> GetByIdAsync(int id) => await repo.GetByIdAsync(id);

    public async Task CreateAsync(Category category)
    {
        await repo.AddAsync(category);
        await repo.SaveChangesAsync();
    }

    public async Task UpdateAsync(Category category)
    {
        repo.Update(category);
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
    public Task<bool> HasProductsAsync(int categoryId)
        => repo.HasProductsAsync(categoryId);

}
