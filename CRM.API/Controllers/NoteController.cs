using CRM.API.Constants;
using CRM.API.DTOs.Note;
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
    public class NoteController : ControllerBase
    {
        private readonly INoteService service;

        public NoteController(INoteService service) {
            this.service = service;
        }
        [Authorize(Roles = $"{Roles.Admin},{Roles.SalesRep}")]
        [HttpPost]
        public async Task<IActionResult> CreateNote([FromBody] CreateNoteDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier).Value
            );

            var role = User.FindFirst(ClaimTypes.Role).Value;
            var result = await service.CreateNoteAsync(dto, userId, role);
           


            return Ok(result);
        }
        [Authorize(Roles = $"{Roles.Admin},{Roles.SalesRep},{Roles.Viewer}")]
        [HttpGet]
        public async Task<IActionResult> GetNotes()
        {
            var userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier).Value
            );

            var role = User.FindFirst(ClaimTypes.Role).Value;
            var result = await service.GetAllNotesAsync(userId, role);
            return Ok(result);

        }
        [Authorize(Roles = $"{Roles.Admin},{Roles.SalesRep},{Roles.Viewer}")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetNoteById(int id)
        {
            var userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier).Value
            );

            var role = User.FindFirst(ClaimTypes.Role).Value;
            var result = await service.GetNoteByIdAsync(id, userId, role);
           
            return Ok(result);
        }






        [Authorize(Roles = $"{Roles.Admin},{Roles.SalesRep}")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateNote(int id ,[FromBody]UpdateNoteDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
           
            var userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier).Value
            );
            var role = User.FindFirst(ClaimTypes.Role).Value;
            var result = await service.UpdateNoteAsync(id,dto, userId, role);
           


            return Ok(result);
        }
        [Authorize(Roles = $"{Roles.Admin}")]
        [HttpDelete("{id}")]
        public async  Task<IActionResult> DeleteNote(int id)
        {
            var userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier).Value
            );
            var role = User.FindFirst(ClaimTypes.Role).Value;
            var result = await service.DeleteNoteAsync(id,role);
           
            return NoContent();
        }
        [HttpGet("{customerId}/notes")]
        [Authorize(Roles = $"{Roles.Admin},{Roles.SalesRep},{Roles.Viewer}")]
        public async Task<IActionResult> GetNotesByCustomer(int customerId)
        {
            var userId = int.Parse(
               User.FindFirst(ClaimTypes.NameIdentifier).Value
           );
            var role = User.FindFirst(ClaimTypes.Role).Value;


            var contacts = await service.GetNotesByCustomerIdAsync(customerId, userId, role);
            return Ok(contacts);
        }
    }
}
