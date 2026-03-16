using System.ComponentModel.DataAnnotations;

namespace CRM.API.DTOs.Note
{
    public class CreateNoteDto
    {
        [Required]
        [MaxLength(1000)]
        public string Content { get; set; }

        [Required]
        public int? CustomerId { get; set; }

        public DateTime? ReminderDate { get; set; }
    }
}
