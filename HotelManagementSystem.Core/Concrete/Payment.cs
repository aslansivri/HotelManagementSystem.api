using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagementSystem.Core.Concrete
{
    public class Payment
    {

        public int Id { get; set; }

        public int ReservationId { get; set; }

        public Reservation Reservation { get; set; }


        public DateTime PaymentDate { get; set; }

        public decimal Amount { get; set; }

        public string Description { get; set; }


    }
}
