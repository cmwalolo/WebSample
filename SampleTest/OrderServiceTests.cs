using Microsoft.Extensions.DependencyInjection;
using WebSample.Models.Entities.Users;
using WebSample.Services.Interfaces;
using Xunit;
using static WebSample.Services.Procuts.OrderService;
using static WebSample.Services.Procuts.OrderService.OrderRequest;

public class OrderServiceTests : IClassFixture<DiFixture>
{
    private readonly IOrderService orderService;
    private readonly IUserService userService;

    const int PrivateOrderResult = 3500;
    const int HighProfileOrderResult = 2450;
    const int StandardProfileOrderResult = 2750;

    public OrderServiceTests(DiFixture fixture)
    {
        userService = fixture.Provider.GetRequiredService<IUserService>();
        orderService = fixture.Provider.GetRequiredService<IOrderService>();
    }

    [Fact]
    public async Task CalculateOrderFromPrivateCustomer()
    {
        OrderRequest request = new OrderRequest
        {
            UserId = 1,
            OrderLines = new List<OrderLine>
            {
                new OrderLine { ProductId = 1, Quantity = 1 },
                new OrderLine { ProductId = 2, Quantity = 1 },
                new OrderLine { ProductId = 3, Quantity = 1 }
            }
        };
        var result = await orderService.CalculateOrder(request);
        Xunit.Assert.Equal(PrivateOrderResult, result);
    }

    [Fact]
    public async Task CalculateOrderFromPrivateCustomerMultipleQuantity()
    {
        var user = await userService.GetUserAsync(1);
        var segment = userService.GetUserSegment(user);
        if (segment != UserSegmentEnum.Private)
            throw new InvalidOperationException("Invalid test setup: expected user 1 to be Private.");

        OrderRequest request = new OrderRequest
        {
            UserId = 1,
            OrderLines = new List<OrderLine>
            {
                new OrderLine { ProductId = 1, Quantity = 2 },
                new OrderLine { ProductId = 2, Quantity = 2 },
                new OrderLine { ProductId = 3, Quantity = 2 }
            }
        };
        var result = await orderService.CalculateOrder(request);
        Xunit.Assert.Equal(PrivateOrderResult * 2, result);
    }

    [Fact]
    public async Task CalculateOrderFromStandardCustomer()
    {
        var user = await userService.GetUserAsync(3);
        var segment = userService.GetUserSegment(user);
        if (segment != UserSegmentEnum.NormalProfile)
            throw new InvalidOperationException("Invalid test setup: expected user 2 to be Normal customer.");

        OrderRequest request = new OrderRequest
        {
            UserId = 3,
            OrderLines = new List<OrderLine>
            {
                new OrderLine { ProductId = 1, Quantity = 1 },
                new OrderLine { ProductId = 2, Quantity = 1 },
                new OrderLine { ProductId = 3, Quantity = 1 }
            }
        };
        var result = await orderService.CalculateOrder(request);
        Xunit.Assert.Equal(StandardProfileOrderResult, result);
    }

    [Fact]
    public async Task CalculateOrderFromHighProfileCustomer()
    {
        var user = await userService.GetUserAsync(2);
        var segment = userService.GetUserSegment(user);
        if (segment != UserSegmentEnum.HighProfile)
            throw new InvalidOperationException("Invalid test setup: expected user 2 to be High profile.");

        OrderRequest request = new OrderRequest
        {
            UserId = 2,
            OrderLines = new List<OrderLine>
            {
                new OrderLine { ProductId = 1, Quantity = 1 },
                new OrderLine { ProductId = 2, Quantity = 1 },
                new OrderLine { ProductId = 3, Quantity = 1 }
            }
        };
        var result = await orderService.CalculateOrder(request);
        Xunit.Assert.Equal(HighProfileOrderResult, result);
    }

    [Fact]
    public async Task CalculateOrderWithInvalidProduct()
    {
        OrderRequest request = new OrderRequest
        {
            UserId = 1,
            OrderLines = new List<OrderLine>
            {
                new OrderLine { ProductId = 10, Quantity = 1 },
                new OrderLine { ProductId = 2, Quantity = 1 },
                new OrderLine { ProductId = 3, Quantity = 1 }
            }
        };
        await Xunit.Assert.ThrowsAsync<KeyNotFoundException>(
            () => orderService.CalculateOrder(request)
        );
    }

    [Fact]
    public async Task CalculateOrderWithNoValidPrice()
    {
        var user = await userService.GetUserAsync(1);
        var segment = userService.GetUserSegment(user);
        if (segment != UserSegmentEnum.Private)
            throw new InvalidOperationException("Invalid test setup: expected user 1 to be Private.");


        OrderRequest request = new OrderRequest
        {
            UserId = 1,
            OrderLines = new List<OrderLine>
            {
                new OrderLine { ProductId = 4, Quantity = 1 },
                new OrderLine { ProductId = 2, Quantity = 1 },
                new OrderLine { ProductId = 3, Quantity = 1 }
            }
        };
        await Xunit.Assert.ThrowsAsync<InvalidDataException>(
            () => orderService.CalculateOrder(request)
        );
    }
}
