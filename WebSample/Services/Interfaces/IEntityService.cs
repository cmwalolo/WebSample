using WebSample.Models.Entities.Users;

namespace WebSample.Services.Interfaces
{
    public interface IEntityService
    {
        Task<Entity> GetEntityAsync(int id);
    }
}