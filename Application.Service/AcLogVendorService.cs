using Application.Model.Models;
using Application.Repository;

namespace Application.Service
{
    public interface IAcLogVendorService
    {
        Task AddAsync(AcLogVendor obj);

    }
    public class AcLogVendorService : IAcLogVendorService
    {
        private readonly IRepository<AcLogVendor> _repository;

        public AcLogVendorService(IRepository<AcLogVendor> repository)
        {
            _repository = repository;
        }
        public Task AddAsync(AcLogVendor obj) => _repository.AddAsync(obj);
    }
}
