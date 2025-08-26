using Application.Model.Models;
using Application.Repository;

namespace Application.Service
{
    public interface IIncomingProductService
    {
        Task<IEnumerable<IncomingProduct>> GetAllAsync();
        Task<IncomingProduct> GetByIdAsync(int id);
        Task AddAsync(IncomingProduct obj);
        Task UpdateAsync(IncomingProduct obj);
        Task DeleteAsync(int id);
    }
    public class IncomingProductService : IIncomingProductService
    {
        private readonly IRepository<IncomingProduct> _repository;

        public IncomingProductService(IRepository<IncomingProduct> repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<IncomingProduct>> GetAllAsync() => _repository.GetAllAsync();
        public Task<IncomingProduct> GetByIdAsync(int id) => _repository.GetByIdAsync(id);
        public Task AddAsync(IncomingProduct obj) => _repository.AddAsync(obj);
        public Task UpdateAsync(IncomingProduct obj) => _repository.UpdateAsync(obj);
        public Task DeleteAsync(int id) => _repository.DeleteAsync(id);
    }
}
