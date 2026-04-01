
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ParkingBooking.Contracts.Enums;
using ParkingBooking.Domain.Entities;
using ParkingBooking.Domain.Security;

namespace ParkingBooking.Infrastructure.Persistence;

public static class SeedData
{
    public static async Task InitializeAsync(AppDbContext dbContext, ILogger? logger = null, CancellationToken cancellationToken = default)
    {
        if (!await dbContext.Users.AnyAsync(cancellationToken))
        {
            dbContext.Users.AddRange(
                new User
                {
                    DisplayName = "System Administrator",
                    Email = "admin@room-booking.local",
                    PasswordHash = PasswordHasher.HashPassword("Admin123!"),
                    Role = UserRole.Admin,
                    CreatedAtUtc = DateTime.UtcNow
                },
                new User
                {
                    DisplayName = "Regular Employee",
                    Email = "employee@room-booking.local",
                    PasswordHash = PasswordHasher.HashPassword("Employee123!"),
                    Role = UserRole.Employee,
                    CreatedAtUtc = DateTime.UtcNow
                });

            await dbContext.SaveChangesAsync(cancellationToken);
            logger?.LogInformation("Тестовые пользователи добавлены.");
        }

        if (!await dbContext.Rooms.AnyAsync(cancellationToken))
        {            dbContext.Rooms.AddRange(
                new Room
                {
                    Name = "Место A-01",
                    Location = "Парковка А, уровень 1",
                    Capacity = 1,
                    HasProjector = true,
                    HasWhiteboard = true,
                    Description = "Удобно для электромобилей.",
                    CreatedAtUtc = DateTime.UtcNow
                },
                new Room
                {
                    Name = "Место B-12",
                    Location = "Парковка B, уровень -1",
                    Capacity = 1,
                    HasProjector = true,
                    HasWhiteboard = false,
                    Description = "Крытое место рядом с лифтом.",
                    CreatedAtUtc = DateTime.UtcNow
                });
await dbContext.SaveChangesAsync(cancellationToken);
            logger?.LogInformation("Тестовые комнаты добавлены.");
        }
    }
}
