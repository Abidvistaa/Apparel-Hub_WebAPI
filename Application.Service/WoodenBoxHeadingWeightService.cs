using Application.Model.Models;
using Application.Repository;

namespace Application.Service
{
    public interface IWoodenBoxHeadingWeightService
    {
        Task<IEnumerable<WoodenBoxHeadingWeight>> GetAllAsync();
        Task<WoodenBoxHeadingWeight> GetByIdAsync(int id);
        Task AddAsync(WoodenBoxHeadingWeight obj);
        Task UpdateAsync(WoodenBoxHeadingWeight obj);
        Task DeleteAsync(int id);
    }
    public class WoodenBoxHeadingWeightService : IWoodenBoxHeadingWeightService
    {
        private readonly IRepository<WoodenBoxHeadingWeight> _repository;

        public WoodenBoxHeadingWeightService(IRepository<WoodenBoxHeadingWeight> repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<WoodenBoxHeadingWeight>> GetAllAsync() => _repository.GetAllAsync();
        public Task<WoodenBoxHeadingWeight> GetByIdAsync(int id) => _repository.GetByIdAsync(id);
        public Task AddAsync(WoodenBoxHeadingWeight obj) => _repository.AddAsync(obj);
        public Task UpdateAsync(WoodenBoxHeadingWeight obj) => _repository.UpdateAsync(obj);
        public Task DeleteAsync(int id) => _repository.DeleteAsync(id);
    }
}
