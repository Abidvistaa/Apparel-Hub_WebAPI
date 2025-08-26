using Application.Model.Models;
using Application.Repository;

namespace Application.Service
{
    public interface IAcLogForwardingAgentService
    {
        Task AddAsync(AcLogForwardingAgent obj);
    }
    public class AcLogForwardingAgentService : IAcLogForwardingAgentService
    {
        private readonly IRepository<AcLogForwardingAgent> _repository;

        public AcLogForwardingAgentService(IRepository<AcLogForwardingAgent> repository)
        {
            _repository = repository;
        }
        public Task AddAsync(AcLogForwardingAgent obj) => _repository.AddAsync(obj);
    }
}
