using System;

namespace Lab5
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            var userManager = new UserManager();

            Console.WriteLine("=== Demo Lab 2: Login, Registration Test ===");

            // Demo: Register a new user
            var reg1 = userManager.Register("testUser", "123456");
            Console.WriteLine($"Register testUser/123456: {reg1}");

            // Try registering with a duplicate username (case-sensitive -> exact match)
            var reg2 = userManager.Register("testUser", "anotherPass");
            Console.WriteLine($"Register duplicate testUser: {reg2}");

            // Try registering with a different case in username -> allowed
            var reg3 = userManager.Register("TestUser", "abc");
            Console.WriteLine($"Register TestUser/abc (case-sensitive username): {reg3}");

            // Demo: Login with correct credentials
            var loginOk = userManager.Login("testUser", "123456");
            Console.WriteLine($"Login testUser with correct password: {loginOk}");

            // Demo: Login with wrong password
            var loginWrong = userManager.Login("testUser", "wrong");
            Console.WriteLine($"Login testUser with wrong password: {loginWrong}");

            // Demo: Login with an unregistered username
            var loginUnknown = userManager.Login("unknown", "123456");
            Console.WriteLine($"Login unknown: {loginUnknown}");

            Console.WriteLine("=== End demo. Use `dotnet test` or Test Explorer to run unit tests. ===");
        }
    }
}
