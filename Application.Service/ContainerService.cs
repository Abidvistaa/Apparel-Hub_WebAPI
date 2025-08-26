using Application.Model.Models;
using Application.Repository;

namespace Application.Service
{
    public interface IContainerService
    {
        Task<IEnumerable<Container>> GetAllAsync();
        Task<Container> GetByIdAsync(int id);
        Task AddAsync(Container obj);
        Task UpdateAsync(Container obj);
        Task DeleteAsync(int id);
    }
    public class ContainerService : IContainerService
    {
        private readonly IRepository<Container> _repository;

        public ContainerService(IRepository<Container> repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<Container>> GetAllAsync() => _repository.GetAllAsync();
        public Task<Container> GetByIdAsync(int id) => _repository.GetByIdAsync(id);
        public Task AddAsync(Container obj) => _repository.AddAsync(obj);
        public Task UpdateAsync(Container obj) => _repository.UpdateAsync(obj);
        public Task DeleteAsync(int id) => _repository.DeleteAsync(id);
    }
}
