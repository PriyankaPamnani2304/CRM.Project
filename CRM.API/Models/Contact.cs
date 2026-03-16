using System.ComponentModel.DataAnnotations;

namespace CRM.API.Models
{
    public class Contact
    {
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedDate { get; set; }
        public int CreatedBy { get; set; }

        [MaxLength(20)]
        public string? Phone { get; set; }

        [Required]
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [MaxLength(100)]
        public string? Position { get; set;}

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        public int Id { get; set; }
    }
}
