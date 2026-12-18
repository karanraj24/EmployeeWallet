using EmployeeWallet.Core.Entities;
using EmployeeWallet.Core.Interface;
using EmployeeWallet.Core.Enums;

namespace EmployeeWallet.Infrastructure.Data;
public static class DatabaseSeeder
{
    public static async Task SeedDatabaseAsync(AppDbContext contextc, IPasswordHasher passwordHasher)
    {
        if(contextc.Users.Any())
        {
            return; // Database has already been seeded
        }

        var users = new List<User>
        {
            new User
            {
                FullName = "John Doe",
                Email = "john.doe@wallet.com",
                PasswordHash = passwordHasher.HashPassword("Admin@123")
            }
        };

        contextc.Users.AddRange(users);
        await contextc.SaveChangesAsync();
    }

}