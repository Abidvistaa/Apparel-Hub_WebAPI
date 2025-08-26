using Application.Model.Models;
using Application.Repository;

namespace Application.Service
{
    public interface IProductCodeService
    {
        Task<IEnumerable<ProductCode>> GetAllAsync();
        Task<ProductCode> GetByIdAsync(int id);
        Task AddAsync(ProductCode obj);
        Task UpdateAsync(ProductCode obj);
        Task DeleteAsync(int id);
    }
    public class ProductCodeService : IProductCodeService
    {
        private readonly IRepository<ProductCode> _repository;

        public ProductCodeService(IRepository<ProductCode> repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<ProductCode>> GetAllAsync() => _repository.GetAllAsync();
        public Task<ProductCode> GetByIdAsync(int id) => _repository.GetByIdAsync(id);
        public Task AddAsync(ProductCode obj) => _repository.AddAsync(obj);
        public Task UpdateAsync(ProductCode obj) => _repository.UpdateAsync(obj);
        public Task DeleteAsync(int id) => _repository.DeleteAsync(id);
    }
}
