using System;
using System.Collections.Generic;
using System.Linq;
using PRN232.Lab1.IdentityService.Entities;

namespace PRN232.Lab1.IdentityService.Data
{
    public static class IdentityDbInitializer
    {
        public static void Initialize(IdentityDbContext context)
        {
            try
            {
                context.Database.EnsureCreated();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Database initialization warning: {ex.Message}");
            }

            if (!context.Users.Any())
            {
                var adminPasswordHash = BCrypt.Net.BCrypt.HashPassword("123456");
                var userPasswordHash = BCrypt.Net.BCrypt.HashPassword("123456");
                context.Users.AddRange(new List<User>
                {
                    new User { Username = "admin", PasswordHash = adminPasswordHash, Role = "Admin" },
                    new User { Username = "user", PasswordHash = userPasswordHash, Role = "User" }
                });
                context.SaveChanges();
            }
        }
    }
}
