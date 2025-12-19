using WebSample.Models.Entities.Users;

namespace WebSample.Models.Entities.Products
{
    public class ProductPrice
    {
        public UserSegmentEnum Segment { get; set; }
        public decimal Price { get; set; }
    }
}
