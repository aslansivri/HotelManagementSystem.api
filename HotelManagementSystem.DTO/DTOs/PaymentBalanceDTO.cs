using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagementSystem.DTO.DTOs
{
    public class PaymentBalanceDTO
    {
        public decimal TotalPrice { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal Balance { get; set; }
        public bool IsFullyPaid { get; set; }

        public List<PaymentDTO> Payments { get; set; }
    }
}
