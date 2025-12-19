using WebSample.Services.Procuts;

namespace WebSample.Services.Interfaces
{
    public interface IOrderService
    {
        Task<decimal> CalculateOrder(OrderService.OrderRequest order);
    }
}