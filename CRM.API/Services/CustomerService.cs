using CRM.API.Constants;
using CRM.API.Data;
using CRM.API.DTOs;
using CRM.API.DTOs.Customer;
using CRM.API.Exceptions;
using CRM.API.Models;
using CRM.API.Repositories.Interfaces;
using CRM.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRM.API.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly CRMDbContext context;
        private readonly ICustomerRepository repository;

        public CustomerService(CRMDbContext context,ICustomerRepository repository)
        {
            this.context = context;
            this.repository = repository;
        }
        public async Task<PagedResult<CustomerResponseDto>> GetCustomersAsync(CustomerFilterDto dto,int userId, string role)
        {
            IQueryable<Customer> query = repository.GetCustomersQuery();

            if (!string.IsNullOrWhiteSpace(dto.search))
            {
                query = query.Where(c => c.Email.ToLower().Contains(dto.search.ToLower()) || c.CompanyName.ToLower().Contains(dto.search.ToLower()) || c.Phone.ToLower().Contains(dto.search.ToLower()));
            }
            if (!string.IsNullOrWhiteSpace(dto.status))
            {
                query = query.Where(c => c.Status == dto.status);
            }
            if (role == Roles.SalesRep)
            {
                query = query.Where(c => c.CreatedBy == userId);
            }
            var totalCount = await query.CountAsync();

            var customers = await query
                 .Skip((dto.page - 1) * dto.pageSize)
                 .Take(dto.pageSize)
                .Select(c => new CustomerResponseDto
                {
                    Id = c.Id,
                    CompanyName = c.CompanyName,
                    Email = c.Email,
                    Phone = c.Phone,
                    Address = c.Address,
                    Status=c.Status,
                    CreatedDate=c.CreatedDate,
                     CreatedBy = context.Users.Where(u => u.Id == c.CreatedBy).Select(u => u.Name).FirstOrDefault()
                })
                .ToListAsync();

            return new PagedResult<CustomerResponseDto>
            {
                TotalCount = totalCount,
                Items = customers
            }; ;
        }
        public async Task<CustomerResponseDto?> GetCustomerByIdAsync(int id, int userId, string role)
        {
            var query = context.Customers
                .Where(c => c.Id == id && !c.IsDeleted);

            if (role == Roles.SalesRep)
            {
                query = query.Where(c => c.CreatedBy == userId);
            }

            var customer = await query
                .Select(c => new CustomerResponseDto
                {
                    Id = c.Id,
                    CompanyName = c.CompanyName,
                    Email = c.Email,
                    Phone = c.Phone,
                    Address = c.Address,
                    CreatedDate=c.CreatedDate,
                    Status=c.Status,
                    CreatedBy=context.Users.Where(u=>u.Id==c.CreatedBy).Select(u=>u.Name).FirstOrDefault()
                })
                .FirstOrDefaultAsync();
            if (customer == null)
                throw new NotFoundException("Customer not found.");
            return customer;
        }
        public async Task<CustomerResponseDto> CreateCustomerAsync(CreateCustomerDto dto, int userId)
        {
            var exists = await context.Customers
         .AnyAsync(c => c.CompanyName.ToLower().Trim() == dto.CompanyName.ToLower().Trim()
                && c.CreatedBy == userId && !c.IsDeleted);
            if (exists)
            {
                throw new BadRequestException("Customer already exists.");
            }

            var customer = new Customer
            {
                CompanyName = dto.CompanyName,
                Email = dto.Email,
                Phone = dto.Phone,
                Address = dto.Address,
                CreatedBy = userId,
                CreatedDate = DateTime.UtcNow
            };

            
            context.Customers.Add(customer);
            await context.SaveChangesAsync();

            
            return new CustomerResponseDto
            {
                Id = customer.Id,
                CompanyName = customer.CompanyName,
                Email = customer.Email,
                Phone = customer.Phone,
                Address = customer.Address,
                CreatedDate = customer.CreatedDate,
                Status=customer.Status,
                
            };
        }
        public async Task<CustomerResponseDto?> UpdateCustomerAsync(int id, UpdateCustomerDto dto, int userId, string role)
        {
            var customer = await context.Customers.FirstOrDefaultAsync(c=>c.Id==id && ! c.IsDeleted);

            if (customer == null)
                throw new NotFoundException("Customer not found.");

            if (customer.IsDeleted)
                throw new NotFoundException("Customer not found.");

            if (role != Roles.Admin && customer.CreatedBy != userId)
                throw new NotFoundException("Customer not found.");
            var exists = await context.Customers
         .AnyAsync(c => c.CompanyName.ToLower().Trim() == dto.CompanyName.ToLower().Trim()
                && c.CreatedBy == userId && c.Id != id && ! c.IsDeleted) ;
            if (exists)
            {
                throw new BadRequestException("Customer already exists.");
            }

            customer.CompanyName = dto.CompanyName;
            customer.Email = dto.Email;
            customer.Phone = dto.Phone;
            customer.Address = dto.Address;
            if (!string.IsNullOrWhiteSpace(dto.Status))
            {
                customer.Status = dto.Status;
            }


            await context.SaveChangesAsync();

            return new CustomerResponseDto
            {
                Id = customer.Id,
                CompanyName = customer.CompanyName,
                Email = customer.Email,
                Phone = customer.Phone,
                Address = customer.Address,
               

            };
        }
        public async Task<bool> DeleteCustomerAsync(int id, int userId, string role)
        {
            var customer = await context.Customers
    .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);

            if (customer == null)
                throw new NotFoundException("Customer not found.");




            customer.IsDeleted = true;
            await context.SaveChangesAsync();

            return true;
        }


    }
}

    

