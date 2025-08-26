using Application.Model.Models;
using Application.Repository;

namespace Application.Service
{
    public interface IProductHistoryService
    {
        Task<IEnumerable<ProductHistory>> GetAllAsync();
        Task<ProductHistory> GetByIdAsync(int id);
        Task AddAsync(ProductHistory obj);
        Task UpdateAsync(ProductHistory obj);
        Task DeleteAsync(int id);
    }
    public class ProductHistoryService : IProductHistoryService
    {
        private readonly IRepository<ProductHistory> _repository;

        public ProductHistoryService(IRepository<ProductHistory> repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<ProductHistory>> GetAllAsync() => _repository.GetAllAsync();
        public Task<ProductHistory> GetByIdAsync(int id) => _repository.GetByIdAsync(id);
        public Task AddAsync(ProductHistory obj) => _repository.AddAsync(obj);
        public Task UpdateAsync(ProductHistory obj) => _repository.UpdateAsync(obj);
        public Task DeleteAsync(int id) => _repository.DeleteAsync(id);
    }
}
