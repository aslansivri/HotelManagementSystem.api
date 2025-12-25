using HotelManagementSystem.DAL.Abstract;
using HotelManagementSystem.DTO.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagementSystem.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserRepository _userRepo;

        public UserController(IUserRepository repo)
        {
            _userRepo = repo;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest("E-posta ve şifre boş olamaz.");

            var user = _userRepo.ValidateUser(dto.Email, dto.Password);
            if (user == null)
                return Unauthorized("Geçersiz e-posta veya şifre.");

            return Ok(user);
        }

        [HttpGet("Rooms")]
        public IActionResult GetUserRooms([FromQuery] int userId)
        {
            var rooms = _userRepo.GetUserRooms(userId);

            return Ok(rooms);
        }


    }
}


