using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HotelManagementSystem.Core.Concrete;
using HotelManagementSystem.Core.Contexts;
using HotelManagementSystem.DAL.Abstract;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.DAL.Concrete
{
    public class SystemDateRepository : ISystemDateRepository
    {
        private readonly HmsContext _context;

        public SystemDateRepository(HmsContext context)
        {
            _context = context;
        }

        public bool CloseDayIfPossible()
        {
            var pending = GetPendingEndOfDayReservations();

            if (pending.Any())
                return false;

            var systemDate= _context.SystemDates.First();
            systemDate.CurrentDate = DateTime.Now.Date;
            _context.SystemDates.Update(systemDate);
            _context.SaveChanges();
            return true;
        }

        public DateTime GetCurrentSystemDate()
        {
            return _context.SystemDates.First().CurrentDate;
        }

        public List<Reservation> GetPendingEndOfDayReservations()
        {
            var today = GetCurrentSystemDate();

            return _context.Reservations
                .Include(r => r.Room)
                .Include(r => r.Guest)
                .Where(r =>
                (r.StartDate.Date == today && !r.IsCheckedIn) ||
                (r.EndDate.Date == today && !r.IsCheckedOut))
                .ToList();
        }

        public bool ShouldCloseDay()
        {
            var systemDate = GetCurrentSystemDate();

            var now = DateTime.Now.Date;
            return now > systemDate;
        }
    }
}
