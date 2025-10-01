using System;
using Lab5;
using Xunit;

namespace TestLab5
{
    public class UnitTest1
    {
        [Fact]
        public void Register_ShouldReturnTrue_ForNewUser()
        {
            var manager = new UserManager();
            Assert.True(manager.Register("user1", "pass1"));
        }

        [Fact]
        public void Register_ShouldReturnFalse_ForDuplicateUsername()
        {
            var manager = new UserManager();
            manager.Register("user1", "pass1");
            Assert.False(manager.Register("user1", "pass2"));
        }

        [Theory]
        [InlineData(null, "pass1")]
        [InlineData("user1", null)]
        [InlineData("", "pass1")]
        [InlineData("user1", "")]
        [InlineData("   ", "pass1")]
        [InlineData("user1", "   ")]
        public void Register_ShouldThrowException_ForEmptyUsernameOrPassword(string username, string password)
        {
            var manager = new UserManager();
            Assert.Throws<ArgumentException>(() => manager.Register(username, password));
        }

        [Fact]
        public void Login_ShouldReturnTrue_ForValidCredentials()
        {
            var manager = new UserManager();
            manager.Register("user1", "pass1");
            Assert.True(manager.Login("user1", "pass1"));
        }

        [Fact]
        public void Login_ShouldReturnFalse_ForInvalidCredentials()
        {
            var manager = new UserManager();
            manager.Register("user1", "pass1");
            Assert.False(manager.Login("user1", "wrongpass"));
        }

        [Fact]
        public void Register_ShouldHandleCaseSensitivity_ForUsername()
        {
            var manager = new UserManager();
            Assert.True(manager.Register("testUser", "pass1"));
            Assert.True(manager.Register("TestUser", "pass2"));
        }

        [Fact]
        public void Login_ShouldReturnFalse_ForUnregisteredUser()
        {
            var manager = new UserManager();
            Assert.False(manager.Login("nouser", "nopass"));
        }

        [Theory]
        [InlineData("user1", "pass1", true)]
        [InlineData("user2", "pass2", true)]
        [InlineData("user1", "pass1", false)]
        public void Register_ShouldHandleMultipleUsers(string username, string password, bool expected)
        {
            var manager = new UserManager();
            manager.Register("user1", "pass1");
            manager.Register("user2", "pass2");
            var result = manager.Register(username, password);
            Assert.Equal(expected, result);
        }
    }
}
