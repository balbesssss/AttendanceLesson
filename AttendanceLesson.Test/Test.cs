using AttendanceLesson.DataBase.Models;
using AttendanceLesson.Service;
using Microsoft.AspNetCore.Identity;
using AttendanceLesson.DTO;
using Microsoft.Extensions.Configuration;

namespace AttendanceLesson.Test;

public class GroupTest
{
    [Fact]
    public void CreateLogBook()
    {
        var lognook = new Logbook(1, DateTime.Now, 1, 1, 2,TimeSpan.FromHours(1), true, Status.Forgot);
        Assert.Equal(1, lognook.UserPlaceId);
        Assert.Equal(1, lognook.UserId);
        Assert.Equal(1, lognook.GroupId);
        Assert.Equal(2, lognook.LessonId);
        Assert.Equal(TimeSpan.FromHours(1), lognook.AbsenceDuration);
        Assert.True(lognook.IsPresent);
        Assert.Equal(Status.Forgot, lognook.AbsenceReason);
    }

    [Fact]
    public async Task GetJWT()
    {
        var inMemorySettings = new Dictionary<string,string?>
        {
            {"JWT:Key", "wtf_is_my_key_fucking_thief_you_cant_take_it"},
            {"JWT:Issuer", "attendance"},
            {"JWT:Audience", "attendance"}
        };

        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(inMemorySettings)
            .Build();
            
        var hasher = new PasswordHasher<CreateUser>();
        var dto = new CreateUser("admin", "admin", 1);
        var user = new User("admin", 1, hasher.HashPassword(dto, "admin"));
        var role = new Role("admin");
        user.Role = role;
        var t1 = JWT.GenToken(user,configuration);
        await Task.Delay(1000);
        var t2 = JWT.GenToken(user,configuration);
        Assert.NotEqual(t1,t2);
    }
}
