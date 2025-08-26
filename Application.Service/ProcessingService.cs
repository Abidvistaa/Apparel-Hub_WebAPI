using Application.Model.Models;
using Application.Repository;

namespace Application.Service
{
    public interface IProcessingService
    {
        Task<IEnumerable<Processing>> GetAllAsync();
        Task<Processing> GetByIdAsync(int id);
        Task AddAsync(Processing obj);
        Task UpdateAsync(Processing obj);
        Task DeleteAsync(int id);
    }
    public class ProcessingService : IProcessingService
    {
        private readonly IRepository<Processing> _repository;

        public ProcessingService(IRepository<Processing> repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<Processing>> GetAllAsync() => _repository.GetAllAsync();
        public Task<Processing> GetByIdAsync(int id) => _repository.GetByIdAsync(id);
        public Task AddAsync(Processing obj) => _repository.AddAsync(obj);
        public Task UpdateAsync(Processing obj) => _repository.UpdateAsync(obj);
        public Task DeleteAsync(int id) => _repository.DeleteAsync(id);
    }
}
