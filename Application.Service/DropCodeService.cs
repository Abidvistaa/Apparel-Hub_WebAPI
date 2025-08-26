using Application.Model.Models;
using Application.Repository;

namespace Application.Service
{
    public interface IDropCodeService
    {
        Task<IEnumerable<DropCode>> GetAllAsync();
        Task<DropCode> GetByIdAsync(int id);
        Task AddAsync(DropCode obj);
        Task UpdateAsync(DropCode obj);
        Task DeleteAsync(int id);
    }
    public class DropCodeService : IDropCodeService
    {
        private readonly IRepository<DropCode> _repository;

        public DropCodeService(IRepository<DropCode> repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<DropCode>> GetAllAsync() => _repository.GetAllAsync();
        public Task<DropCode> GetByIdAsync(int id) => _repository.GetByIdAsync(id);
        public Task AddAsync(DropCode obj) => _repository.AddAsync(obj);
        public Task UpdateAsync(DropCode obj) => _repository.UpdateAsync(obj);
        public Task DeleteAsync(int id) => _repository.DeleteAsync(id);
    }
}
