
using  Domain.Models;
public interface ICustomerService
{
    Task AddCustomerAsync(Customer customer);
    Task<List<Customer>> GetCustomersAsync();
    Task<Customer> GetCustomerByIdAsync(int id);
    Task DeleteCustomerAsync(int id);
}
