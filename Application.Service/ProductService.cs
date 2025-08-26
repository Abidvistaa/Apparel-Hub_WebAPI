using Application.Model.Models;
using Application.Repository;

namespace Application.Service
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product> GetByIdAsync(int id);
        Task AddAsync(Product obj);
        Task UpdateAsync(Product obj);
        Task DeleteAsync(int id);
    }
    public class ProductService : IProductService
    {
        private readonly IRepository<Product> _repository;

        public ProductService(IRepository<Product> repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<Product>> GetAllAsync() => _repository.GetAllAsync();
        public Task<Product> GetByIdAsync(int id) => _repository.GetByIdAsync(id);
        public Task AddAsync(Product obj) => _repository.AddAsync(obj);
        public Task UpdateAsync(Product obj) => _repository.UpdateAsync(obj);
        public Task DeleteAsync(int id) => _repository.DeleteAsync(id);
    }
}
