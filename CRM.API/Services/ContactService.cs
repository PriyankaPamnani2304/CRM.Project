using CRM.API.Constants;
using CRM.API.Data;
using CRM.API.DTOs.Contact;
using CRM.API.Exceptions;
using CRM.API.Models;
using CRM.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CRM.API.Services
{
    public class ContactService : IContactService
    {
        private readonly CRMDbContext context;

        public ContactService(CRMDbContext context)
        {
            this.context = context;
        }
        public async Task<ContactResponseDto?> CreateContactAsync(CreateContactDto dto, int userId, string role)
        {
            var customer = await context.Customers.FindAsync(dto.CustomerId);
            if (customer == null)
            {
                throw new NotFoundException("Customer not found.");
            }
            if (customer.IsDeleted)
            {
                throw new NotFoundException("Customer not found.");
            }
            if (customer.Status == "Inactive")
                throw new BadRequestException("Cannot add contact to inactive customer.");

            var existingContact = await context.Contacts
            .FirstOrDefaultAsync(c =>
            c.CustomerId == dto.CustomerId &&
            c.Email == dto.Email);

            if (existingContact != null)
            {
                throw new BadRequestException("Contact with this email already exists.");

            }
            if (role != Roles.Admin && customer.CreatedBy != userId)
            {
                throw new NotFoundException("Customer not found.");

            }
            var contact = new Contact
            {
                Name = dto.Name,
                Position = dto.Position,
                Email = dto.Email,
                CustomerId = dto.CustomerId.Value,
                Phone = dto.Phone,
                CreatedBy = userId,
                CreatedDate = DateTime.UtcNow
            };
            context.Contacts.Add(contact);
            await context.SaveChangesAsync();
            return new ContactResponseDto
            {
                Id = contact.Id,
                Name = contact.Name,
                Email = contact.Email,
                Phone = contact.Phone,
                Position = contact.Position,
                CustomerId = contact.CustomerId,
                CustomerName=customer.CompanyName,
                CreatedDate = contact.CreatedDate,
                CustomerStatus=customer.Status,

            };

        }
        public async Task<List<ContactResponseDto>> GetAllContactsAsync(int userId, string role)
        {
            IQueryable<Contact> query = context.Contacts.Where(c=>!c.Customer.IsDeleted);
            if (role == Roles.SalesRep)
            {
                query = query.Where(c => c.Customer.CreatedBy == userId);
            }
            var contacts = await query.Select(c => new ContactResponseDto
            {
                Id=c.Id,
                Name = c.Name,
                Email = c.Email,
                Position = c.Position,
                Phone = c.Phone,
                CustomerId = c.CustomerId,
                CustomerName=c.Customer.CompanyName,
                CreatedDate = c.CreatedDate,
                CustomerStatus=c.Customer.Status,

            }).ToListAsync();
            return contacts;

        }
        public async Task<ContactResponseDto?> GetContactByIdAsync(int id, int userId, string role)
        {
            IQueryable<Contact> query = context.Contacts.Where(c=>!c.Customer.IsDeleted);
            if (role == Roles.SalesRep)
            {
                query = query.Where(c => c.Customer.CreatedBy == userId);
            }
            var contacts = await query.Where(c => c.Id == id).Select(c => new ContactResponseDto
            {
                Id=c.Id,
                Name = c.Name,
                Email = c.Email,
                Position = c.Position,
                Phone = c.Phone,
                CustomerId = c.CustomerId,
                CustomerName=c.Customer.CompanyName,
                CreatedDate = c.CreatedDate,
                CustomerStatus=c.Customer.Status,
            }).FirstOrDefaultAsync();
            if (contacts == null)
                throw new NotFoundException("Contact not found.");
            return contacts;

        }
        public async Task<ContactResponseDto?> UpdateContactAsync(int id, UpdateContactDto dto, int userId, string role)
        {
           
            
            var contacts = await context.Contacts
                .Include(c => c.Customer)
                .Where(c => c.Id == id)
                .FirstOrDefaultAsync();
            if (contacts == null)
            {
                throw new NotFoundException("Contact not found.");
            }
            if (contacts.Customer.IsDeleted)
            {
                throw new NotFoundException("Contact not found ");
            }
            if (contacts.Customer.Status == "Inactive")
                throw new BadRequestException("Cannot update contact to inactive customer.");

            var existingContact = await context.Contacts
             .FirstOrDefaultAsync(c =>
             c.CustomerId == contacts.Customer.Id &&
             c.Email == dto.Email &&
             c.Id != id );

            if (existingContact != null)
            {
                throw new BadRequestException("Contact already exists.");
            }
        
            if (role==Roles.SalesRep && contacts.Customer.CreatedBy != userId)
            {
                throw new NotFoundException("Contact not found.");
            }
            contacts.Name = dto.Name;
            contacts.Email = dto.Email;
            contacts.Phone = dto.Phone;
            contacts.Position = dto.Position;
            await context.SaveChangesAsync();

            return new ContactResponseDto
            {
                Position = contacts.Position,
                Id = contacts.Id,
                Name = contacts.Name,
                Email = contacts.Email,
                Phone=contacts.Phone,
                CreatedDate=contacts.CreatedDate,
                CustomerId=contacts.CustomerId,
                CustomerName=contacts.Customer.CompanyName,
                CustomerStatus=contacts.Customer.Status,
            };

        }
        public async Task<bool> DeleteContactAsync(int id, string role)
        {

            var contacts = await context.Contacts
                .Include(c=>c.Customer)
                .Where(c => c.Id == id)
                .FirstOrDefaultAsync();
            if(contacts== null || contacts.Customer.IsDeleted)
            {
                throw new NotFoundException("Contact not found.");
            }
            context.Contacts.Remove(contacts);
            await context.SaveChangesAsync();
            return true;

        }
        public async Task<List<ContactResponseDto>> GetContactsByCustomerIdAsync(int customerId, int userId, string role)
        {

            var customer = await context.Customers.FindAsync(customerId);
            if (customer == null)
                throw new NotFoundException("Customer not found.");
            if (customer.IsDeleted)
                throw new NotFoundException("Customer not found.");

            if (role == Roles.SalesRep && customer.CreatedBy != userId)
                throw new NotFoundException("Customer not found.");




            var contacts = await context.Contacts
                .Where(c => c.CustomerId == customerId)
                .Select(c => new ContactResponseDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Email = c.Email,
                    Phone = c.Phone,
                    Position = c.Position,
                    CustomerId = c.CustomerId,
                    CustomerName = customer.CompanyName,
                    CreatedDate = c.CreatedDate,
                    CustomerStatus=c.Customer.Status,
                })
                .ToListAsync();

            return contacts;
        }




    }
}

