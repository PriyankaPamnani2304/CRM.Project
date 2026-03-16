using System.ComponentModel.DataAnnotations;

namespace CRM.API.DTOs.Contact
{
    public class UpdateContactDto
    {
        
            [Required]
            [MaxLength(100)]
            public string Name { get; set; }

            [MaxLength(100)]
            public string? Position { get; set; }

            [Required]
            [EmailAddress]
            public string Email { get; set; }

           [RegularExpression(@"^\+?[0-9]{10,15}$", ErrorMessage = "Enter a valid phone number.")]
           public string? Phone { get; set; }
            //public int CustomerId { get; set; }
    }

    }

