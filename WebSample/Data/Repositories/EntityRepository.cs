using WebSample.Data.Interfaces.Repositories;
using WebSample.Models.Entities.Users;

namespace WebSample.Data.Repositories
{
    public class EntityRepository : Repository<Entity>, IEntityRepository
    {

        public EntityRepository()
        {
            Values = new List<Entity>
            {
                new Entity { Id = 1, Name = "Entity Two", Vat = "VAT124", CompanyRegistration = "CR123", AnnualIncome= 10000000 },
                new Entity { Id = 2, Name = "Entity Three", Vat = "VAT125", CompanyRegistration = "CR123",  AnnualIncome= 10000001 },
                new Entity { Id = 3, Name = "Entity Four", Vat = "VAT126", CompanyRegistration = "CR123", AnnualIncome= 9999999},
            };
        }
        /// <summary>
        /// Returns an entity by its id.    
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="KeyNotFoundException"></exception>
        public async Task<Entity> GetEntityAsync(int id)
        {
            var entity = await GetByIdAsync(id);
            if (entity == null)
            {
                throw new KeyNotFoundException($"Entity with id {id} not found.");
            }
            return entity;
        }
    }
}
