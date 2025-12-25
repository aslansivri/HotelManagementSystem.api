using HotelManagementSystem.DAL.Abstract;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagementSystem.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SystemDateController : ControllerBase
    {
        private readonly ISystemDateRepository _repo;

        public SystemDateController(ISystemDateRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public IActionResult GetSystemDate()
        {
            var date = _repo.GetCurrentSystemDate();
            return Ok(date);
        }

        [HttpGet("shouldclose")]
        public IActionResult ShouldCloseDay()
        {
            var shouldClose = _repo.ShouldCloseDay();
            return Ok(new {shouldClose});
        }

        [HttpGet("pending")]
        public IActionResult GetPendingEndOfDayItems()
        {
           var list = _repo.GetPendingEndOfDayReservations();

            var result = list.Select(r => new
            {
                r.Id,
                RoomNumber = r.Room.RoomNumber,
                Guest = r.Guest.FirstName + " " + r.Guest.LastName,
                r.StartDate,
                r.EndDate,
                r.IsCheckedIn,
                r.IsCheckedOut
            });

            return Ok(result);
        }

        [HttpPost("endofday")]
        public IActionResult CloseDay()
        {
           var result = _repo.CloseDayIfPossible();

            if (!result)
                return BadRequest("Check-in veya check-out yapılmamış rezervasyonlar mevcut. günü kapatmak için bekleyen işlemleri tamamlayınız.");

            return Ok("Sistem günü başarıyla güncellenmiştir.");
        }
    }
}
