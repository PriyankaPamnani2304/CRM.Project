using CRM.API.Constants;
using CRM.API.DTOs.Contact;
using CRM.API.Models;
using CRM.API.Services;
using CRM.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CRM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactController : ControllerBase
    {
        private readonly IContactService service;

        public ContactController(IContactService service)
        {
            this.service = service;
        }
        [Authorize(Roles = $"{Roles.Admin},{Roles.SalesRep}")]
        [HttpPost]
        public async Task<IActionResult> CreateContact([FromBody]CreateContactDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);


            var userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier).Value
            );

            var role = User.FindFirst(ClaimTypes.Role).Value;


            var result = await service.CreateContactAsync(dto, userId, role);

           

            return Ok(result);
        }
        [Authorize(Roles = $"{Roles.Admin},{Roles.SalesRep},{Roles.Viewer}")]
        [HttpGet]
        public async Task<IActionResult> GetContacts()
        {
            var userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier).Value
            );
            var role = User.FindFirst(ClaimTypes.Role).Value;

            var contacts = await service.GetAllContactsAsync(userId, role);

            return Ok(contacts);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = $"{Roles.Admin},{Roles.SalesRep},{Roles.Viewer}")]
        public async Task<IActionResult> GetContactById(int id)
        {
            var userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier).Value
            );
            var role = User.FindFirst(ClaimTypes.Role).Value;
            var contacts = await service.GetContactByIdAsync(id, userId, role);
            

            return Ok(contacts);

        }
        [Authorize(Roles = $"{Roles.Admin},{Roles.SalesRep}")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateContact(int id, UpdateContactDto dto)
        {
            var userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier).Value
            );
            var role = User.FindFirst(ClaimTypes.Role).Value;

            var result = await service.UpdateContactAsync(id, dto, userId, role);

           
            return Ok(result);
        }
        [Authorize(Roles = Roles.Admin)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteContact(int id)
        {
            var role = User.FindFirst(ClaimTypes.Role).Value;

            var result = await service.DeleteContactAsync(id, role);

            
            return NoContent();
        }
        [HttpGet("{customerId}/contacts")]
        [Authorize(Roles = $"{Roles.Admin},{Roles.SalesRep},{Roles.Viewer}")]
        public async Task<IActionResult> GetContactsByCustomer(int customerId)
        {
            var userId = int.Parse(
               User.FindFirst(ClaimTypes.NameIdentifier).Value
           );
            var role = User.FindFirst(ClaimTypes.Role).Value;


            var contacts = await service.GetContactsByCustomerIdAsync(customerId, userId, role);
            return Ok(contacts);
        }


    }
}

