using Application.Model.Models;
using Application.Repository;

namespace Application.Service
{
    public interface IAcLogProductCodeService
    {
        Task AddAsync(AcLogProductCode obj);
    }
    public class AcLogProductCodeService : IAcLogProductCodeService
    {
        private readonly IRepository<AcLogProductCode> _repository;

        public AcLogProductCodeService(IRepository<AcLogProductCode> repository)
        {
            _repository = repository;
        }
        public Task AddAsync(AcLogProductCode obj) => _repository.AddAsync(obj);
    }
}
