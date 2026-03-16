using CRM.API.Constants;
using CRM.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CRM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
  public class DashboardController : ControllerBase
    {
        private readonly IDashboardService service;

        public DashboardController(IDashboardService service)
        {
            this.service = service;
        }
        [HttpGet]
        [Authorize(Roles = $"{Roles.Admin},{Roles.SalesRep},{Roles.Viewer}")]
        public async Task<IActionResult> GetDashboard()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var role = User.FindFirst(ClaimTypes.Role).Value;
            var result = await service.GetDashboardDataAsync(userId, role);
            return Ok(result);
        }
    }
}
