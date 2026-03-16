using System.ComponentModel.DataAnnotations;

namespace CRM.API.DTOs.Customer
{
    public class CustomerFilterDto
    {
        
        public string? status { get; set; }
        public string? search { get; set; }
        public int page { get; set; } = 1;
        public int pageSize { get; set; } = 10;
    }
}
