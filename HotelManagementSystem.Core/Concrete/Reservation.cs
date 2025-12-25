using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagementSystem.Core.Concrete
{
    public class Reservation
    {
        public int Id { get; set; }

        public int GuestId { get; set; }

        public Guest Guest { get; set; }


        public int RoomId { get; set; }

        public Room Room { get; set; }


        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }


        public decimal DailyPrice { get; set; }

        public decimal TotalPrice { get; set; }


        public bool IsCheckedIn { get; set; }

        public bool IsCheckedOut { get; set; }

        public bool IsCancelled { get; set; }

        public string? CancellationReason { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime? CancelledDate { get; set; }

        [NotMapped]
        public string Status
        {
            get
            {
                if (CancelledDate != null) return "İptal Edildi";
                if (IsCheckedIn && IsCheckedOut) return "Çıkış Yapıldı";
                if (IsCheckedIn && !IsCheckedOut) return "Giriş Yapıldı";
                return "Rezervasyon";
            }
        }



        public List<Payment> Payments { get; set; }


    }
}
