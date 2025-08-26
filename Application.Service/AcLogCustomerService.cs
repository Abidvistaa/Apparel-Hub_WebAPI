using Application.Model.Models;
using Application.Repository;

namespace Application.Service
{
    public interface IAcLogCustomerService
    {
        Task AddAsync(AcLogCustomer obj);
    }
    public class AcLogCustomerService : IAcLogCustomerService
    {
        private readonly IRepository<AcLogCustomer> _repository;

        public AcLogCustomerService(IRepository<AcLogCustomer> repository)
        {
            _repository = repository;
        }
        public Task AddAsync(AcLogCustomer obj) => _repository.AddAsync(obj);
    }
}
