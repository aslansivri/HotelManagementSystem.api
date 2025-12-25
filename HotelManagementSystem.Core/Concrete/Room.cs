using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagementSystem.Core.Concrete
{
    public class Room
    {
        public int Id { get; set; }

        public string RoomNumber { get; set; }

        public int RoomTypeId { get; set; }

        public RoomType RoomType { get; set; }


        public int UserId { get; set; }

        public User User { get; set; }


        public List<Reservation> Reservations { get; set; }


    }
}
