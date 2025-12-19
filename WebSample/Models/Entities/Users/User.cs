namespace WebSample.Models.Entities.Users
{
    public class User : DataObject
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public List<EntityType> Entities { get; set; } = new();
    }
}
