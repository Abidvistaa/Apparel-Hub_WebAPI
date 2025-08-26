using Application.Model.Models;
using Application.Repository;

namespace Application.Service
{
    public interface IAcLogDropCodeService
    {
        Task AddAsync(AcLogDropCode obj);

    }
    public class AcLogDropCodeService : IAcLogDropCodeService
    {
        private readonly IRepository<AcLogDropCode> _repository;

        public AcLogDropCodeService(IRepository<AcLogDropCode> repository)
        {
            _repository = repository;
        }
        public Task AddAsync(AcLogDropCode obj) => _repository.AddAsync(obj);
    }
}
