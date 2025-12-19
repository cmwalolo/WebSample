using WebSample.Data.Interfaces.Repositories;
using WebSample.Models.Entities.Users;

namespace WebSample.Data.Repositories
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository()
        {
            Values = new List<User>
            {
                new User {  Id = 1,
                            FirstName = "John",
                            LastName = "Doe",
                            Entities = new List<EntityType>
                            {
                                new EntityType { Type = EntityTypeEnum.Private}
                            }
                },
                new User {  Id = 2,
                            FirstName = "Laurent",
                            LastName = "Lequenne",
                            Entities = new List<EntityType>
                            {
                                new EntityType { Type = EntityTypeEnum.Customer, EntityId = 1 }
                            }
                },
                new User {  Id = 3,
                            FirstName = "Leander",
                            LastName = "Lequenne",
                            Entities = new List<EntityType>
                            {
                                new EntityType { Type = EntityTypeEnum.Customer, EntityId = 3 }
                            }
                },
                new User {  Id = 4,
                            FirstName = "Joe",
                            LastName = "Big",
                            Entities = new List<EntityType>
                            {
                                new EntityType { Type = EntityTypeEnum.Customer, EntityId = 3 }
                            }
                },
                new User {  Id = 5,
                            FirstName = "Joe",
                            LastName = "Ghost",
                            Entities = new List<EntityType>
                            {
                                new EntityType { Type = EntityTypeEnum.Customer, EntityId = 500 }
                            }
                }
            };
        }
        /// <summary>
        /// Fetches a user by its id.   
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="KeyNotFoundException"></exception>
        public async Task<User> GetUserAsync(int id)
        {
            var user = await GetByIdAsync(id);
            if (user == null)
            {
                throw new KeyNotFoundException($"User with id {id} not found.");
            }
            return user;
        }
    }
}
