using CoreWCF.Configuration;
using Microsoft.EntityFrameworkCore;
using ParkingBooking.Application.Services;
using ParkingBooking.Domain.Interfaces;
using ParkingBooking.Infrastructure.Persistence;
using ParkingBooking.Infrastructure.Repositories;
using ParkingBooking.ServiceHost.Security;
using ParkingBooking.ServiceHost.Services;

namespace ParkingBooking.ServiceHost.Extensions;

public static class ServiceRegistrationExtensions
{
    public static IServiceCollection AddParkingBookingServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
                               ?? "Data Source=room_booking.db";

        services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRoomRepository, RoomRepository>();
        services.AddScoped<IBookingRepository, BookingRepository>();

        services.AddScoped<AuthAppService>();
        services.AddScoped<RoomAppService>();
        services.AddScoped<BookingAppService>();

        services.AddSingleton<ISessionManager, InMemorySessionManager>();

        services.AddScoped<AuthService>();
        services.AddScoped<RoomService>();
        services.AddScoped<BookingService>();

        services.AddServiceModelServices();
        services.AddServiceModelMetadata();

        return services;
    }
}
