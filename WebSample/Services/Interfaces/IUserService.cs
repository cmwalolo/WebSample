using WebSample.Models.Entities.Users;

namespace WebSample.Services.Interfaces
{
    public interface IUserService
    {
        Task<User> GetUserAsync(int id);
        UserSegmentEnum GetUserSegment(User user);
    }
}