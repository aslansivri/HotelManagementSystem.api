using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagementSystem.DTO.DTOs
{
    public class RoomCalendarDTO
    {
        public int RoomId { get; set; }

        public string RoomNumber { get; set; }

        public string RoomType { get; set; }

        public List<CalendarReservationDTO> Reservations { get; set; }


    }
}
