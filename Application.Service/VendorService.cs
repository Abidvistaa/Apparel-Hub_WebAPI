using Application.Model.Models;
using Application.Repository;

namespace Application.Service
{
    public interface IVendorService
    {
        Task<IEnumerable<Vendor>> GetAllAsync();
        Task<Vendor> GetByIdAsync(int id);
        Task AddAsync(Vendor obj);
        Task UpdateAsync(Vendor obj);
        Task DeleteAsync(int id);
    }
    public class VendorService : IVendorService
    {
        private readonly IRepository<Vendor> _repository;

        public VendorService(IRepository<Vendor> repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<Vendor>> GetAllAsync() => _repository.GetAllAsync();
        public Task<Vendor> GetByIdAsync(int id) => _repository.GetByIdAsync(id);
        public Task AddAsync(Vendor obj) => _repository.AddAsync(obj);
        public Task UpdateAsync(Vendor obj) => _repository.UpdateAsync(obj);
        public Task DeleteAsync(int id) => _repository.DeleteAsync(id);
    }
}
