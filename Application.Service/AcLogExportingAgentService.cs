using Application.Model.Models;
using Application.Repository;

namespace Application.Service
{
    public interface IAcLogExportingAgentService
    {
        Task AddAsync(AcLogExportingAgent obj);
    }
    public class AcLogExportingAgentService : IAcLogExportingAgentService
    {
        private readonly IRepository<AcLogExportingAgent> _repository;

        public AcLogExportingAgentService(IRepository<AcLogExportingAgent> repository)
        {
            _repository = repository;
        }
        public Task AddAsync(AcLogExportingAgent obj) => _repository.AddAsync(obj);
    }
}
