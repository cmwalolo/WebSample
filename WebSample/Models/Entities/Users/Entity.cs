namespace WebSample.Models.Entities.Users
{
    public class Entity : DataObject
    {
        public string Name { get; set; } = string.Empty;
        public string Vat { get; set; } = string.Empty;
        public string CompanyRegistration { get; set; } = string.Empty;
        public decimal AnnualIncome { get; set; } = 0;
    }
}
