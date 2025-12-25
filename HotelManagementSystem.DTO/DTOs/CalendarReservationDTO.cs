using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagementSystem.DTO.DTOs
{
    public class CalendarReservationDTO
    {
        public int Id { get; set; }


        public DateTime Start { get; set; }

        public DateTime End { get; set; }

        public string Guest { get; set; }

        public bool IsCheckedOut { get; set; }

        public bool IsCheckedIn { get; set; }
    }
}
