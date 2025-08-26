using Application.Model.Models;
using Application.Repository;

namespace Application.Service
{
    public interface IDeletedProductService
    {
        Task AddAsync(DeletedProduct obj);
    }
    public class DeletedProductService : IDeletedProductService
    {
        private readonly IRepository<DeletedProduct> _repository;

        public DeletedProductService(IRepository<DeletedProduct> repository)
        {
            _repository = repository;
        }
        public Task AddAsync(DeletedProduct obj) => _repository.AddAsync(obj);
    }
}
