using WebSample.Data.Interfaces.Repositories;
using WebSample.Models.Entities.Products;
using WebSample.Services.Interfaces;

namespace WebSample.Services.Products
{
    public class ProductService : IProductService
    {
        protected readonly IProductRepository productRepository;
        public ProductService(IProductRepository productRepository)
        {
            this.productRepository = productRepository;
        }

        public async Task<Product> GetProductAsync(int id)
        {
            return await productRepository.GetProductAsync(id);
        }
    }
}
