using System.Security.Claims;
using HotelManagementSystem.DAL.Abstract;
using HotelManagementSystem.DTO.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagementSystem.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GuestController : ControllerBase
    {
        private readonly IGuestRepository _guestRepo;
        private readonly IHttpContextAccessor _contextAccessor;

        public GuestController(IHttpContextAccessor contextAccessor, IGuestRepository guestRepo)
        {
            _contextAccessor = contextAccessor;
            _guestRepo = guestRepo;
        }

        private int GetUserId()
        {
            var id = _contextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(id);
        }

        [HttpGet]
        public IActionResult GetAllGuestsForUser()
        {
            int userId = 1;

            var guests = _guestRepo.GetGuestsByUserId(userId);
            return Ok(guests);
        }

        [HttpPost]
        public IActionResult AddGuest([FromBody] GuestAddDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = 1;
            var added = _guestRepo.AddGuest(dto, userId);
            return Ok(added);
        }
    }
}
