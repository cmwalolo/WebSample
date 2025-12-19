using WebSample.Models.Entities.Users;

namespace WebSample.Data.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<User> GetUserAsync(int id);
    }
}