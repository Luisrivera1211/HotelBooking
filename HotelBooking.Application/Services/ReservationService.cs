using HotelBooking.Application.DTOs.Reservation;
using HotelBooking.Application.Interfaces;
using HotelBooking.Application.Results;
using HotelBooking.Domain.Common;
using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Enums;
using HotelBooking.Domain.Services;
using HotelBooking.Domain.ValueObjects;

namespace HotelBooking.Application.Services
{
    // Caso de uso: orquesta repositorios y delega las reglas en el dominio (Reservation, StayPeriod, BookingPolicy).
    public class ReservationService : IReservationService
    {
        private readonly IReservationRepository _reservationRepository;
        private readonly IRoomRepository _roomRepository;
        private readonly IFloorRepository _floorRepository;
        private readonly IGuestRepository _guestRepository;
        private readonly IBaseRepository<RoomType> _roomTypeRepository;
        private readonly INotificationService _notificationService;
        private readonly IClock _clock;

        public ReservationService(
            IReservationRepository reservationRepository,
            IRoomRepository roomRepository,
            IFloorRepository floorRepository,
            IGuestRepository guestRepository,
            IBaseRepository<RoomType> roomTypeRepository,
            INotificationService notificationService,
            IClock clock)
        {
            _reservationRepository = reservationRepository;
            _roomRepository = roomRepository;
            _floorRepository = floorRepository;
            _guestRepository = guestRepository;
            _roomTypeRepository = roomTypeRepository;
            _notificationService = notificationService;
            _clock = clock;
        }

        private sealed record Stay(Room Room, StayPeriod Period, decimal Total);

        public async Task<OperationResult<ReservationDto>> CreateAsync(CreateReservationDto dto)
        {
            if (dto is null)
                return OperationResult<ReservationDto>.Validation(DataMessages.EntityRequired);

            var stay = await EvaluateStayAsync(dto.RoomId, dto.CheckIn, dto.CheckOut, dto.GuestCount, null);
            if (!stay.Success)
                return OperationResult<ReservationDto>.Fail(stay.Message, stay.ErrorType);

            var guest = await _guestRepository.GetEntityByIdAsync(dto.GuestId);
            if (!guest.Success)
                return OperationResult<ReservationDto>.Fail(guest.Message, guest.ErrorType);

            var s = stay.Data!;
            var reservation = Reservation.Create(dto.RoomId, dto.GuestId, s.Period, dto.GuestCount, s.Total);

            var saved = await _reservationRepository.SaveEntityAsync(reservation);
            if (!saved.Success)
                return OperationResult<ReservationDto>.Fail(saved.Message, saved.ErrorType);

            return OperationResult<ReservationDto>.Ok(
                ToDto(saved.Data!, s.Room.Number, guest.Data!.FullName), saved.Message);
        }

        public async Task<OperationResult<ReservationDto>> GetByIdAsync(int id)
        {
            return await LoadDtoAsync(id, string.Empty);
        }

        public async Task<OperationResult<List<ReservationDto>>> GetByGuestAsync(int guestId)
        {
            var guest = await _guestRepository.GetEntityByIdAsync(guestId);
            if (!guest.Success)
                return OperationResult<List<ReservationDto>>.Fail(guest.Message, guest.ErrorType);

            var reservations = await _reservationRepository.GetByGuestAsync(guestId);
            if (!reservations.Success)
                return OperationResult<List<ReservationDto>>.Fail(reservations.Message, reservations.ErrorType);

            var rooms = await _roomRepository.GetAllAsync();
            if (!rooms.Success)
                return OperationResult<List<ReservationDto>>.Fail(rooms.Message, rooms.ErrorType);

            var numberById = rooms.Data!.ToDictionary(r => r.Id, r => r.Number);

            var list = reservations.Data!
                .OrderByDescending(r => r.CheckIn)
                .Select(r => ToDto(r, numberById.GetValueOrDefault(r.RoomId, string.Empty), guest.Data!.FullName))
                .ToList();

            return OperationResult<List<ReservationDto>>.Ok(list);
        }

        public async Task<OperationResult<ReservationDto>> ModifyAsync(int id, ModifyReservationDto dto)
        {
            if (dto is null)
                return OperationResult<ReservationDto>.Validation(DataMessages.EntityRequired);

            var found = await _reservationRepository.GetEntityByIdAsync(id);
            if (!found.Success)
                return OperationResult<ReservationDto>.Fail(found.Message, found.ErrorType);

            var reservation = found.Data!;

            var modifiable = reservation.EnsureModifiable();
            if (!modifiable.Success)
                return Fail<ReservationDto>(modifiable.Error!);

            var stay = await EvaluateStayAsync(dto.RoomId, dto.CheckIn, dto.CheckOut, dto.GuestCount, id);
            if (!stay.Success)
                return OperationResult<ReservationDto>.Fail(stay.Message, stay.ErrorType);

            var s = stay.Data!;
            var change = reservation.Reschedule(dto.RoomId, s.Period, dto.GuestCount, s.Total);
            if (!change.Success)
                return Fail<ReservationDto>(change.Error!);

            var updated = await _reservationRepository.UpdateEntityAsync(reservation);
            if (!updated.Success)
                return OperationResult<ReservationDto>.Fail(updated.Message, updated.ErrorType);

            var warning = change.Value ? await NotifyAsync(id, NotificationType.Modification) : string.Empty;

            return await LoadDtoAsync(id, "Reserva modificada correctamente." + warning);
        }

