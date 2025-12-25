using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HotelManagementSystem.DTO.DTOs;

namespace HotelManagementSystem.DAL.Abstract
{
    public interface IPaymentRepository
    {
        PaymentBalanceDTO GetPaymentBalanceByReservationId(int reservationId);

        bool AddPayment(PaymentAddDTO dto);
    }
}
