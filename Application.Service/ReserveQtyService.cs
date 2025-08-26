using Application.Model.Models;
using Application.Repository;

namespace Application.Service
{
    public interface IReserveQtyService
    {
        Task<IEnumerable<ReserveQty>> GetAllAsync();
        Task<ReserveQty> GetByIdAsync(int id);
        Task AddAsync(ReserveQty obj);
        Task UpdateAsync(ReserveQty obj);
        Task DeleteAsync(int id);
    }
    public class ReserveQtyService : IReserveQtyService
    {
        private readonly IRepository<ReserveQty> _repository;

        public ReserveQtyService(IRepository<ReserveQty> repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<ReserveQty>> GetAllAsync() => _repository.GetAllAsync();
        public Task<ReserveQty> GetByIdAsync(int id) => _repository.GetByIdAsync(id);
        public Task AddAsync(ReserveQty obj) => _repository.AddAsync(obj);
        public Task UpdateAsync(ReserveQty obj) => _repository.UpdateAsync(obj);
        public Task DeleteAsync(int id) => _repository.DeleteAsync(id);
    }
}
