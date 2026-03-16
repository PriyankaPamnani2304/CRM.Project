using System.ComponentModel.DataAnnotations;

namespace CRM.API.DTOs.Note
{
    public class NoteResponseDto
    {
        public int Id { get; set; }

        public string Content { get; set; }

        public int CustomerId { get; set; }
        public string CustomerName { get; set; }

        public string CustomerStatus { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime? ReminderDate { get; set; }

        public bool IsReminderCompleted { get; set; } = false;
    }
}
