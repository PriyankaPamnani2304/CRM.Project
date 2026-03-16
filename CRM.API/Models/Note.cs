using System.ComponentModel.DataAnnotations;

namespace CRM.API.Models
{
    public class Note
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(1000)]
        public string Content { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedDate { get; set; }

        [Required]
        public int CreatedBy { get; set; }

                                                     
        [Required]
        public int CustomerId { get; set; }

        public Customer Customer { get; set; }

    
        public DateTime? ReminderDate { get; set; }

        public bool IsReminderCompleted { get; set; } = false;
    }
}
