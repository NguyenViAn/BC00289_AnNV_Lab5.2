using Xunit;
using Lab5;
using System;

public class UserManagerTests
{
    // Task 1: Test User Registration
    [Fact]
    public void Register_ShouldReturnTrue_ForNewUser()
    {
        var manager = new UserManager();
        var result = manager.Register("testUser", "pass123");
        Assert.True(result);
    }

    [Fact]
    public void Register_ShouldReturnFalse_ForDuplicateUsername()
    {
        var manager = new UserManager();
        manager.Register("testUser", "pass123");

        var result = manager.Register("testUser", "anotherPass");

        Assert.False(result);
    }

    [Fact]
    public void Register_ShouldThrowException_ForEmptyUsernameOrPassword()
    {
        var manager = new UserManager();

        Assert.Throws<ArgumentException>(() => manager.Register("", "password123"));
        Assert.Throws<ArgumentException>(() => manager.Register("testUser", ""));
        Assert.Throws<ArgumentException>(() => manager.Register("   ", "   "));
    }

    // Task 2: Test User Login
    [Fact]
    public void Login_ShouldReturnTrue_ForValidCredentials()
    {
        var manager = new UserManager();
        manager.Register("testUser", "123456");

        var result = manager.Login("testUser", "123456");

        Assert.True(result);
    }

    [Fact]
    public void Login_ShouldReturnFalse_ForInvalidCredentials()
    {
        var manager = new UserManager();
        manager.Register("testUser", "123456");

        var result = manager.Login("testUser", "wrong");

        Assert.False(result);
    }

    // Task 3: Edge cases
    [Fact]
    public void Register_ShouldHandleCaseSensitivity_ForUsername()
    {
        var manager = new UserManager();
        manager.Register("testUser", "password123");

        // "TestUser" is different from "testUser" (case-sensitive) -> allowed
        var result = manager.Register("TestUser", "password123");

        Assert.True(result);
    }

    [Fact]
    public void Login_ShouldReturnFalse_ForUnregisteredUser()
    {
        var manager = new UserManager();

        var result = manager.Login("unregistered", "password123");

        Assert.False(result);
    }

    // Task 4: Data-driven test (3 cases) -> total 10 tests
    // Seed user1/pass1 first so the first case is duplicate
    [Theory]
    [InlineData("user1", "pass1", false)] // duplicate because already seeded
    [InlineData("user2", "pass2", true)]
    [InlineData("user3", "pass3", true)]
    public void Register_ShouldHandleMultipleUsers(string username, string password, bool expected)
    {
        var manager = new UserManager();

        // Seed one user first to check duplicate
        manager.Register("user1", "pass1");

        var result = manager.Register(username, password);

        Assert.Equal(expected, result);
    }
}
