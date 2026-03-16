using System.ComponentModel.DataAnnotations;

namespace CRM.API.DTOs.Note
{
    public class UpdateNoteDto
    {
        [Required]
        [MaxLength(1000)]
        public string Content { get; set; }

        public DateTime? ReminderDate { get; set; }

        public bool IsReminderCompleted { get; set; }
    }
}
