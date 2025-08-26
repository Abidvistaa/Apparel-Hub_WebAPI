using Application.Model.Models;
using Application.Repository;

namespace Application.Service
{
    public interface IAcLogProcessingService
    {
        Task AddAsync(AcLogProcessing obj);
    }
    public class AcLogProcessingService : IAcLogProcessingService
    {
        private readonly IRepository<AcLogProcessing> _repository;

        public AcLogProcessingService(IRepository<AcLogProcessing> repository)
        {
            _repository = repository;
        }
        public Task AddAsync(AcLogProcessing obj) => _repository.AddAsync(obj);
    }
}
