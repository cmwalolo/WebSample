namespace WebSample.Services.Procuts
{

    public partial class OrderService
    {
        public class OrderRequest
        {
            public class OrderLine
            {
                public int ProductId { get; set; }
                public int Quantity { get; set; }
            }

            public int UserId { get; set; }
            public List<OrderLine> OrderLines { get; set; }
        }


    }
}
