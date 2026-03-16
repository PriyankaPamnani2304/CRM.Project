using CRM.API.Constants;
using CRM.API.Data;
using CRM.API.DTOs.User;
using CRM.API.Exceptions;
using CRM.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Diagnostics;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CRM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly CRMDbContext context;
        private readonly IConfiguration configuration;
       
        public AuthController(CRMDbContext context, IConfiguration configuration)
        {
            this.context = context;
            this.configuration = configuration;
        }
        
        [HttpPost("Register")]
        public IActionResult Register([FromBody] RegisterUserDto dto)
        {

            if (!ModelState.IsValid)
                return BadRequest(ModelState);


            if (context.Users.Any(u => u.Email == dto.Email))
                throw new BadRequestException("Email already exists!");

            
            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                Role = Roles.Viewer,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
            };

            context.Users.Add(user);
            context.SaveChanges();

            
            var response = new UserResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role
            };

            return Ok(new
            {
                User = response,
                Message = "You are registered as Viewer!  Please contact Admin to get your role updated!"
            });
        }
        [Authorize]
        [HttpGet("me")]
        public IActionResult GetCurrentUser()
        {
            var userId = 
                User.FindFirst(ClaimTypes.NameIdentifier).Value
            ;

            if (userId == null)
                return Unauthorized();

            var user = context.Users.FirstOrDefault(u => u.Id.ToString() == userId);

            if (user == null)
                throw new NotFoundException("User Not Found");

            return Ok(new UserResponseDto
            {
                Id=user.Id,
                Name=user.Name,
                Email=user.Email,
                Role=user.Role
            });
        }


        [HttpPost("Login")]
        public IActionResult Login([FromBody] LoginUserDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

           var user = context.Users.FirstOrDefault(x => x.Email == dto.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return Unauthorized("Invalid credentials");

            var token = GenerateJwtToken(user);

            return Ok(new
            {
                Token = token,
                User = new UserResponseDto
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email,
                    Role = user.Role
                }
            });
        }

        private string GenerateJwtToken(User user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(configuration["Jwt:Key"])
            );

            var creds = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256
            );

            var token = new JwtSecurityToken(
                issuer: configuration["Jwt:Issuer"],
                audience: configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        [Authorize(Roles = "Admin")]
        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await context.Users
                .Select(u => new UserResponseDto
                {
                    Id=u.Id,
                   Name= u.Name,
                   Email= u.Email,
                    Role=u.Role,
                })
                .ToListAsync();

            return Ok(users);
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpPut("UpdateRole/{userId}")]
        public async Task<IActionResult> UpdateRole(int userId, [FromQuery] string role)
        {
            var user = context.Users.Find(userId);
            if (user == null)
                throw new NotFoundException("User Not Found");
            var LogedInUserId=
              int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value)
          ;
            if (LogedInUserId== userId)
            {
                throw new BadRequestException("Admin cant update their Role!");
            }

            if (!new[] { Roles.Admin, Roles.SalesRep, Roles.Viewer }.Contains(role))
                throw new BadRequestException("Not a Valid Role! ");

            user.Role = role;
            await context.SaveChangesAsync();

            return Ok(new
            {
                Message = "Your role has been verified and successfully updated.",
                User = new UserResponseDto
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email,
                    Role = user.Role
                }
            });
        }
       


    }
}
