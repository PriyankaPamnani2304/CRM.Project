using CRM.API.Constants;
using CRM.API.Data;
using CRM.API.DTOs.Contact;
using CRM.API.DTOs.Customer;
using CRM.API.DTOs.Note;
using CRM.API.Exceptions;
using CRM.API.Models;
using CRM.API.Services.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace CRM.API.Services
{
    public class NoteService:INoteService
    {
        private readonly CRMDbContext context;

        public NoteService(CRMDbContext context)
        {
            this.context = context;
        }
       public async Task<NoteResponseDto?> CreateNoteAsync(CreateNoteDto dto, int userId, string role)
        {
           var customers= await context.Customers.FindAsync(dto.CustomerId);
            if(customers == null)
            {
                throw new NotFoundException("Customer not found.");
            }
            if (customers.IsDeleted)
            {
                throw new NotFoundException("Customer not found.");
            }
            if (customers.Status == "Inactive")
                throw new BadRequestException("Cannot add contact to inactive customer.");
            if (dto.ReminderDate != null && dto.ReminderDate < DateTime.Now)
            {
                throw new BadRequestException("Reminder date is in the past!");
            }
            if (role ==Roles.SalesRep && customers.CreatedBy != userId)
            {
                throw new NotFoundException("Customer not found.");
            }
            var note = new Note { 
                Content=dto.Content,
                CreatedBy=userId,
                CustomerId=dto.CustomerId.Value,
                ReminderDate=dto.ReminderDate,
                CreatedDate=DateTime.UtcNow,

            };
            context.Notes.Add(note);
            await context.SaveChangesAsync();
            var notes = new NoteResponseDto { 
                Id =note.Id,
                CustomerId=note.CustomerId,
                Content=note.Content,
                CreatedDate=note.CreatedDate,
                ReminderDate=note.ReminderDate,
                IsReminderCompleted=note.IsReminderCompleted,
                CustomerName=customers.CompanyName,
                CustomerStatus=customers.Status
                

             };
            return notes;



        }
       public async Task<List<NoteResponseDto>> GetAllNotesAsync(int userId, string role)
        {
            IQueryable<Note> query = context.Notes.Where(c=>!c.Customer.IsDeleted);
            if (role == Roles.SalesRep)
            {
                query = query.Where(c => c.Customer.CreatedBy == userId);
            }
            var notes = await query.Select(c => new NoteResponseDto {
                Id=c.Id,
                CustomerId=c.CustomerId,
                CustomerName=c.Customer.CompanyName,
                CreatedDate=c.CreatedDate,
                Content=c.Content,
                ReminderDate=c.ReminderDate,
                IsReminderCompleted = c.IsReminderCompleted,
                CustomerStatus=c.Customer.Status,
            }).ToListAsync();
            return notes;
        }
        public async Task<NoteResponseDto?> GetNoteByIdAsync(int id, int userId, string role)
        {
            IQueryable<Note> query = context.Notes.Where(c=>!c.Customer.IsDeleted);
            if (role == Roles.SalesRep)
            {
                query = query.Where(c => c.Customer.CreatedBy == userId);
            }
            var notes = await query.Where(c => c.Id == id).Select(c => new NoteResponseDto
            {
                Id = c.Id,
                CustomerId = c.CustomerId,
                CustomerName=c.Customer.CompanyName,
                CreatedDate = c.CreatedDate,
                Content = c.Content,
                ReminderDate = c.ReminderDate,
                IsReminderCompleted = c.IsReminderCompleted,
                CustomerStatus=c.Customer.Status,
            }).FirstOrDefaultAsync();
            if (notes == null)
            {
                throw new NotFoundException("Note Not Found");
            }
            return notes;
        }
        public async Task<NoteResponseDto?> UpdateNoteAsync(int id, UpdateNoteDto dto, int userId, string role)
        {
            var notes = await context.Notes
                .Include(c => c.Customer)
                .Where(c => c.Id == id)
                .FirstOrDefaultAsync();
            if (notes == null)
            {
                throw new NotFoundException("note not found");
            }
            if (notes.Customer.IsDeleted)
            {
                throw new NotFoundException("note not found");
            }
           
            if (notes.Customer.Status == "Inactive")
            {
                throw new BadRequestException("cannot update note of Inactive Customer");
            }
            if (role == Roles.SalesRep && notes.Customer.CreatedBy != userId)
            {
                throw new NotFoundException("note not found");
            }
            if (dto.ReminderDate != null && dto.ReminderDate < DateTime.Now)
            {
                throw new BadRequestException("reminder date is in past ");
            }
            notes.Content = dto.Content;
            notes.ReminderDate = dto.ReminderDate;
            notes.IsReminderCompleted = dto.IsReminderCompleted;

            await context.SaveChangesAsync();
            return new NoteResponseDto {
                Id = notes.Id,
                CustomerId = notes.CustomerId,
                CreatedDate = notes.CreatedDate,
                Content = notes.Content,
                ReminderDate = notes.ReminderDate,
                IsReminderCompleted = notes.IsReminderCompleted,
                CustomerName=notes.Customer.CompanyName,
                CustomerStatus=notes.Customer.Status,
            };





        }
      public  async Task<bool> DeleteNoteAsync(int id, string role)
        {
            var note = await context.Notes
                .Include(c=>c.Customer)
                .Where(c => c.Id == id)
                .FirstOrDefaultAsync();
            if (note == null || note.Customer.IsDeleted)
            {
                throw new NotFoundException("note not found");
            }
            context.Notes.Remove(note);
            await context.SaveChangesAsync();
            return true;
        }
        public async Task<List<NoteResponseDto>> GetNotesByCustomerIdAsync(int customerId, int userId, string role)
        {
            
            var customer = await context.Customers.FindAsync(customerId);
            if (customer == null)
                throw new NotFoundException("Customer not found.");
            if (customer.IsDeleted)
                throw new NotFoundException("Customer not found.");

            if (role == Roles.SalesRep && customer.CreatedBy != userId)
                throw new NotFoundException("Customer not found.");

            
            var notes = await context.Notes
                .Where(n => n.CustomerId == customerId)
                .OrderByDescending(n => n.CreatedDate)
                .Select(n => new NoteResponseDto
                {
                    Id = n.Id,
                    CustomerId = n.CustomerId,
                    CreatedDate = n.CreatedDate,
                    Content = n.Content,
                    ReminderDate = n.ReminderDate,
                    IsReminderCompleted = n.IsReminderCompleted,
                    CustomerName = customer.CompanyName,
                    CustomerStatus=customer.Status,

                })
                .ToListAsync();

            return notes;
        }




    }

    }
    

