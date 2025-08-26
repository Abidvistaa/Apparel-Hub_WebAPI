using Application.Model.Models;
using Application.Repository;

namespace Application.Service
{
    public interface IIncomingService
    {
        Task<IEnumerable<Incoming>> GetAllAsync();
        Task<Incoming> GetByIdAsync(int id);
        Task AddAsync(Incoming obj);
        Task UpdateAsync(Incoming obj);
        Task DeleteAsync(int id);
    }
    public class IncomingService : IIncomingService
    {
        private readonly IRepository<Incoming> _repository;

        public IncomingService(IRepository<Incoming> repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<Incoming>> GetAllAsync() => _repository.GetAllAsync();
        public Task<Incoming> GetByIdAsync(int id) => _repository.GetByIdAsync(id);
        public Task AddAsync(Incoming obj) => _repository.AddAsync(obj);
        public Task UpdateAsync(Incoming obj) => _repository.UpdateAsync(obj);
        public Task DeleteAsync(int id) => _repository.DeleteAsync(id);
    }
}
