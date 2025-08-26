using Application.Model.Models;
using Application.Repository;

namespace Application.Service
{
    public interface IUserRoleService
    {
        Task<IEnumerable<UserRole>> GetAllAsync();
        Task<UserRole> GetByIdAsync(int id);
        Task AddAsync(UserRole obj);
        Task UpdateAsync(UserRole obj);
        Task DeleteAsync(int id);
    }
    public class UserRoleService : IUserRoleService
    {
        private readonly IRepository<UserRole> _repository;

        public UserRoleService(IRepository<UserRole> repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<UserRole>> GetAllAsync() => _repository.GetAllAsync();
        public Task<UserRole> GetByIdAsync(int id) => _repository.GetByIdAsync(id);
        public Task AddAsync(UserRole obj) => _repository.AddAsync(obj);
        public Task UpdateAsync(UserRole obj) => _repository.UpdateAsync(obj);
        public Task DeleteAsync(int id) => _repository.DeleteAsync(id);
    }
}
