using WebSample.Services.Interfaces;

namespace WebSample.Services.Procuts
{

    public partial class OrderService : IOrderService
    {
        protected readonly IProductService productService;
        protected readonly IUserService userService;

        public OrderService(IProductService productService, IUserService userService)
        {
            this.productService = productService;
            this.userService = userService;
        }

        public async Task<Decimal> CalculateOrder(OrderRequest order)
        {
            var user = await userService.GetUserAsync(order.UserId);
            var segment = userService.GetUserSegment(user);

            Decimal total = 0;
            foreach (var item in order.OrderLines)
            {
                var product = await productService.GetProductAsync(item.ProductId);
                var price = product.Prices.FirstOrDefault(p => p.Segment == segment);

                if (price != null)
                {
                    total += price.Price * item.Quantity;
                }
                else
                {
                    throw new InvalidDataException($"No price found for product {product.Name} and segment {segment}");
                }
            }

            return total;
        }
    }
}
