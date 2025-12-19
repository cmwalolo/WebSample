using WebSample.Data.Interfaces.Repositories;
using WebSample.Models.Entities.Users;
using WebSample.Services.Interfaces;

namespace WebSample.Services.Users
{
    public class UserService : IUserService
    {
        protected readonly IUserRepository userRepository;
        protected readonly IEntityRepository entityRepository;
        public UserService(IUserRepository userRepository, IEntityRepository entityRepository)
        {
            this.userRepository = userRepository;
            this.entityRepository = entityRepository;
        }

        public async Task<User> GetUserAsync(int id)
        {
            var user = await userRepository.GetUserAsync(id);

            var entities = user.Entities.Where(e => e.EntityId != 0).ToList();
            await Task.WhenAll(
                entities.Select(async e =>
                    e.Entity = await entityRepository.GetEntityAsync(e.EntityId))
            );

            return user;
        }

        public UserSegmentEnum GetUserSegment(User user)
        {
            int userSegment = (int)UserSegmentEnum.NotSet;

            foreach (var entity in user.Entities)
            {
                switch (entity.Type)
                {
                    case EntityTypeEnum.Private:
                        userSegment = System.Math.Max(userSegment, (int)UserSegmentEnum.Private);
                        break;
                    case EntityTypeEnum.Customer:
                        var seg = entity.Entity?.AnnualIncome >= 10000000 ? (int)UserSegmentEnum.HighProfile : (int)UserSegmentEnum.NormalProfile;
                        userSegment = System.Math.Max(userSegment, seg);
                        break;
                }
            }

            return (UserSegmentEnum)userSegment;
        }
    }
}
