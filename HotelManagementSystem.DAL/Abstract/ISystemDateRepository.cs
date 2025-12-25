using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HotelManagementSystem.Core.Concrete;

namespace HotelManagementSystem.DAL.Abstract
{
    public interface ISystemDateRepository
    {
        DateTime GetCurrentSystemDate();

        bool ShouldCloseDay();

        List<Reservation> GetPendingEndOfDayReservations();

        bool CloseDayIfPossible();
    }
}
