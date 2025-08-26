using Application.Model.Models;
using Application.Repository;

namespace Application.Service
{
    public interface IAcLogContainerService
    {
        Task AddAsync(AcLogContainer obj);
    }
    public class AcLogContainerService : IAcLogContainerService
    {
        private readonly IRepository<AcLogContainer> _repository;

        public AcLogContainerService(IRepository<AcLogContainer> repository)
        {
            _repository = repository;
        }
        public Task AddAsync(AcLogContainer obj) => _repository.AddAsync(obj);
    }
}
