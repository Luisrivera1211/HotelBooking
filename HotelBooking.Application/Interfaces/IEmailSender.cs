namespace HotelBooking.Application.Interfaces
{
    public interface IEmailSender
    {
        Task<bool> SendAsync(string to, string subject, string htmlBody, string? plainBody = null);
    }
}
