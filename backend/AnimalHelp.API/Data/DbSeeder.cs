using AnimalHelp.API.Entities;
using AnimalHelp.API.Enums;
using Microsoft.EntityFrameworkCore;

namespace AnimalHelp.API.Data {
  public static class DbSeeder {
    public static async Task SeedAsync (AppDbContext context) {
      await context.Database.MigrateAsync();

      if (!await context.Users.AnyAsync(u => u.Email == "admin@animalhelp.com")) {
        context.Users.Add(new User {
          FullName = "System Admin",
          Email = "admin@animalhelp.com",
          PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
          Role = UserRole.Admin,
          Region = "Kyiv",
          CreatedAt = DateTime.UtcNow
        });
      }

      if (!await context.Users.AnyAsync(u => u.Email == "volunteer@animalhelp.com")) {
        context.Users.Add(new User {
          FullName = "Main Volunteer",
          Email = "volunteer@animalhelp.com",
          PasswordHash = BCrypt.Net.BCrypt.HashPassword("Volunteer123!"),
          Role = UserRole.Volunteer,
          Region = "Kharkiv",
          CreatedAt = DateTime.UtcNow
        });
      }

      if (!await context.Users.AnyAsync(u => u.Email == "user@animalhelp.com")) {
        context.Users.Add(new User {
          FullName = "Test User",
          Email = "user@animalhelp.com",
          PasswordHash = BCrypt.Net.BCrypt.HashPassword("User123!"),
          Role = UserRole.User,
          Region = "Lviv",
          CreatedAt = DateTime.UtcNow
        });
      }

      await context.SaveChangesAsync();
    }
  }
}