        public async Task<OperationResult<ReservationDto>> ConfirmAsync(int id)
        {
            var found = await _reservationRepository.GetEntityByIdAsync(id);
            if (!found.Success)
                return OperationResult<ReservationDto>.Fail(found.Message, found.ErrorType);

            var reservation = found.Data!;

            var confirmed = reservation.Confirm();
            if (!confirmed.Success)
                return Fail<ReservationDto>(confirmed.Error!);

            var updated = await _reservationRepository.UpdateEntityAsync(reservation);
            if (!updated.Success)
                return OperationResult<ReservationDto>.Fail(updated.Message, updated.ErrorType);

            var warning = await NotifyAsync(id, NotificationType.Confirmation);

            return await LoadDtoAsync(id, "Reserva confirmada correctamente." + warning);
        }

        public async Task<OperationResult<ReservationDto>> CancelAsync(int id)
        {
            var found = await _reservationRepository.GetEntityByIdAsync(id);
            if (!found.Success)
                return OperationResult<ReservationDto>.Fail(found.Message, found.ErrorType);

            var reservation = found.Data!;

            var cancelled = reservation.Cancel();
            if (!cancelled.Success)
                return Fail<ReservationDto>(cancelled.Error!);

            var updated = await _reservationRepository.UpdateEntityAsync(reservation);
            if (!updated.Success)
                return OperationResult<ReservationDto>.Fail(updated.Message, updated.ErrorType);

            var warning = await NotifyAsync(id, NotificationType.Cancellation);

            return await LoadDtoAsync(id, "Reserva cancelada correctamente." + warning);
        }

        // Carga lo necesario (puertos) y deja que el dominio decida.
        private async Task<OperationResult<Stay>> EvaluateStayAsync(
            int roomId, DateTime checkInRaw, DateTime checkOutRaw, int guestCount, int? excludeReservationId)
        {
            var period = StayPeriod.Create(checkInRaw, checkOutRaw, _clock.Today);
            if (!period.Success)
                return Fail<Stay>(period.Error!);

            var guests = BookingPolicy.ValidateGuestCount(guestCount);
            if (!guests.Success)
                return Fail<Stay>(guests.Error!);

            var room = await _roomRepository.GetEntityByIdAsync(roomId);
            if (!room.Success)
                return OperationResult<Stay>.Fail(room.Message, room.ErrorType);

            var floor = await _floorRepository.GetEntityByIdAsync(room.Data!.FloorId);
            if (!floor.Success)
                return OperationResult<Stay>.Fail(floor.Message, floor.ErrorType);

            var type = await _roomTypeRepository.GetEntityByIdAsync(room.Data.RoomTypeId);
            if (!type.Success)
                return OperationResult<Stay>.Fail(type.Message, type.ErrorType);

            var overlapping = await _reservationRepository.GetOverlappingAsync(
                roomId, period.Value.CheckIn, period.Value.CheckOut, excludeReservationId);
            if (!overlapping.Success)
                return OperationResult<Stay>.Fail(overlapping.Message, overlapping.ErrorType);

            var quote = BookingPolicy.Evaluate(
                room.Data, floor.Data!, type.Data!, period.Value, guestCount, overlapping.Data!, excludeReservationId);
            if (!quote.Success)
                return Fail<Stay>(quote.Error!);

            return OperationResult<Stay>.Ok(new Stay(room.Data, period.Value, quote.Value));
        }

        private static OperationResult<T> Fail<T>(DomainError error) =>
            OperationResult<T>.Fail(error.Message, error.Type);

        private async Task<string> NotifyAsync(int reservationId, NotificationType type)
        {
            var result = await _notificationService.NotifyAsync(reservationId, type);
            var delivered = result.Success && (result.Data!.Count == 0 || result.Data.Any(n => n.Status == NotificationStatus.Sent));
            return delivered ? string.Empty : " " + ErrorMessages.NotificationNotSent;
        }

        private async Task<OperationResult<ReservationDto>> LoadDtoAsync(int id, string message)
        {
            var found = await _reservationRepository.GetWithDetailsAsync(id);
            if (!found.Success)
                return OperationResult<ReservationDto>.Fail(found.Message, found.ErrorType);

            var r = found.Data!;
            return OperationResult<ReservationDto>.Ok(ToDto(r, r.Room.Number, r.Guest.FullName), message);
        }

        private static ReservationDto ToDto(Reservation r, string roomNumber, string guestName) => new()
        {
            Id = r.Id,
            RoomId = r.RoomId,
            RoomNumber = roomNumber,
            GuestId = r.GuestId,
            GuestName = guestName,
            CheckIn = r.CheckIn,
            CheckOut = r.CheckOut,
            GuestCount = r.GuestCount,
            Total = r.Total,
            Status = r.Status,
            CreatedAt = r.CreatedAt,
            CreatedBy = r.CreatedBy,
            UpdatedAt = r.UpdatedAt,
            UpdatedBy = r.UpdatedBy
        };
    }
}
