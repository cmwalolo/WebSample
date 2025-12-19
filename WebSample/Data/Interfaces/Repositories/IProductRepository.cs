using WebSample.Models.Entities.Products;

namespace WebSample.Data.Interfaces.Repositories
{
    public interface IProductRepository
    {
        Task<Product> GetProductAsync(int id);
    }
}