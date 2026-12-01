using HotelBooking.Application.DTOs.Room;
using HotelBooking.Application.Interfaces;
using HotelBooking.Application.Mappers;
using HotelBooking.Application.Results;
using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Enums;
using HotelBooking.Application.Interfaces;
using HotelBooking.Application.Results;

namespace HotelBooking.Application.Services
{
    public class RoomService : IRoomService
    {
        private readonly IRoomRepository _roomRepository;
        private readonly IFloorRepository _floorRepository;
        private readonly IBlockRepository _blockRepository;
        private readonly IBaseRepository<RoomType> _roomTypeRepository;

        public RoomService(
            IRoomRepository roomRepository,
            IFloorRepository floorRepository,
            IBlockRepository blockRepository,
            IBaseRepository<RoomType> roomTypeRepository)
        {
            _roomRepository = roomRepository;
            _floorRepository = floorRepository;
            _blockRepository = blockRepository;
            _roomTypeRepository = roomTypeRepository;
        }

        public async Task<OperationResult<RoomDto>> CreateAsync(CreateRoomDto dto)
        {
            if (dto is null)
                return OperationResult<RoomDto>.Validation(DataMessages.EntityRequired);

            var number = dto.Number?.Trim() ?? string.Empty;

            var check = await ValidateAsync(dto.FloorId, dto.RoomTypeId, number, null);
            if (!check.Success)
                return OperationResult<RoomDto>.Fail(check.Message, check.ErrorType);

            var room = new Room
            {
                FloorId = dto.FloorId,
                RoomTypeId = dto.RoomTypeId,
                Number = number,
                Description = dto.Description?.Trim() ?? string.Empty,
                Features = dto.Features?.Trim() ?? string.Empty,
                Status = RoomStatus.Available
            };

            var saved = await _roomRepository.SaveEntityAsync(room);
            if (!saved.Success)
                return OperationResult<RoomDto>.Fail(saved.Message, saved.ErrorType);

            return OperationResult<RoomDto>.Ok(RoomMapper.ToDto(saved.Data!, check.Data!), saved.Message);
        }

        public async Task<OperationResult<RoomDto>> GetByIdAsync(int id)
        {
            var found = await _roomRepository.GetEntityByIdAsync(id);
            if (!found.Success)
                return OperationResult<RoomDto>.Fail(found.Message, found.ErrorType);

            return await ToDtoAsync(found.Data!, string.Empty);
        }

        public async Task<OperationResult<List<RoomDto>>> GetByFloorAsync(int floorId)
        {
            var rooms = await _roomRepository.GetByFloorAsync(floorId);
            if (!rooms.Success)
                return OperationResult<List<RoomDto>>.Fail(rooms.Message, rooms.ErrorType);

            var types = await _roomTypeRepository.GetAllAsync();
            if (!types.Success)
                return OperationResult<List<RoomDto>>.Fail(types.Message, types.ErrorType);

            var typeById = types.Data!.ToDictionary(t => t.Id);
            var list = rooms.Data!
                .Select(r => RoomMapper.ToDto(r, typeById[r.RoomTypeId]))
                .ToList();

            return OperationResult<List<RoomDto>>.Ok(list);
        }

        public async Task<OperationResult<RoomDto>> UpdateAsync(int id, CreateRoomDto dto)
        {
            if (dto is null)
                return OperationResult<RoomDto>.Validation(DataMessages.EntityRequired);

            var found = await _roomRepository.GetEntityByIdAsync(id);
            if (!found.Success)
                return OperationResult<RoomDto>.Fail(found.Message, found.ErrorType);

            var number = dto.Number?.Trim() ?? string.Empty;

            var check = await ValidateAsync(dto.FloorId, dto.RoomTypeId, number, id);
            if (!check.Success)
                return OperationResult<RoomDto>.Fail(check.Message, check.ErrorType);

            var room = found.Data!;
            room.FloorId = dto.FloorId;
            room.RoomTypeId = dto.RoomTypeId;
            room.Number = number;
            room.Description = dto.Description?.Trim() ?? string.Empty;
            room.Features = dto.Features?.Trim() ?? string.Empty;

            var updated = await _roomRepository.UpdateEntityAsync(room);
            if (!updated.Success)
                return OperationResult<RoomDto>.Fail(updated.Message, updated.ErrorType);

            return OperationResult<RoomDto>.Ok(RoomMapper.ToDto(updated.Data!, check.Data!), updated.Message);
        }
        public async Task<OperationResult<RoomDto>> ChangeStatusAsync(int id, ChangeRoomStatusDto dto)
        {
            if (dto is null)
                return OperationResult<RoomDto>.Validation(DataMessages.EntityRequired);
            if (!Enum.IsDefined(dto.Status))
                return OperationResult<RoomDto>.Validation(ErrorMessages.InvalidRoomStatus);

            var found = await _roomRepository.GetEntityByIdAsync(id);
            if (!found.Success)
                return OperationResult<RoomDto>.Fail(found.Message, found.ErrorType);

            var room = found.Data!;

            if (room.Status != dto.Status)
            {
                room.Status = dto.Status;

                var updated = await _roomRepository.UpdateEntityAsync(room);
                if (!updated.Success)
                    return OperationResult<RoomDto>.Fail(updated.Message, updated.ErrorType);

                room = updated.Data!;
            }

            return await ToDtoAsync(room, string.Empty);
        }

        private async Task<OperationResult<RoomType>> ValidateAsync(int floorId, int roomTypeId, string number, int? excludeRoomId)
        {
            var floor = await _floorRepository.GetEntityByIdAsync(floorId);
            if (!floor.Success)
                return OperationResult<RoomType>.Fail(floor.Message, floor.ErrorType);
            if (!floor.Data!.IsActive)
                return OperationResult<RoomType>.Conflict(ErrorMessages.FloorInactive);

            var type = await _roomTypeRepository.GetEntityByIdAsync(roomTypeId);
            if (!type.Success)
                return OperationResult<RoomType>.Fail(type.Message, type.ErrorType);

            var block = await _blockRepository.GetEntityByIdAsync(floor.Data.BlockId);
            if (!block.Success)
                return OperationResult<RoomType>.Fail(block.Message, block.ErrorType);

            var exists = await _roomRepository.ExistsNumberInHotelAsync(block.Data!.HotelId, number, excludeRoomId);
            if (!exists.Success)
                return OperationResult<RoomType>.Fail(exists.Message, exists.ErrorType);
            if (exists.Data)
                return OperationResult<RoomType>.Conflict(string.Format(ErrorMessages.RoomNumberExists, number));

            return OperationResult<RoomType>.Ok(type.Data);
        }

        private async Task<OperationResult<RoomDto>> ToDtoAsync(Room room, string message)
        {
            var type = await _roomTypeRepository.GetEntityByIdAsync(room.RoomTypeId);
            if (!type.Success)
                return OperationResult<RoomDto>.Fail(type.Message, type.ErrorType);

            return OperationResult<RoomDto>.Ok(RoomMapper.ToDto(room, type.Data!), message);
        }
    }
}
