using Application.Model.Models;
using Application.Repository;

namespace Application.Service
{
    public interface IReceiverMailService
    {
        Task<IEnumerable<ReceiverMail>> GetAllAsync();
        Task<ReceiverMail> GetByIdAsync(int id);
        Task AddAsync(ReceiverMail obj);
        Task DeleteAsync(int id);
    }
    public class ReceiverMailService : IReceiverMailService
    {
        private readonly IRepository<ReceiverMail> _repository;

        public ReceiverMailService(IRepository<ReceiverMail> repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<ReceiverMail>> GetAllAsync() => _repository.GetAllAsync();
        public Task<ReceiverMail> GetByIdAsync(int id) => _repository.GetByIdAsync(id);
        public Task AddAsync(ReceiverMail obj) => _repository.AddAsync(obj);
        public Task DeleteAsync(int id) => _repository.DeleteAsync(id);
    }
}
