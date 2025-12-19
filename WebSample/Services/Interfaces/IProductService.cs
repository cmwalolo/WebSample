using WebSample.Models.Entities.Products;

namespace WebSample.Services.Interfaces
{
    public interface IProductService
    {
        Task<Product> GetProductAsync(int id);
    }
}