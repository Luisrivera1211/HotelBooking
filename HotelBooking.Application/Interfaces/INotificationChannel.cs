using HotelBooking.Application.DTOs.Notification;
using HotelBooking.Domain.Entities;

namespace HotelBooking.Application.Interfaces
{
    public interface INotificationChannel
    {
        string Name { get; }                                 
        bool CanDeliverTo(Guest guest);                      
        Task<bool> SendAsync(Guest guest, NotificationMessage message);  
    }
}