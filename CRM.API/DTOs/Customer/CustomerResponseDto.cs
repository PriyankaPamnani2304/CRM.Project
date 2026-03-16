namespace CRM.API.DTOs.Customer
{
    public class CustomerResponseDto
    {
        public int Id { get; set; }

        public string CompanyName { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }

        public string? CreatedBy{ get; set; }
        public string? Address { get; set; }

        public DateTime CreatedDate { get; set; }
        public string Status { get; set; }

    }
}
