using Application.Model.Models;
using Application.Repository;

namespace Application.Service
{
    public interface ITabUserService
    {
        Task<IEnumerable<TabUser>> GetAllAsync();
        Task<TabUser> GetByIdAsync(int id);
        Task AddAsync(TabUser obj);
        Task UpdateAsync(TabUser obj);
        Task DeleteAsync(int id);
    }
    public class TabUserService : ITabUserService
    {
        private readonly IRepository<TabUser> _repository;

        public TabUserService(IRepository<TabUser> repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<TabUser>> GetAllAsync() => _repository.GetAllAsync();
        public Task<TabUser> GetByIdAsync(int id) => _repository.GetByIdAsync(id);
        public Task AddAsync(TabUser obj) => _repository.AddAsync(obj);
        public Task UpdateAsync(TabUser obj) => _repository.UpdateAsync(obj);
        public Task DeleteAsync(int id) => _repository.DeleteAsync(id);
    }
}
