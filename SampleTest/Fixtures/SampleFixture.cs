using Microsoft.Extensions.DependencyInjection;
using WebSample.Data.Interfaces.Repositories;
using WebSample.Data.Repositories;
using WebSample.Services.Interfaces;
using WebSample.Services.Procuts;
using WebSample.Services.Products;
using WebSample.Services.Users;

public class DiFixture
{
    public ServiceProvider Provider { get; }

    public DiFixture()
    {
        var services = new ServiceCollection();

        // Repositories are already mocked 
        // So we can use the existing implementations
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IEntityRepository, EntityRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();

        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IEntityService, EntityService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IOrderService, OrderService>();

        Provider = services.BuildServiceProvider();
    }
}