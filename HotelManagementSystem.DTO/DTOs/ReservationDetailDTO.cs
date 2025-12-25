using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagementSystem.DTO.DTOs
{
    public class ReservationDetailDTO
    {
        public int Id { get; set; }

        public string GuestName { get; set; }

        public string RoomNumber { get; set; }

        public string RoomType { get; set; }

        public DateTime CheckIn { get; set; }

        public DateTime CheckOut { get; set; }

        public decimal TotalPrice { get; set; }

        public decimal DailyPrice { get; set; }


        public bool IsCheckedIn { get; set; }

        public bool IsCheckedOut { get; set; }

        public string Channel { get; set; } = "Otel";


        public List<PaymentDTO> Payments { get; set; }

        public decimal Balance { get; set; }




    }
}
