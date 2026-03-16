using CRM.API.Models;

namespace CRM.API.Repositories.Interfaces
{
    public interface ICustomerRepository
    {
        IQueryable<Customer> GetCustomersQuery();
        
    }
}
