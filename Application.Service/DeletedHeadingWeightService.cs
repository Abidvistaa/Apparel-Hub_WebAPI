using Application.Model.Models;
using Application.Repository;

namespace Application.Service
{
    public interface IDeletedHeadingWeightService
    {
        Task AddAsync(DeletedHeadingWeight obj);
    }
    public class DeletedHeadingWeightService : IDeletedHeadingWeightService
    {
        private readonly IRepository<DeletedHeadingWeight> _repository;

        public DeletedHeadingWeightService(IRepository<DeletedHeadingWeight> repository)
        {
            _repository = repository;
        }
        public Task AddAsync(DeletedHeadingWeight obj) => _repository.AddAsync(obj);
    }
}
