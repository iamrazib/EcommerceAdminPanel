using EcommerceAdmin.Domain.Entities;

namespace EcommerceAdmin.Application.Interfaces;

public interface ICategoryRepository : IGenericRepository<Category>
{
    Task<List<Category>> GetAllWithProductsAsync();
    Task<int> CountAsync();
    Task<bool> HasProductsAsync(int categoryId);

}
