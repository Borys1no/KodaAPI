using System;
using Xunit;
using Workspace.Entities.Users;

public class UserTest
{
    [Fact]
    public void Constructor_ValidParameters_InitializesPropertiesCorrectly()
    {
        var expectedName = "Ana Gomez";
        var expectedEmail = "ana@ejemplo.com";
        var expectedPasswordHash = "fake-hash-for-testing";

        var user = new User(expectedName, expectedEmail, expectedPasswordHash);

        Assert.NotEqual(Guid.Empty, user.Id);
        Assert.Equal(expectedName, user.Name);
        Assert.Equal(expectedEmail, user.Email);
        Assert.Equal(expectedPasswordHash, user.PasswordHash);
        Assert.NotEqual(default(DateTimeOffset), user.CreatedAt);
        Assert.True(user.IsActive);



    }
}
