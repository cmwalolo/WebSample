using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;
using WebSample.Data.Interfaces.Repositories;
using WebSample.Data.Repositories;
using WebSample.Services.Interfaces;
using WebSample.Services.Procuts;
using WebSample.Services.Products;
using WebSample.Services.Users;

public sealed class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services
            .AddApiServices(builder.Configuration)
            .AddRepositories()
            .AddServices();


        var app = builder.Build();
        app.UseApiPipeline();

        app.Run();
    }
}

public static class ApplicationServices
{
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IEntityRepository, EntityRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        return services;
    }

    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IEntityService, EntityService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IOrderService, OrderService>();
        return services;
    }
}
public static class ApiServices
{
    public static IServiceCollection AddApiServices(this IServiceCollection services, IConfiguration config)
    {
        services.AddControllers();

        services.AddEndpointsApiExplorer();

        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "API", Version = "v1" });
            //c.EnableAnnotations();
        });

        services.AddProblemDetails(); // built-in .NET ProblemDetails

        services.Configure<ApiBehaviorOptions>(o =>
        {
            // keep default automatic 400s, but you can customize later
        });

        services.AddHealthChecks();

        return services;
    }
}

public static class ApiPipeline
{
    public static WebApplication UseApiPipeline(this WebApplication app)
    {
        app.UseExceptionHandler();     // production-safe
        app.UseStatusCodePages();      // optional, helpful in dev

        app.UseHttpsRedirection();

        app.UseAuthentication();
        app.UseAuthorization();

        if (app.Environment.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();

            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "API V1");
            });
        }

        app.MapControllers();

        return app;
    }
}