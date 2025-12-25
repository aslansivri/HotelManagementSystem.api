using HotelManagementSystem.DAL.Abstract;
using HotelManagementSystem.DTO.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace HotelManagementSystem.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReservationController : ControllerBase
    {
        private readonly IReservationRepository _repo;

        public ReservationController(IReservationRepository repo)
        {
            _repo = repo;
        }

        [HttpGet("user/{userId}")]
        public IActionResult GetReservationsByUser(int userId)
        {
            var reservations = _repo.GetReservationsByUserId(userId);
            return Ok(reservations);
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddReservation([FromBody] ReservationCreateDTO dto)
        {
            var result = await _repo.CreateReservationAsync(dto);
            if (!result)
                return BadRequest("Rezervasyon oluşturulamadı.");
            return Ok("Rezervasyon başarıyla oluşturuldu.");
        }

        [HttpGet("calendar/{userId}")]
        public IActionResult GetCalendarData(int userId)
        {
            var result = _repo.GetCalendarDataByUserId(userId);
            return Ok(result);
        }

        [HttpPost("checkout/{reservationId}")]
        public IActionResult CheckOut(int reservationId)
        {
            var result = _repo.CheckOut(reservationId);

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
                
        }

        [HttpPost("checkin/{reservationId}")]
        public IActionResult CheckIn(int reservationId)
        {
            var result = _repo.CheckIn(reservationId);

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }

        [HttpPost("cancel")]
        public IActionResult CancelReservation([FromBody] ReservationCancelDTO dto)
        {
            var result = _repo.CancelReservation(dto);

            if(!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }

        [HttpPut("update")] 
        public async Task<IActionResult> UpdateReservation([FromBody] ReservationUpdateDTO dto)
        {

            if(dto == null)
                return BadRequest("DTO null geldi.");

            var success = await _repo.UpdateReservationAsync(dto);

            if(!success)
                return NotFound("Rezervasyon Bulunamadı.");

            return Ok("Rezervasyon başarıyla güncellendi.");
        }


        [HttpGet("detail/{id}")]
        public async Task<IActionResult> GetDetail(int id)
        {
            var result = await _repo.GetReservationDetailAsync(id);
            if (result == null)
                return NotFound("Rezervasyon bulunamadı");

            return Ok(result);
        }

        [HttpPost("overview")]
        public IActionResult GetOverview([FromBody] ReservationFilterDTO filter)
        {
            var result = _repo.GetReservationOverview(filter);
            return Ok(result);
        }

        [HttpGet("overview")]
        public IActionResult GetOverviewByUserId([FromQuery] int userId)
        {
            var filter = new ReservationFilterDTO
            {
                UserId = userId
            };

            var result = _repo.GetReservationOverview(filter);
            return Ok(result);
        }

        [HttpPost("check-conflict")]
        public IActionResult CheckReservationConflict([FromBody] ReservationConflictDTO dto)
        {
            var hasConflict = _repo.HasReservationConflict(dto);
            if (hasConflict)
            {
                return BadRequest("Seçilen tarih aralığında bu odada başka bir rezervasyon mevcut.");
            }

            return Ok("Uygun.");
        }
    }

    }



