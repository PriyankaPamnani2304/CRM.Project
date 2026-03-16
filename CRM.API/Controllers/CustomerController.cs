using CRM.API.Constants;
using CRM.API.Data;
using CRM.API.DTOs.Customer;
using CRM.API.Services;
using CRM.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using CRM.API.Exceptions;


namespace CRM.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService service;
        private readonly CRMDbContext context;

        public CustomerController(ICustomerService service, CRMDbContext context)
        {
            this.service = service;
            this.context = context;
        }
        [HttpGet("search")]
        [Authorize(Roles = $"{Roles.Admin},{Roles.SalesRep},{Roles.Viewer}")]
        public async Task<IActionResult> GetCustomers([FromQuery] CustomerFilterDto dto)
        {
            var userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier).Value
            );

            var role = User.FindFirst(ClaimTypes.Role).Value;

            var customers = await service.GetCustomersAsync(dto, userId, role);

            return Ok(customers);
        }
        [HttpGet("{id}")]
        [Authorize(Roles = $"{Roles.Admin},{Roles.SalesRep},{Roles.Viewer}")]
        public async Task<IActionResult> GetCustomerById(int id)
        {
            var userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier).Value
            );

            var role = User.FindFirst(ClaimTypes.Role).Value;

            var customer = await service.GetCustomerByIdAsync(id, userId, role);



            return Ok(customer);
        }
        [HttpPost]
        [Authorize(Roles = $"{Roles.Admin},{Roles.SalesRep}")]
        public async Task<IActionResult> CreateCustomer([FromBody] CreateCustomerDto dto)
        {

            if (!ModelState.IsValid)
                return BadRequest(ModelState);


            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var role = User.FindFirst(ClaimTypes.Role).Value;



            var createdCustomer = await service.CreateCustomerAsync(dto, userId);


            return CreatedAtAction(
        nameof(GetCustomerById),
        new { id = createdCustomer.Id },
        createdCustomer);
        }
        [HttpPut("{id}")]
        [Authorize(Roles = $"{Roles.Admin},{Roles.SalesRep}")]
        public async Task<IActionResult> UpdateCustomer(int id, [FromBody] UpdateCustomerDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var role = User.FindFirst(ClaimTypes.Role).Value;


            var updatedCustomer = await service.UpdateCustomerAsync(id, dto, userId, role);



            return Ok(updatedCustomer);
        }
        [HttpDelete("{id}")]
        [Authorize(Roles = $"{Roles.Admin}")]
        public async Task<IActionResult> DeleteCustomer(int id)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var role = User.FindFirst(ClaimTypes.Role).Value;

            var result = await service.DeleteCustomerAsync(id, userId, role);


            return NoContent();
        }
        [HttpGet("{id}/status")]
        public async Task<ActionResult> GetCustomerStatus(int id)
        {
            var customer = await context.Customers.FindAsync(id);

            if (customer == null)
                throw new NotFoundException("Customer not found");

            return Ok(new
            {
                id = customer.Id,
                status = customer.Status
            });



        }

    }
}
