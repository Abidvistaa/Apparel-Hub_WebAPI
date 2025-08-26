using Application.Model.Models;
using Application.Repository;

namespace Application.Service
{
    public interface IRoleService
    {
        Task<IEnumerable<Role>> GetAllAsync();
        Task<Role> GetByIdAsync(int id);
        Task AddAsync(Role obj);
        Task UpdateAsync(Role obj);
        Task DeleteAsync(int id);
    }
    public class RoleService : IRoleService
    {
        private readonly IRepository<Role> _repository;

        public RoleService(IRepository<Role> repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<Role>> GetAllAsync() => _repository.GetAllAsync();
        public Task<Role> GetByIdAsync(int id) => _repository.GetByIdAsync(id);
        public Task AddAsync(Role obj) => _repository.AddAsync(obj);
        public Task UpdateAsync(Role obj) => _repository.UpdateAsync(obj);
        public Task DeleteAsync(int id) => _repository.DeleteAsync(id);
    }
}
