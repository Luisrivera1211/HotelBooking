using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Enums;
using HotelBooking.Domain.Rules;

namespace HotelBooking.Domain.Tests
{
    public class ReservationTests
    {
        private static Reservation Nueva() =>
            Reservation.Create(1, 1, Build.Period(2, 3), 2, 300m);

        [Fact]
        public void Toda_reserva_nace_pendiente()
        {
            var reservation = Nueva();

            Assert.Equal(ReservationStatus.Pending, reservation.Status);
            Assert.Equal(300m, reservation.Total);
        }

        [Fact]
        public void Confirmar_una_reserva_pendiente_la_deja_confirmada()
        {
            var reservation = Nueva();

            var result = reservation.Confirm();

            Assert.True(result.Success);
            Assert.Equal(ReservationStatus.Confirmed, reservation.Status);
        }

        [Fact]
        public void Confirmar_dos_veces_se_rechaza()
        {
            var reservation = Nueva();
            reservation.Confirm();

            var result = reservation.Confirm();

            Assert.False(result.Success);
            Assert.Equal(ErrorType.Conflict, result.Error!.Type);
            Assert.Equal(BookingMessages.ReservationNotConfirmable, result.Error.Message);
        }

        [Fact]
        public void Cancelar_dos_veces_se_rechaza()
        {
            var reservation = Nueva();
            Assert.True(reservation.Cancel().Success);

            var result = reservation.Cancel();

            Assert.False(result.Success);
            Assert.Equal(BookingMessages.ReservationNotCancellable, result.Error!.Message);
        }

        [Fact]
        public void Una_reserva_cancelada_no_se_puede_modificar()
        {
            var reservation = Nueva();
            reservation.Cancel();

            var result = reservation.Reschedule(1, Build.Period(5, 2), 2, 200m);

            Assert.False(result.Success);
            Assert.Equal(BookingMessages.ReservationNotModifiable, result.Error!.Message);
            Assert.Equal(300m, reservation.Total);   // no cambió nada
        }

        [Fact]
        public void Cambiar_las_fechas_es_un_cambio_significativo()
        {
            var reservation = Nueva();

            var result = reservation.Reschedule(1, Build.Period(5, 2), 2, 200m);

            Assert.True(result.Success);
            Assert.True(result.Value);
            Assert.Equal(200m, reservation.Total);
        }

        [Fact]
        public void Cambiar_solo_la_cantidad_de_huespedes_no_es_significativo()
        {
            var reservation = Nueva();

            var result = reservation.Reschedule(1, Build.Period(2, 3), 1, 300m);

            Assert.True(result.Success);
            Assert.False(result.Value);
            Assert.Equal(1, reservation.GuestCount);
        }
    }
}
