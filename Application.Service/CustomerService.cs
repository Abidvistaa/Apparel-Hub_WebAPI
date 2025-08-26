using Application.Model.Models;
using Application.Repository;

namespace Application.Service
{
    public interface ICustomerService
    {
        Task<IEnumerable<Customer>> GetAllAsync();
        Task<Customer> GetByIdAsync(int id);
        Task AddAsync(Customer obj);
        Task UpdateAsync(Customer obj);
        Task DeleteAsync(int id);
    }
    public class CustomerService : ICustomerService
    {
        private readonly IRepository<Customer> _repository;

        public CustomerService(IRepository<Customer> repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<Customer>> GetAllAsync() => _repository.GetAllAsync();
        public Task<Customer> GetByIdAsync(int id) => _repository.GetByIdAsync(id);
        public Task AddAsync(Customer obj) => _repository.AddAsync(obj);
        public Task UpdateAsync(Customer obj) => _repository.UpdateAsync(obj);
        public Task DeleteAsync(int id) => _repository.DeleteAsync(id);
    }
}
