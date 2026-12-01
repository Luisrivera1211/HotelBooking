using HotelBooking.Domain.Enums;
using HotelBooking.Domain.Rules;
using HotelBooking.Domain.ValueObjects;

namespace HotelBooking.Domain.Tests
{
    public class StayPeriodTests
    {
        [Fact]
        public void Salida_antes_de_la_entrada_se_rechaza()
        {
            var result = StayPeriod.Create(Build.Today.AddDays(5), Build.Today.AddDays(3), Build.Today);

            Assert.False(result.Success);
            Assert.Equal(ErrorType.Validation, result.Error!.Type);
            Assert.Equal(BookingMessages.InvalidDates, result.Error.Message);
        }

        [Fact]
        public void Entrada_y_salida_el_mismo_dia_se_rechaza()
        {
            var result = StayPeriod.Create(Build.Today.AddDays(2), Build.Today.AddDays(2), Build.Today);

            Assert.False(result.Success);
            Assert.Equal(BookingMessages.InvalidDates, result.Error!.Message);
        }

        [Fact]
        public void Entrada_en_el_pasado_se_rechaza()
        {
            var result = StayPeriod.Create(Build.Today.AddDays(-1), Build.Today.AddDays(2), Build.Today);

            Assert.False(result.Success);
            Assert.Equal(ErrorType.Validation, result.Error!.Type);
            Assert.Equal(BookingMessages.PastDates, result.Error.Message);
        }

        [Fact]
        public void Entrada_hoy_es_valida_y_cuenta_las_noches()
        {
            var result = StayPeriod.Create(Build.Today, Build.Today.AddDays(3), Build.Today);

            Assert.True(result.Success);
            Assert.Equal(3, result.Value.Nights);
        }

        [Fact]
        public void Ignora_la_hora_y_conserva_solo_la_fecha()
        {
            var result = StayPeriod.Create(Build.Today.AddDays(1).AddHours(15), Build.Today.AddDays(2).AddHours(9), Build.Today);

            Assert.True(result.Success);
            Assert.Equal(Build.Today.AddDays(1), result.Value.CheckIn);
            Assert.Equal(1, result.Value.Nights);
        }

        [Fact]
        public void Estadias_consecutivas_no_se_solapan()
        {
            var period = Build.Period(1, 3);

            Assert.False(period.Overlaps(period.CheckOut, period.CheckOut.AddDays(2)));
            Assert.True(period.Overlaps(period.CheckIn.AddDays(1), period.CheckOut.AddDays(1)));
        }
    }
}
