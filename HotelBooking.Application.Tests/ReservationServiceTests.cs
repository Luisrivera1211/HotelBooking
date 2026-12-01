using HotelBooking.Application.DTOs.Reservation;
using HotelBooking.Application.Results;
using HotelBooking.Domain.Enums;

namespace HotelBooking.Application.Tests
{
    public class ReservationServiceTests
    {
        private static CreateReservationDto Solicitud(int desdeHoy, int noches, int huespedes = 2) => new()
        {
            RoomId = 1,
            GuestId = 1,
            CheckIn = BookingFixture.Today.AddDays(desdeHoy),
            CheckOut = BookingFixture.Today.AddDays(desdeHoy + noches),
            GuestCount = huespedes
        };

        [Fact]
        public async Task Reserva_exitosa_queda_pendiente_con_el_total_calculado()
        {
            var fx = new BookingFixture(rate: 100m);

            var result = await fx.Service.CreateAsync(Solicitud(desdeHoy: 2, noches: 3));

            Assert.True(result.Success);
            Assert.Equal(ReservationStatus.Pending, result.Data!.Status);
            Assert.Equal(300m, result.Data.Total);
            Assert.Equal("101", result.Data.RoomNumber);
            Assert.Single(fx.Reservations.All);
        }

        [Fact]
        public async Task Reserva_rechazada_por_fecha_pasada_no_guarda_nada()
        {
            var fx = new BookingFixture();

            var result = await fx.Service.CreateAsync(Solicitud(desdeHoy: -1, noches: 3));

            Assert.False(result.Success);
            Assert.Equal(ErrorType.Validation, result.ErrorType);
            Assert.Equal(ErrorMessages.PastDates, result.Message);
            Assert.Empty(fx.Reservations.All);
        }

        [Fact]
        public async Task Reserva_rechazada_por_solapamiento_con_otra_reserva_activa()
        {
            var fx = new BookingFixture();
            Assert.True((await fx.Service.CreateAsync(Solicitud(2, 3))).Success);

            var result = await fx.Service.CreateAsync(Solicitud(desdeHoy: 3, noches: 2));

            Assert.False(result.Success);
            Assert.Equal(ErrorType.Conflict, result.ErrorType);
            Assert.Equal(ErrorMessages.RoomNotAvailable, result.Message);
            Assert.Single(fx.Reservations.All);
        }

        [Fact]
        public async Task Reserva_rechazada_si_supera_la_capacidad()
        {
            var fx = new BookingFixture(capacity: 2);

            var result = await fx.Service.CreateAsync(Solicitud(2, 3, huespedes: 4));

            Assert.False(result.Success);
            Assert.Equal(ErrorMessages.GuestCapacityExceeded, result.Message);
            Assert.Empty(fx.Reservations.All);
        }

        [Fact]
        public async Task Reserva_rechazada_si_la_habitacion_no_esta_disponible()
        {
            var fx = new BookingFixture(roomStatus: RoomStatus.Maintenance);

            var result = await fx.Service.CreateAsync(Solicitud(2, 3));

            Assert.False(result.Success);
            Assert.Equal(ErrorType.Conflict, result.ErrorType);
            Assert.Equal(ErrorMessages.RoomStatusNotAvailable, result.Message);
        }

        [Fact]
        public async Task Cancelar_libera_la_habitacion_para_reservar_las_mismas_fechas()
        {
            var fx = new BookingFixture();
            var primera = await fx.Service.CreateAsync(Solicitud(2, 3));

            var cancelada = await fx.Service.CancelAsync(primera.Data!.Id);
            var otra = await fx.Service.CreateAsync(Solicitud(2, 3));

            Assert.True(cancelada.Success);
            Assert.Equal(ReservationStatus.Cancelled, cancelada.Data!.Status);
            Assert.True(otra.Success);
        }

        [Fact]
        public async Task Confirmar_dos_veces_se_rechaza_y_notifica_una_sola_vez()
        {
            var fx = new BookingFixture();
            var creada = await fx.Service.CreateAsync(Solicitud(2, 3));

            var primera = await fx.Service.ConfirmAsync(creada.Data!.Id);
            var segunda = await fx.Service.ConfirmAsync(creada.Data.Id);

            Assert.True(primera.Success);
            Assert.Equal(ReservationStatus.Confirmed, primera.Data!.Status);
            Assert.False(segunda.Success);
            Assert.Equal(ErrorType.Conflict, segunda.ErrorType);
            Assert.Equal(ErrorMessages.ReservationNotConfirmable, segunda.Message);
            Assert.Single(fx.Notifications.Requested);
        }

        [Fact]
        public async Task Modificar_fechas_recalcula_el_total_y_notifica()
        {
            var fx = new BookingFixture(rate: 100m);
            var creada = await fx.Service.CreateAsync(Solicitud(2, 3));

            var result = await fx.Service.ModifyAsync(creada.Data!.Id, new ModifyReservationDto
            {
                RoomId = 1,
                CheckIn = BookingFixture.Today.AddDays(2),
                CheckOut = BookingFixture.Today.AddDays(8),
                GuestCount = 2
            });

            Assert.True(result.Success);
            Assert.Equal(600m, result.Data!.Total);
            Assert.Equal(NotificationType.Modification, Assert.Single(fx.Notifications.Requested));
        }
    }
}
