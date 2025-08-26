using Application.Model.Models;
using Application.Repository;

namespace Application.Service
{
    public interface IProductOutService
    {
        Task<IEnumerable<ProductOut>> GetAllAsync();
        Task<ProductOut> GetByIdAsync(int id);
        Task AddAsync(ProductOut obj);
        Task DeleteAsync(int id);
    }
    public class ProductOutService : IProductOutService
    {
        private readonly IRepository<ProductOut> _repository;

        public ProductOutService(IRepository<ProductOut> repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<ProductOut>> GetAllAsync() => _repository.GetAllAsync();
        public Task<ProductOut> GetByIdAsync(int id) => _repository.GetByIdAsync(id);
        public Task AddAsync(ProductOut obj) => _repository.AddAsync(obj);
        public Task DeleteAsync(int id) => _repository.DeleteAsync(id);
    }
}
