using Application.Model.Models;
using Application.Repository;

namespace Application.Service
{
    public interface IDeletedWoodenBoxHeadingWeightService
    {
        Task AddAsync(DeletedWoodenBoxHeadingWeight obj);
    }
    public class DeletedWoodenBoxHeadingWeightService : IDeletedWoodenBoxHeadingWeightService
    {
        private readonly IRepository<DeletedWoodenBoxHeadingWeight> _repository;

        public DeletedWoodenBoxHeadingWeightService(IRepository<DeletedWoodenBoxHeadingWeight> repository)
        {
            _repository = repository;
        }
        public Task AddAsync(DeletedWoodenBoxHeadingWeight obj) => _repository.AddAsync(obj);
    }
}
