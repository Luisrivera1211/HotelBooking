namespace HotelBooking.Domain.Rules
{
    public static class BookingMessages
    {
        public const string InvalidDates = "La fecha de salida debe ser posterior a la de entrada.";
        public const string PastDates = "No se pueden registrar reservas para fechas pasadas.";
        public const string GuestCountMustBePositive = "El campo Cantidad de huéspedes debe ser mayor que cero.";
        public const string RoomStatusNotAvailable = "La habitación no se encuentra en estado disponible.";
        public const string FloorInactive = "El piso está inactivo y no admite habitaciones ni reservas.";
        public const string GuestCapacityExceeded = "La cantidad de huéspedes supera la capacidad de la habitación.";
        public const string RoomNotAvailable = "La habitación ya no está disponible para esas fechas.";
        public const string ReservationNotConfirmable = "Solo se pueden confirmar reservas pendientes.";
        public const string ReservationNotModifiable = "Solo se pueden modificar reservas pendientes o confirmadas.";
        public const string ReservationNotCancellable = "Solo se pueden cancelar reservas pendientes o confirmadas.";
    }
}
