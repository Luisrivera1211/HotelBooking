using HotelBooking.Application.Interfaces;
using HotelBooking.Application.Results;
using HotelBooking.Domain.Common;

namespace HotelBooking.Application.Tests.Fakes
{
    internal class InMemoryRepository<T> : IBaseRepository<T> where T : AuditEntity
    {
        protected readonly Dictionary<int, T> Store = new();
        private int _nextId = 1;

        public IReadOnlyCollection<T> All => Store.Values;

        public T? Find(int id) => Store.TryGetValue(id, out var entity) ? entity : null;

        public void Seed(T entity)
        {
            if (entity.Id == 0)
                entity.Id = _nextId++;
            else
                _nextId = Math.Max(_nextId, entity.Id + 1);

            Store[entity.Id] = entity;
        }

        public Task<OperationResult<T?>> GetEntityByIdAsync(int id) =>
            Task.FromResult(Store.TryGetValue(id, out var entity)
                ? OperationResult<T?>.Ok(entity)
                : OperationResult<T?>.NotFound(DataMessages.NotFound));

        public Task<OperationResult<List<T>>> GetAllAsync() =>
            Task.FromResult(OperationResult<List<T>>.Ok(Store.Values.ToList()));

        public Task<OperationResult<T>> SaveEntityAsync(T entity)
        {
            Seed(entity);
            return Task.FromResult(OperationResult<T>.Ok(entity, DataMessages.Saved));
        }

        public Task<OperationResult<T>> UpdateEntityAsync(T entity)
        {
            Store[entity.Id] = entity;
            return Task.FromResult(OperationResult<T>.Ok(entity, DataMessages.Updated));
        }

        public Task<OperationResult<bool>> ExistsAsync(int id) =>
            Task.FromResult(OperationResult<bool>.Ok(Store.ContainsKey(id)));
    }
}
