using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using HotelManagementSystem.Core.Concrete;
using HotelManagementSystem.Core.Contexts;
using HotelManagementSystem.DAL.Abstract;
using HotelManagementSystem.DTO.DTOs;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.DAL.Concrete
{
    public class ReservationRepository:IReservationRepository
    {
        private readonly HmsContext _context;

        public ReservationRepository(HmsContext context)
        {
            _context = context;
        }

        public ReservationResultDTO CancelReservation(ReservationCancelDTO dto)
        {
            var reservation = _context.Reservations.Find(dto.ReservationId);

            if (reservation == null)
                return new ReservationResultDTO
                {
                    Success = false,
                    Message = "Rezervasyon bulunamadı."
                };

            if (reservation.IsCheckedIn)
                return new ReservationResultDTO
                {
                    Success = false,
                    Message = "Check-in yapılmış bir rezervasyon iptal edilemez."
                };

            if (reservation.IsCancelled)
                return new ReservationResultDTO
                {
                    Success = false,
                    Message = "Rezervasyon zaten iptal edilmiş."
                };

            reservation.IsCancelled = true;
            reservation.CancellationReason = dto.Reason;

            _context.Reservations.Update(reservation);
            _context.SaveChanges();

            return new ReservationResultDTO
            {
                Success = true,
                Message = $"Rezervasyon iptal edildi. Sebep : {dto.Reason}"
            };
        }

        public ReservationResultDTO CheckIn(int reservationId)
        {
            var reservation = _context.Reservations.Find(reservationId);

            if (reservation == null)
                return new ReservationResultDTO() { Success = false ,Message = "Rezervasyon Bulunamadı."};

            if (reservation.IsCheckedIn)
                return new ReservationResultDTO() { Success = false, Message = "Bu Misafir zaten giriş yapmış." };

            var today = DateTime.Now.Date;

            if (today < reservation.StartDate.Date)
                return new ReservationResultDTO() { Success = false, Message = "Rezervasyon tarihinden önce giriş yapılamaz. Isterseniz yeni bir rezervasyon oluşturun veya rezervasyonu güncelleyin." };

            reservation.IsCheckedIn = true;
            _context.Reservations.Update(reservation);
            _context.SaveChanges();

            return new ReservationResultDTO() { Success = true, Message = "Check-in işlemi başarıyla tamamlandı." };
        }

        public ReservationResultDTO CheckOut(int reservationId)
        {
            var reservation = _context.Reservations
                .Include(r => r.Payments)
                .FirstOrDefault(r => r.Id == reservationId);

            if (reservation == null)
                return new ReservationResultDTO() { Success = false , Message="Rezervasyon Bulunamadı."};

            if (reservation.IsCheckedOut)
                return new ReservationResultDTO() { Success = false, Message = "Rezervasyon zaten çıkış yapılmış" };

            var totalPaid = reservation.Payments.Sum(p => p.Amount);

            if (totalPaid < reservation.TotalPrice)
            {
                var remaining = reservation.TotalPrice - totalPaid;
                return new ReservationResultDTO() { Success = false, Message = $"Ödeme Eksik çıkış için kalan tutar: {remaining}" }; // tutarın tamamı ödenmediyse çıkış yapılamaz.
            }
            reservation.IsCheckedOut = true;
            _context.Reservations.Update(reservation);
            _context.SaveChanges ();
            return new ReservationResultDTO() { Success = true, Message = "Check-Out işlemi başarıyla tamamlandı." };

        }

        public async Task<bool> CreateReservationAsync(ReservationCreateDTO dto)
        {
            Guest guest;


            if (dto.GuestId.HasValue && dto.GuestId.Value>0)
            {
                guest = await _context.Guests.FindAsync(dto.GuestId.Value);
                if (guest == null) return false;
            }
            else
            {
                if (string.IsNullOrWhiteSpace(dto.GuestFirstName) || 
                    string.IsNullOrWhiteSpace(dto.GuestLastName)  || 
                    string.IsNullOrWhiteSpace(dto.GuestNationalId))
                {
                    return false;
                }

                guest = await _context.Guests.FirstOrDefaultAsync(g => g.NationalId == dto.GuestNationalId);

                if (guest == null)
                {


                    guest = new Guest
                    {
                        FirstName = dto.GuestFirstName,
                        LastName = dto.GuestLastName,
                        NationalId = dto.GuestNationalId,
                        PhoneNumber = dto.GuestPhone,
                        Email = dto.GuestEmail
                    };

                    _context.Guests.Add(guest);
                    await _context.SaveChangesAsync();
                }
            }

            int days = (dto.EndDate - dto.StartDate).Days;
            if (days <=0) return false;

            decimal daily = dto.DailyPrice ?? dto.TotalPrice.Value / days;

            decimal total = dto.TotalPrice ?? daily * days;



            var reservation = new Reservation
            {
                GuestId = guest.Id,
                RoomId = dto.RoomId,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                DailyPrice = daily,
                TotalPrice = total,
                IsCheckedIn = false,
                IsCheckedOut = false

            };

            _context.Reservations.Add(reservation);
            return await _context.SaveChangesAsync() > 0;
        }

        

        public List<RoomCalendarDTO> GetCalendarDataByUserId(int userId)
        {
            var rooms = _context.Rooms
                .Where(r => r.UserId == userId)
                .Include(r => r.RoomType)
                .Include(r => r.Reservations)
                
                     .ThenInclude(res => res.Guest)
                     .ToList();


            var result = rooms.Select(r => new RoomCalendarDTO
            {
                RoomId = r.Id,
                RoomNumber = r.RoomNumber,
                RoomType = r.RoomType.Name,
                Reservations = r.Reservations.Select(res => new CalendarReservationDTO
                {
                    Id = res.Id,
                    Start = res.StartDate,
                    End = res.EndDate,
                    Guest = res.Guest.FirstName + " " + res.Guest.LastName,
                    IsCheckedOut = res.IsCheckedOut,
                    IsCheckedIn = res.IsCheckedIn
                }).ToList()
            }).ToList();

            return result;
        }

        public async Task<ReservationDetailDTO> GetReservationDetailAsync(int reservationId)
        {
            var res = await _context.Reservations
        .Include(r => r.Room)
        .ThenInclude(room => room.RoomType)
        .Include(r => r.Guest)
        .FirstOrDefaultAsync(r => r.Id == reservationId);

            if (res == null)
                return null;

            var days = (res.EndDate - res.StartDate).Days;

            // Ödemeleri çek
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

            // Toplam ve günlük fiyat hesaplaması
            var totalPrice = res.TotalPrice > 0 ? res.TotalPrice : res.DailyPrice * days;
            var dailyPrice = res.DailyPrice > 0 ? res.DailyPrice : (days > 0 ? res.TotalPrice / days : 0);

            var balance = totalPrice - payments.Sum(p => p.Amount);

            return new ReservationDetailDTO
            {
                Id = res.Id,
                GuestName = res.Guest.FirstName + " " + res.Guest.LastName,
                RoomNumber = res.Room.RoomNumber,
                RoomType = res.Room.RoomType.Name,
                CheckIn = res.StartDate,
                CheckOut = res.EndDate,
                TotalPrice = totalPrice,
                DailyPrice = dailyPrice,
                IsCheckedIn = res.IsCheckedIn,
                IsCheckedOut = res.IsCheckedOut,
                Payments = payments,
                Balance = balance
            };
        }

        public ReservationOverviewViewModel GetReservationOverview(ReservationFilterDTO filter)
        {
            var today = DateTime.Today;

            var query = _context.Reservations
                  .Include(r => r.Guest)
                   .Include(r => r.Payments)
                   .Include(r => r.Room)
                   .AsQueryable();

            if (filter.UserId > 0)
            {
                query = query.Where(r => r.Room.UserId == filter.UserId);
            }

            // Filtreleme
            if (!string.IsNullOrEmpty(filter.GuestName))
            {
                query = query.Where(r => (r.Guest.FirstName + " " + r.Guest.LastName).Contains(filter.GuestName));
            }
            if (filter.StartDateFrom.HasValue)
                query = query.Where(r => r.StartDate >= filter.StartDateFrom);

            if (filter.StartDateTo.HasValue)
                query = query.Where(r => r.StartDate <= filter.StartDateTo);

            if (filter.EndDateFrom.HasValue)
                query = query.Where(r => r.EndDate >= filter.EndDateFrom);

            if (filter.EndDateTo.HasValue)
                query = query.Where(r => r.EndDate <= filter.EndDateTo);

            if (filter.CreatedDateFrom.HasValue)
                query = query.Where(r => r.CreatedDate >= filter.CreatedDateFrom);

            if (filter.CreatedDateTo.HasValue)
                query = query.Where(r => r.CreatedDate <= filter.CreatedDateTo);

            if (!string.IsNullOrEmpty(filter.Status))
            {
                query = query.Where(r => GetStatus(r) == filter.Status);
            }

            var list = query.ToList();

            var allDtos = list.Select(r => new ReservationListDTO
            {
                Id = r.Id,
                GuestFullName = r.Guest.FirstName + " " + r.Guest.LastName,
                StartDate = r.StartDate,
                EndDate = r.EndDate,
                TotalPrice = r.TotalPrice,
                PaidAmount = r.Payments?.Sum(p => p.Amount) ?? 0,
                Status = GetStatus(r)
            }).ToList();

            return new ReservationOverviewViewModel
            {
                AllReservations = allDtos,
                TodayNewReservations = allDtos.Where(r => r.StartDate.Date == today && r.Status == "Rezervasyon").ToList(),
                TodayCheckIns = allDtos.Where(r => r.StartDate.Date == today).ToList(),
                TodayCheckOuts = allDtos.Where(r => r.EndDate.Date == today).ToList(),
                CurrentlyStaying = allDtos.Where(r => r.Status == "Giriş Yapıldı").ToList(),
                CancelledReservations = allDtos.Where(r => r.Status == "İptal Edildi").ToList(),
                Filters = filter
            };
        }

        private string GetStatus(Reservation r)
        {
            if (r.IsCancelled) return "İptal Edildi";
            if (r.IsCheckedIn && r.IsCheckedOut) return "Çıkış Yapıldı";
            if (r.IsCheckedIn && !r.IsCheckedOut) return "Giriş Yapıldı";
            return "Rezervasyon";
        }

        public List<UserReservationDTO> GetReservationsByUserId(int userId)
        {
            return _context.Reservations
            .Include(r => r.Guest)
            .Include(r => r.Room)
            .ThenInclude(room => room.RoomType)
            .Where(r => r.Room.UserId == userId)
            .Select(r => new UserReservationDTO
          {
            RoomNumber = r.Room.RoomNumber,
            RoomType = r.Room.RoomType.Name,
            GuestFullName = r.Guest.FirstName + " " + r.Guest.LastName,
            StartDate = r.StartDate,
            EndDate = r.EndDate,
            TotalPrice = r.TotalPrice
          })
           .ToList();
        }

        public async Task<bool> UpdateReservationAsync(ReservationUpdateDTO dto)
        {
            var reservation = await _context.Reservations.FindAsync(dto.ReservationId);

            if (reservation == null)
                return false;

            int duration = (reservation.EndDate - reservation.StartDate).Days;

            reservation.RoomId = dto.NewRoomId;
            reservation.StartDate = dto.NewStartDate;
            reservation.EndDate = dto.NewStartDate.AddDays(duration);

            _context.Reservations.Update(reservation);
            await _context.SaveChangesAsync();
            return true;
        }

        public bool HasReservationConflict(ReservationConflictDTO dto)
        {
            return _context.Reservations.Any(r =>
          r.RoomId == dto.RoomId &&
          !r.IsCancelled &&
           r.Id != (dto.ExcludeReservationId ?? 0) &&
        (
            (dto.StartDate >= r.StartDate && dto.StartDate < r.EndDate) || // yeni başlangıç eski aralığa denk
            (dto.EndDate > r.StartDate && dto.EndDate <= r.EndDate) ||     // yeni bitiş eski aralığa denk
            (dto.StartDate <= r.StartDate && dto.EndDate >= r.EndDate)     // tamamen kapsıyor
        )
             );
        }
    }
}
