using Microsoft.Extensions.DependencyInjection;
using WebSample.Models.Entities.Users;
using WebSample.Services.Interfaces;
using Xunit;

public class UserServiceTests : IClassFixture<DiFixture>
{
    private readonly IUserService userService;

    public UserServiceTests(DiFixture fixture)
    {
        userService = fixture.Provider.GetRequiredService<IUserService>();
    }

    [Fact]
    public async Task LoadExistingUser()
    {
        var user = await userService.GetUserAsync(1);
        Xunit.Assert.NotNull(user);
    }

    [Fact]
    public async Task LoadUnexistingUser()
    {
        await Xunit.Assert.ThrowsAsync<KeyNotFoundException>(
            () => userService.GetUserAsync(10)
        );
    }

    [Fact]
    public async Task LoadWithUnexistingEntity()
    {
        await Xunit.Assert.ThrowsAsync<KeyNotFoundException>(
            () => userService.GetUserAsync(5)
        );
    }

    [Fact]
    public async Task GetPrivateUserSegment()
    {
        var user = await userService.GetUserAsync(1);
        var segment = userService.GetUserSegment(user);
        Xunit.Assert.Equal(segment, UserSegmentEnum.Private);
    }

    [Fact]
    public async Task GetNormalProfileSegment()
    {
        var user = await userService.GetUserAsync(3);
        var segment = userService.GetUserSegment(user);
        Xunit.Assert.Equal(segment, UserSegmentEnum.NormalProfile);
    }

    [Fact]
    public async Task GetHighProfileSegment()
    {
        var user = await userService.GetUserAsync(2);
        var segment = userService.GetUserSegment(user);
        Xunit.Assert.Equal(segment, UserSegmentEnum.HighProfile);
    }
}