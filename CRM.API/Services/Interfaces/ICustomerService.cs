using CRM.API.DTOs;
using CRM.API.DTOs.Customer;

namespace CRM.API.Services.Interfaces
{
    public interface ICustomerService
    {
        Task<PagedResult<CustomerResponseDto>> GetCustomersAsync(CustomerFilterDto dto,int userId, string role);
        Task<CustomerResponseDto?> GetCustomerByIdAsync(int id, int userId, string role);
        Task<CustomerResponseDto> CreateCustomerAsync(CreateCustomerDto dto, int userId);
        Task<CustomerResponseDto?> UpdateCustomerAsync(int id, UpdateCustomerDto dto, int userId, string role);
        Task<bool> DeleteCustomerAsync(int id, int userId, string role);
    }
}
