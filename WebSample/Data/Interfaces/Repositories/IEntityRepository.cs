using WebSample.Models.Entities.Users;

namespace WebSample.Data.Interfaces.Repositories
{
    public interface IEntityRepository
    {
        Task<Entity> GetEntityAsync(int id);
    }
}