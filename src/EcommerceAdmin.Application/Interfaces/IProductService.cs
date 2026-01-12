using EcommerceAdmin.Domain.Entities;

namespace EcommerceAdmin.Application.Interfaces;

public interface IProductService
{
    Task<List<Product>> GetAllAsync(bool includeCategory = true);
    Task<Product?> GetByIdAsync(int id, bool includeCategory = true);
    Task CreateAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(int id);
    Task<int> CountAsync();
}
