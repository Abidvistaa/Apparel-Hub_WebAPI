using Application.Model.Models;
using Application.Repository;

namespace Application.Service
{
    public interface ISorterTableService
    {
        Task<IEnumerable<SorterTable>> GetAllAsync();
        Task<SorterTable> GetByIdAsync(int id);
        Task AddAsync(SorterTable obj);
        Task UpdateAsync(SorterTable obj);
        Task DeleteAsync(int id);
    }
    public class SorterTableService : ISorterTableService
    {
        private readonly IRepository<SorterTable> _repository;

        public SorterTableService(IRepository<SorterTable> repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<SorterTable>> GetAllAsync() => _repository.GetAllAsync();
        public Task<SorterTable> GetByIdAsync(int id) => _repository.GetByIdAsync(id);
        public Task AddAsync(SorterTable obj) => _repository.AddAsync(obj);
        public Task UpdateAsync(SorterTable obj) => _repository.UpdateAsync(obj);
        public Task DeleteAsync(int id) => _repository.DeleteAsync(id);
    }
}
