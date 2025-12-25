using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagementSystem.Core.Concrete
{
    public class Guest
    {

        public int Id { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string PhoneNumber { get; set; }

        public string NationalId { get; set; }

        public string Email { get; set; }

        public int UserId { get; set; }

        public User User { get; set; }


        public List<Reservation> Reservations { get; set; }




    }
}
