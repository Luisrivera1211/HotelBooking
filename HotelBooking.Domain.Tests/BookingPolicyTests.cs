using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Enums;
using HotelBooking.Domain.Rules;
using HotelBooking.Domain.Services;

namespace HotelBooking.Domain.Tests
{
    public class BookingPolicyTests
    {
        private static readonly List<Reservation> Ninguna = new();

        [Fact]
        public void Reserva_exitosa_calcula_el_total_noches_por_tarifa()
        {
            var result = BookingPolicy.Evaluate(Build.NewRoom(), Build.NewFloor(), Build.NewType(rate: 100m),
                Build.Period(2, 3), guestCount: 2, Ninguna);

            Assert.True(result.Success);
            Assert.Equal(300m, result.Value);
        }

        [Fact]
        public void Habitacion_que_no_esta_disponible_se_rechaza()
        {
            var result = BookingPolicy.Evaluate(Build.NewRoom(status: RoomStatus.Maintenance), Build.NewFloor(), Build.NewType(),
                Build.Period(2, 3), 2, Ninguna);

            Assert.False(result.Success);
            Assert.Equal(ErrorType.Conflict, result.Error!.Type);
            Assert.Equal(BookingMessages.RoomStatusNotAvailable, result.Error.Message);
        }

        [Fact]
        public void Piso_inactivo_se_rechaza()
        {
            var result = BookingPolicy.Evaluate(Build.NewRoom(), Build.NewFloor(active: false), Build.NewType(),
                Build.Period(2, 3), 2, Ninguna);

            Assert.False(result.Success);
            Assert.Equal(BookingMessages.FloorInactive, result.Error!.Message);
        }

        [Fact]
        public void Mas_huespedes_que_la_capacidad_se_rechaza()
        {
            var result = BookingPolicy.Evaluate(Build.NewRoom(), Build.NewFloor(), Build.NewType(capacity: 2),
                Build.Period(2, 3), guestCount: 3, Ninguna);

            Assert.False(result.Success);
            Assert.Equal(ErrorType.Validation, result.Error!.Type);
            Assert.Equal(BookingMessages.GuestCapacityExceeded, result.Error.Message);
        }

        [Fact]
        public void Reserva_rechazada_por_solapamiento_con_una_reserva_activa()
        {
            var existente = new List<Reservation> { Build.NewReservation(10, roomId: 1, daysFromToday: 3, nights: 3) };

            var result = BookingPolicy.Evaluate(Build.NewRoom(), Build.NewFloor(), Build.NewType(),
                Build.Period(4, 2), 2, existente);

            Assert.False(result.Success);
            Assert.Equal(ErrorType.Conflict, result.Error!.Type);
            Assert.Equal(BookingMessages.RoomNotAvailable, result.Error.Message);
        }

        [Fact]
        public void Una_reserva_cancelada_no_bloquea_la_habitacion()
        {
            var existente = new List<Reservation> { Build.NewReservation(10, 1, 3, 3, cancelled: true) };

            var result = BookingPolicy.Evaluate(Build.NewRoom(), Build.NewFloor(), Build.NewType(),
                Build.Period(4, 2), 2, existente);

            Assert.True(result.Success);
        }

        [Fact]
        public void Reservas_consecutivas_en_la_misma_habitacion_son_validas()
        {
            var existente = new List<Reservation> { Build.NewReservation(10, 1, 2, 3) };   // sale el dia 5

            var result = BookingPolicy.Evaluate(Build.NewRoom(), Build.NewFloor(), Build.NewType(),
                Build.Period(5, 2), 2, existente);                                          // entra el dia 5

            Assert.True(result.Success);
        }

        [Fact]
        public void Las_reservas_de_otra_habitacion_no_afectan()
        {
            var existente = new List<Reservation> { Build.NewReservation(10, roomId: 2, daysFromToday: 3, nights: 3) };

            var result = BookingPolicy.Evaluate(Build.NewRoom(id: 1), Build.NewFloor(), Build.NewType(),
                Build.Period(3, 3), 2, existente);

            Assert.True(result.Success);
        }

        [Fact]
        public void Al_modificar_no_choca_con_la_propia_reserva()
        {
            var propia = Build.NewReservation(10, 1, 3, 3);

            var result = BookingPolicy.Evaluate(Build.NewRoom(), Build.NewFloor(), Build.NewType(),
                Build.Period(3, 4), 2, new List<Reservation> { propia }, excludeReservationId: 10);

            Assert.True(result.Success);
            Assert.Equal(400m, result.Value);
        }

        [Fact]
        public void Cantidad_de_huespedes_debe_ser_mayor_que_cero()
        {
            Assert.False(BookingPolicy.ValidateGuestCount(0).Success);
            Assert.True(BookingPolicy.ValidateGuestCount(1).Success);
        }
    }
}
