using Application.Model.Models;
using Application.Repository;

namespace Application.Service
{
    public interface IAcLogEmployeeService
    {
        Task AddAsync(AcLogEmployee obj);

    }
    public class AcLogEmployeeService : IAcLogEmployeeService
    {
        private readonly IRepository<AcLogEmployee> _repository;

        public AcLogEmployeeService(IRepository<AcLogEmployee> repository)
        {
            _repository = repository;
        }
        public Task AddAsync(AcLogEmployee obj) => _repository.AddAsync(obj);
    }
}
