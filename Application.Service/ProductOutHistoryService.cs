using Application.Model.Models;
using Application.Repository;

namespace Application.Service
{
    public interface IProductOutHistoryService
    {
        Task<IEnumerable<ProductOutHistory>> GetAllAsync();
        Task<ProductOutHistory> GetByIdAsync(int id);
        Task AddAsync(ProductOutHistory obj);
        Task DeleteAsync(int id);
    }
    public class ProductOutHistoryService : IProductOutHistoryService
    {
        private readonly IRepository<ProductOutHistory> _repository;

        public ProductOutHistoryService(IRepository<ProductOutHistory> repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<ProductOutHistory>> GetAllAsync() => _repository.GetAllAsync();
        public Task<ProductOutHistory> GetByIdAsync(int id) => _repository.GetByIdAsync(id);
        public Task AddAsync(ProductOutHistory obj) => _repository.AddAsync(obj);
        public Task DeleteAsync(int id) => _repository.DeleteAsync(id);
    }
}
