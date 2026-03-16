using CRM.API.DTOs.Note;

namespace CRM.API.DTOs.Dashboard
{
    public class DashboardResponseDto
    {
        public List<NoteResponseDto> RecentNotesCount { get; set; }
        public int TotalContacts { get; set; }
        public int TotalCustomers { get; set; }
        public int ActiveCustomers { get; set; }
        public int InactiveCustomers { get; set; }
        public int OverdueReminders { get; set; }
        public int UpcomingReminders { get; set; }

    }
}
