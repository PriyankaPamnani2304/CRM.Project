using System.ComponentModel.DataAnnotations;

namespace CRM.API.DTOs.Customer
{
    public class CreateCustomerDto
    {
        [Required]
        [MaxLength(100)]
        public string CompanyName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [RegularExpression(@"^\+?[0-9]{10,15}$", ErrorMessage = "Enter a valid phone number.")]
        public string Phone { get; set; }

        [MaxLength(150)]
       

        public string? Address { get; set;}
    }
}
