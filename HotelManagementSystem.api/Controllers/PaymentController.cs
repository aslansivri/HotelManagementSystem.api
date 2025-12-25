using HotelManagementSystem.DAL.Abstract;
using HotelManagementSystem.DTO.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagementSystem.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {

        private readonly IPaymentRepository _repo;

        public PaymentController(IPaymentRepository repo)
        {
            _repo = repo;
        }


        [HttpGet("balance/{reservationId}")]
        public IActionResult GetBalance(int reservationId)
        {
            var balance = _repo.GetPaymentBalanceByReservationId(reservationId);

            if (balance == null)
                return NotFound("Rezervasyon Bulunamadı.");

            return Ok(balance);
        }


        [HttpPost("add")]
        public IActionResult AddPayment([FromBody] PaymentAddDTO dto)
        {
            var result = _repo.AddPayment(dto);
            if (!result)
                return BadRequest("Ödeme Eklenemedi.");

            return Ok("Ödeme başarıyla eklendi.");
        }
    }
}
