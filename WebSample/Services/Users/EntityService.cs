using WebSample.Data.Interfaces.Repositories;
using WebSample.Models.Entities.Users;
using WebSample.Services.Interfaces;

namespace WebSample.Services.Users
{
    public class EntityService : IEntityService
    {
        protected readonly IEntityRepository entityRepository;
        public EntityService(IEntityRepository entityRepository)
        {
            this.entityRepository = entityRepository;
        }

        public async Task<Entity> GetEntityAsync(int id)
        {
            return await entityRepository.GetEntityAsync(id);
        }
    }
}
