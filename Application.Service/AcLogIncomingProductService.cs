using Application.Model.Models;
using Application.Repository;

namespace Application.Service
{
    public interface IAcLogIncomingProductService
    {
        Task AddAsync(AcLogIncomingProduct obj);
    }
    public class AcLogIncomingProductService : IAcLogIncomingProductService
    {
        private readonly IRepository<AcLogIncomingProduct> _repository;

        public AcLogIncomingProductService(IRepository<AcLogIncomingProduct> repository)
        {
            _repository = repository;
        }
        public Task AddAsync(AcLogIncomingProduct obj) => _repository.AddAsync(obj);
    }
}
