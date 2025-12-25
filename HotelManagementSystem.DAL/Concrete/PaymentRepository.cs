using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HotelManagementSystem.Core.Concrete;
using HotelManagementSystem.Core.Contexts;
using HotelManagementSystem.DAL.Abstract;
using HotelManagementSystem.DTO.DTOs;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.DAL.Concrete
{
    public class PaymentRepository:IPaymentRepository
    {
        private readonly HmsContext _context;

        public PaymentRepository(HmsContext context)
        {
            _context = context;
        }

        public bool AddPayment(PaymentAddDTO dto)
        {
            var reservation = _context.Reservations.Find(dto.ReservationId);

            if (reservation == null) 
            return false;

            var payment = new Payment
            {
                ReservationId = dto.ReservationId,
                PaymentDate = dto.PaymentDate,
                Amount = dto.Amount,
                Description = dto.Description
            };

            _context.Payments.Add(payment);
            return _context.SaveChanges() > 0;
        }

        public PaymentBalanceDTO GetPaymentBalanceByReservationId(int reservationId)
        {
            var reservation = _context.Reservations.Find(reservationId);
            if (reservation == null)
                return null;

            var payments = _context.Payments
                .Where(p => p.ReservationId == reservationId)
                .Select(p => new PaymentDTO
                {
                    Id = p.Id,
                    ReservationId = p.ReservationId,
                    Amount = p.Amount,
                    Description = p.Description,
                    PaymentDate = p.PaymentDate
                }).ToList();

            var days = (reservation.EndDate - reservation.StartDate).Days;

            var totalPrice = reservation.TotalPrice > 0
                ? reservation.TotalPrice
                : reservation.DailyPrice * days;

            var paid = payments.Sum(p => p.Amount);
            var balance = totalPrice - paid;

            return new PaymentBalanceDTO
            {
                TotalPrice = totalPrice,
                PaidAmount = paid,
                Balance = balance,
                IsFullyPaid = balance <= 0,
                Payments = payments
            };
        }
    }
}
