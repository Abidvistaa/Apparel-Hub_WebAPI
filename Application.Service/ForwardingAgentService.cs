using Application.Model.Models;
using Application.Repository;

namespace Application.Service
{
    public interface IForwardingAgentService
    {
        Task<IEnumerable<ForwardingAgent>> GetAllAsync();
        Task<ForwardingAgent> GetByIdAsync(int id);
        Task AddAsync(ForwardingAgent obj);
        Task UpdateAsync(ForwardingAgent obj);
        Task DeleteAsync(int id);
    }
    public class ForwardingAgentService : IForwardingAgentService
    {
        private readonly IRepository<ForwardingAgent> _repository;

        public ForwardingAgentService(IRepository<ForwardingAgent> repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<ForwardingAgent>> GetAllAsync() => _repository.GetAllAsync();
        public Task<ForwardingAgent> GetByIdAsync(int id) => _repository.GetByIdAsync(id);
        public Task AddAsync(ForwardingAgent obj) => _repository.AddAsync(obj);
        public Task UpdateAsync(ForwardingAgent obj) => _repository.UpdateAsync(obj);
        public Task DeleteAsync(int id) => _repository.DeleteAsync(id);
    }
}
