namespace WebSample.Models.Entities.Products
{
    public class Product : DataObject
    {
        public string Name { get; set; } = string.Empty;
        public List<ProductPrice> Prices { get; set; } = new();
    }
}
