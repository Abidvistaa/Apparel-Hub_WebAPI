using Application.Model.Models;
using Application.Repository;

namespace Application.Service
{
    public interface IHeadingWeightService
    {
        Task<IEnumerable<HeadingWeight>> GetAllAsync();
        Task<HeadingWeight> GetByIdAsync(int id);
        Task AddAsync(HeadingWeight obj);
        Task UpdateAsync(HeadingWeight obj);
        Task DeleteAsync(int id);
    }
    public class HeadingWeightService : IHeadingWeightService
    {
        private readonly IRepository<HeadingWeight> _repository;

        public HeadingWeightService(IRepository<HeadingWeight> repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<HeadingWeight>> GetAllAsync() => _repository.GetAllAsync();
        public Task<HeadingWeight> GetByIdAsync(int id) => _repository.GetByIdAsync(id);
        public Task AddAsync(HeadingWeight obj) => _repository.AddAsync(obj);
        public Task UpdateAsync(HeadingWeight obj) => _repository.UpdateAsync(obj);
        public Task DeleteAsync(int id) => _repository.DeleteAsync(id);
    }
}
