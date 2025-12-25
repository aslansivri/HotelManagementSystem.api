using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagementSystem.DTO.DTOs
{
    public class ReservationUpdateDTO
    {
        public int ReservationId { get; set; }
        public int NewRoomId { get; set; }
        public DateTime NewStartDate { get; set; }
    }
}
