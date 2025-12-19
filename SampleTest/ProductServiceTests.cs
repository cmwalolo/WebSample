using Microsoft.Extensions.DependencyInjection;
using WebSample.Services.Interfaces;
using Xunit;

public class ProductServiceTests : IClassFixture<DiFixture>
{
    private readonly IProductService productService;

    public ProductServiceTests(DiFixture fixture)
    {
        productService = fixture.Provider.GetRequiredService<IProductService>();
    }

    [Fact]
    public async Task LoadExistingProduct()
    {
        var user = await productService.GetProductAsync(1);
        Xunit.Assert.NotNull(user);
    }

    [Fact]
    public async Task LoadUnexistingProduct()
    {
        await Xunit.Assert.ThrowsAsync<KeyNotFoundException>(
            () => productService.GetProductAsync(10)
        );
    }
}