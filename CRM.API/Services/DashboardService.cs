using CRM.API.Constants;
using CRM.API.Data;
using CRM.API.DTOs.Dashboard;
using CRM.API.DTOs.Note;
using CRM.API.Models;
using CRM.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CRM.API.Services
{
  public class DashboardService:IDashboardService
    {
        private readonly CRMDbContext context;

        public DashboardService(CRMDbContext context)
        {
            this.context = context;
        }

        public async Task<DashboardResponseDto> GetDashboardDataAsync(int userId, string role)
        {
            IQueryable<Customer> customerquery = context.Customers.Where(c=>!c.IsDeleted);
            if(role == Roles.SalesRep)
            {
                customerquery = customerquery.Where(c => c.CreatedBy == userId);
            }
            var totalcustomers = await customerquery.CountAsync();
            var activeustomer = await customerquery.Where(c => c.Status == "Active").CountAsync();
            var inactiveustomer = await customerquery.Where(c => c.Status == "Inactive").CountAsync();
            IQueryable<Contact> contactquery = context.Contacts.Where(c=>!c.Customer.IsDeleted);
            if (role == Roles.SalesRep)
            {
                contactquery = contactquery.Where(c => c.Customer.CreatedBy== userId);
            }
            var totalcontacts = await contactquery.CountAsync();
            IQueryable<Note> notequery = context.Notes.Where(c=>!c.Customer.IsDeleted);
            if (role == Roles.SalesRep)
            {
                notequery = notequery.Where(c => c.Customer.CreatedBy == userId);
            }
            var now = DateTime.UtcNow;
            var next7Days = now.AddDays(7);

            var overdueReminders = await notequery
                .Where(n => n.ReminderDate != null &&
                            n.ReminderDate < now &&
                            !n.IsReminderCompleted)
                .CountAsync();

            var upcomingReminders = await notequery
                .Where(n => n.ReminderDate != null &&
                            n.ReminderDate >= now &&
                            n.ReminderDate <= next7Days &&
                            !n.IsReminderCompleted)
                .CountAsync();
            var recentnotes = await notequery
                .OrderByDescending(c => c.CreatedDate)
                .Take(5)
                .Select(c => new NoteResponseDto { 
                   Id=c.Id,
                   Content=c.Content,
                   CreatedDate=c.CreatedDate,
                   CustomerId=c.CustomerId,
                   ReminderDate=c.ReminderDate,
                   IsReminderCompleted=c.IsReminderCompleted


                
                
                
                }).ToListAsync();

            return new DashboardResponseDto { 
               TotalCustomers=totalcustomers,
               TotalContacts=totalcontacts,
               RecentNotesCount=recentnotes,
               ActiveCustomers=activeustomer,
               InactiveCustomers=inactiveustomer,
               OverdueReminders = overdueReminders,
                UpcomingReminders = upcomingReminders
            };


        }
    }
}
