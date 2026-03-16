using System.ComponentModel.DataAnnotations;

namespace CRM.API.DTOs.Contact
{
    public class ContactResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Position { get; set; }
        public string Email { get; set; }

        [MaxLength(20)]
        public string? Phone { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set;}
        public string CustomerStatus { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
