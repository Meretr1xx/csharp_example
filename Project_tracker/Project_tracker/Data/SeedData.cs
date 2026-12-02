
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Project_tracker.Models;

namespace Project_tracker.Data
{
    public static class SeedData
    {
        public static async Task Initialize(
            AppDbContext context,
            IPasswordHasher<User> passwordHasher)
        {
            // Проверяем, существует ли администратор
            var admin = await context.Users
                .FirstOrDefaultAsync(u => u.Role == "Admin");

            if (admin != null)
            {
                // Если администратор уже существует,
                // подтверждаем его email
                if (!admin.EmailConfirmed)
                {
                    admin.EmailConfirmed = true;
                    await context.SaveChangesAsync();
                }

                return;
            }

            // Не создаём дубликат, если такая почта уже занята
            bool emailExists = await context.Users
                .AnyAsync(u => u.Email == "admin@test.com");

            if (emailExists)
                return;

            // Создаём тестового администратора
            var newAdmin = new User
            {
                Username = "super_admin",
                Email = "admin@test.com",
                Role = "Admin",
                EmailConfirmed = true
            };

            newAdmin.PasswordHash = passwordHasher.HashPassword(
                newAdmin,
                "123"
            );

            context.Users.Add(newAdmin);

            await context.SaveChangesAsync();
        }
    }
}
