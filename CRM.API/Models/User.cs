using System.ComponentModel.DataAnnotations;

namespace CRM.API.Models
{
    public class User
    {
        [Required]
        public string PasswordHash { get; set; }
        [Required]
        public string Role { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Name { get; set; }
        public int Id { get; set; }
    }
}
