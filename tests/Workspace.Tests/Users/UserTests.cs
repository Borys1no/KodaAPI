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

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Constructor_InvalidName_ThrowsArgumentException(string? name)
    {
        //Arrange: prepara los datos
        const string email = "ana@ejemplo.com";
        const string passwordHash = "fake-hash-for-testing";

        //Act + Assert: comprueba que el constructor rechaza el nombre
        var exception = Assert.Throws<ArgumentException>(
            () => new User(name!, email, passwordHash)
        );
        Assert.Equal("name", exception.ParamName);

    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Constructor_InvalidEmail_ThrowsArgumentException(string? email)
    {
        // Arrange
        const string name = "Ana Gomez";
        const string passwordHash = "fake-hash-for-testing";



        // Act
        var exception = Assert.Throws<ArgumentException>(
            () => new User(name, email!, passwordHash)
        );

        //Assert
        Assert.Equal("email", exception.ParamName);

    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]

    public void Constructor_InvalidPasswordHash_ThrowsArgumentException(string? passwordHash)
    {
        const string name = "ana Galarza";
        const string email = "ana@ejemplo.com";


        var exception = Assert.Throws<ArgumentException>(
            () => new User(name, email, passwordHash!)
        );

        Assert.Equal("passwordHash", exception.ParamName);
    }

}
