using CRM.API.DTOs.Contact;
using Microsoft.AspNetCore.Mvc;

namespace CRM.API.Services.Interfaces
{
    public interface IContactService
    {
        Task<ContactResponseDto?> CreateContactAsync(CreateContactDto dto, int userId, string role);
        Task<List<ContactResponseDto>> GetAllContactsAsync(int userId, string role);
        Task<ContactResponseDto?> GetContactByIdAsync(int id, int userId, string role);
        Task<ContactResponseDto?> UpdateContactAsync(int id, UpdateContactDto dto, int userId, string role);
        Task<bool> DeleteContactAsync(int id, string role);
        Task<List<ContactResponseDto>>GetContactsByCustomerIdAsync(int customerId,int userId,string role);




    }
}
