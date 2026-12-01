using System.Reflection;

namespace HotelBooking.Application.Tests
{
    public class ArchitectureTests
    {
        private static List<string> ReferencesOf(Assembly assembly) =>
            assembly.GetReferencedAssemblies().Select(a => a.Name ?? string.Empty).ToList();

        [Fact]
        public void Domain_no_depende_de_otras_capas_ni_de_EF_Core()
        {
            var references = ReferencesOf(typeof(HotelBooking.Domain.Entities.Reservation).Assembly);

            Assert.DoesNotContain(references, r =>
                r.StartsWith("HotelBooking.Application") ||
                r.StartsWith("HotelBooking.Infrastructure") ||
                r.StartsWith("Microsoft.EntityFrameworkCore"));
        }

        [Fact]
        public void Application_no_depende_de_Infrastructure_ni_de_EF_Core()
        {
            var references = ReferencesOf(typeof(HotelBooking.Application.Services.ReservationService).Assembly);

            Assert.DoesNotContain(references, r =>
                r.StartsWith("HotelBooking.Infrastructure") ||
                r.StartsWith("Microsoft.EntityFrameworkCore"));
        }
    }
}
