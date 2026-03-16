using CRM.API.Data;
using CRM.API.Models;
using CRM.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CRM.API.Repositories
{
    public class CustomerRepository :ICustomerRepository
    {
        private readonly CRMDbContext context;

        public CustomerRepository(CRMDbContext context)
        {
            this.context = context;
        }
        public IQueryable<Customer> GetCustomersQuery() {

            return context.Customers.Where(c => !c.IsDeleted);

        }
        public async Task<Customer?> GetByIdAsync(int id)
        {
            return await context.Customers
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);
        }
    }
}
