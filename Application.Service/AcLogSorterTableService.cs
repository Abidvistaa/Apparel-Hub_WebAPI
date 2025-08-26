using Application.Model.Models;
using Application.Repository;

namespace Application.Service
{
    public interface IAcLogSorterTableService
    {
        Task AddAsync(AcLogSorterTable obj);
    }
    public class AcLogSorterTableService : IAcLogSorterTableService
    {
        private readonly IRepository<AcLogSorterTable> _repository;

        public AcLogSorterTableService(IRepository<AcLogSorterTable> repository)
        {
            _repository = repository;
        }
        public Task AddAsync(AcLogSorterTable obj) => _repository.AddAsync(obj);
    }
}
