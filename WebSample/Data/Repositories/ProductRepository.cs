using WebSample.Data.Interfaces.Repositories;
using WebSample.Models.Entities.Products;
using WebSample.Models.Entities.Users;

namespace WebSample.Data.Repositories
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        public ProductRepository()
        {
            Values = new List<Product>
            {
                new Product { Id = 1,
                                Name = "Téléphone haut de gamme",
                                Prices = new List<ProductPrice> {
                                    new ProductPrice { Segment = UserSegmentEnum.Private,Price = 1500},
                                    new ProductPrice { Segment = UserSegmentEnum.NormalProfile,Price = 1150},
                                    new ProductPrice { Segment = UserSegmentEnum.HighProfile,Price = 1000},
                                 }
                },
                new Product { Id = 2,
                                Name = "Téléphone milieu de gamme",
                                Prices = new List<ProductPrice> {
                                    new ProductPrice { Segment = UserSegmentEnum.Private,Price = 800},
                                    new ProductPrice { Segment = UserSegmentEnum.NormalProfile,Price = 600},
                                    new ProductPrice { Segment = UserSegmentEnum.HighProfile,Price = 550},
                                 }
                },
                new Product { Id = 3,
                                Name = "Ordinateur portable",
                                Prices = new List<ProductPrice> {
                                    new ProductPrice { Segment = UserSegmentEnum.Private,Price = 1200},
                                    new ProductPrice { Segment = UserSegmentEnum.NormalProfile,Price = 1000},
                                    new ProductPrice { Segment = UserSegmentEnum.HighProfile,Price = 900},
                                 }
                },
                new Product { Id = 4,
                                Name = "Produit avec segment manquant",
                                Prices = new List<ProductPrice> {
                                    new ProductPrice { Segment = UserSegmentEnum.NormalProfile,Price = 900},
                                    new ProductPrice { Segment = UserSegmentEnum.HighProfile,Price = 1000},
                                 }
                }


            };
        }
        /// <summary>
        /// Fetches a product by its id.    
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="KeyNotFoundException"></exception>
        public async Task<Product> GetProductAsync(int id)
        {
            var product = await GetByIdAsync(id);
            if (product == null)
            {
                throw new KeyNotFoundException($"Product with id {id} not found.");
            }
            return product;
        }
    }
}
