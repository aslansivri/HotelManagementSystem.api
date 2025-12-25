using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagementSystem.DTO.DTOs
{
    public class UserReservationDTO
    {
        public string RoomNumber { get; set; }

        public string RoomType { get; set; }

        public string GuestFullName { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public decimal TotalPrice { get; set; }


    }
}
