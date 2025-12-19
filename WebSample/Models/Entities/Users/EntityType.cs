namespace WebSample.Models.Entities.Users
{
    public class EntityType : DataObject
    {
        public EntityTypeEnum Type { get; set; }
        public int EntityId { get; set; } = 0;
        public Entity Entity { get; set; }
    }
}
