using Microsoft.AspNetCore.Mvc;
using WebSample.Services.Interfaces;
using static WebSample.Services.Procuts.OrderService;

namespace WebSample.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class OrderController : ControllerBase
    {
        protected readonly IOrderService orderService;
        public OrderController(IOrderService orderService)
        {
            this.orderService = orderService;
        }

        [HttpPost]
        public async Task<Decimal> Post(OrderRequest request)
        {
            // Todo : Depending the context
            // check that connected user, is the user in the order request
            return await orderService.CalculateOrder(request);
        }
    }
}
