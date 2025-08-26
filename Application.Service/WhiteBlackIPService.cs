using Application.Model.Models;
using Application.Repository;

namespace Application.Service
{
    public interface IWhiteBlackIPService
    {
        Task<IEnumerable<WhiteBlackIP>> GetAllAsync();
        Task<WhiteBlackIP> GetByIdAsync(int id);
        Task AddAsync(WhiteBlackIP obj);
        Task UpdateAsync(WhiteBlackIP obj);
        Task DeleteAsync(int id);
    }
    public class WhiteBlackIPService : IWhiteBlackIPService
    {
        private readonly IRepository<WhiteBlackIP> _repository;

        public WhiteBlackIPService(IRepository<WhiteBlackIP> repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<WhiteBlackIP>> GetAllAsync() => _repository.GetAllAsync();
        public Task<WhiteBlackIP> GetByIdAsync(int id) => _repository.GetByIdAsync(id);
        public Task AddAsync(WhiteBlackIP obj) => _repository.AddAsync(obj);
        public Task UpdateAsync(WhiteBlackIP obj) => _repository.UpdateAsync(obj);
        public Task DeleteAsync(int id) => _repository.DeleteAsync(id);
    }
}
