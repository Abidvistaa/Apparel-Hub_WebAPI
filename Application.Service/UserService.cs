using Application.Model.Models;
using Application.Repository;

namespace Application.Service
{
    public interface IUserService
    {
        Task<IEnumerable<User>> GetAllAsync();
        Task<User> GetByIdAsync(int id);
        Task AddAsync(User obj);
        Task UpdateAsync(User obj);
        Task DeleteAsync(int id);
    }
    public class UserService : IUserService
    {
        private readonly IRepository<User> _repository;

        public UserService(IRepository<User> repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<User>> GetAllAsync() => _repository.GetAllAsync();
        public Task<User> GetByIdAsync(int id) => _repository.GetByIdAsync(id);
        public Task AddAsync(User obj) => _repository.AddAsync(obj);
        public Task UpdateAsync(User obj) => _repository.UpdateAsync(obj);
        public Task DeleteAsync(int id) => _repository.DeleteAsync(id);
    }
}
