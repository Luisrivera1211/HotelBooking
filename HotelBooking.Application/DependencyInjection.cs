using HotelBooking.Application.Interfaces;
using HotelBooking.Application.Services;
using HotelBooking.Application.Services.Channels;
using Microsoft.Extensions.DependencyInjection;

namespace HotelBooking.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IHotelService, HotelService>();
            services.AddScoped<IBlockService, BlockService>();
            services.AddScoped<IFloorService, FloorService>();
            services.AddScoped<IRoomTypeService, RoomTypeService>();
            services.AddScoped<IRoomService, RoomService>();
            services.AddScoped<IGuestService, GuestService>();
            services.AddScoped<IEmployeeService, EmployeeService>();
            services.AddScoped<IAvailabilityService, AvailabilityService>();
            services.AddScoped<INotificationService, NotificationService>();
            services.AddScoped<IReservationService, ReservationService>();
            services.AddScoped<INotificationChannel, EmailChannel>();
            services.AddScoped<IAuditService, AuditService>();

            return services;
        }
    }
}
