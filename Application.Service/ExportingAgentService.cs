using Application.Model.Models;
using Application.Repository;

namespace Application.Service
{
    public interface IExportingAgentService
    {
        Task<IEnumerable<ExportingAgent>> GetAllAsync();
        Task<ExportingAgent> GetByIdAsync(int id);
        Task AddAsync(ExportingAgent obj);
        Task UpdateAsync(ExportingAgent obj);
        Task DeleteAsync(int id);
    }
    public class ExportingAgentService : IExportingAgentService
    {
        private readonly IRepository<ExportingAgent> _repository;

        public ExportingAgentService(IRepository<ExportingAgent> repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<ExportingAgent>> GetAllAsync() => _repository.GetAllAsync();
        public Task<ExportingAgent> GetByIdAsync(int id) => _repository.GetByIdAsync(id);
        public Task AddAsync(ExportingAgent obj) => _repository.AddAsync(obj);
        public Task UpdateAsync(ExportingAgent obj) => _repository.UpdateAsync(obj);
        public Task DeleteAsync(int id) => _repository.DeleteAsync(id);
    }
}
