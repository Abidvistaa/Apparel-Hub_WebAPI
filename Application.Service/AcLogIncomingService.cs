using Application.Model.Models;
using Application.Repository;

namespace Application.Service
{
    public interface IAcLogIncomingService
    {
        Task AddAsync(AcLogIncoming obj);
    }
    public class AcLogIncomingService : IAcLogIncomingService
    {
        private readonly IRepository<AcLogIncoming> _repository;

        public AcLogIncomingService(IRepository<AcLogIncoming> repository)
        {
            _repository = repository;
        }
        public Task AddAsync(AcLogIncoming obj) => _repository.AddAsync(obj);
    }
}
