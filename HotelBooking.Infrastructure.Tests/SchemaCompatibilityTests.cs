using HotelBooking.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Infrastructure.Tests
{
    public class SchemaCompatibilityTests
    {
        private static string GenerateScript()
        {
            var options = new DbContextOptionsBuilder<HotelBookingDbContext>()
                .UseSqlServer("Server=(local);Database=SoloParaGenerarElModelo;Trusted_Connection=True;TrustServerCertificate=True")
                .Options;

            using var context = new HotelBookingDbContext(options);
            return context.Database.GenerateCreateScript();
        }

        [Fact]
        public void El_modelo_mantiene_las_mismas_tablas()
        {
            var script = GenerateScript();

            foreach (var table in new[] { "Hotels", "Blocks", "Floors", "RoomTypes", "Rooms", "Guests",
                                          "Employees", "Reservations", "Notifications", "AuditLogs" })
                Assert.Contains($"CREATE TABLE [{table}]", script);
        }

        [Fact]
        public void Reservations_mantiene_sus_columnas_y_tipos()
        {
            var script = GenerateScript();

            foreach (var column in new[] { "[CheckIn]", "[CheckOut]", "[GuestCount]", "[Total] decimal(10,2)",
                                           "[Status] nvarchar", "[RoomId]", "[GuestId]",
                                           "[CreatedAt]", "[CreatedBy]", "[UpdatedAt]", "[UpdatedBy]" })
                Assert.Contains(column, script);
        }
    }
}
