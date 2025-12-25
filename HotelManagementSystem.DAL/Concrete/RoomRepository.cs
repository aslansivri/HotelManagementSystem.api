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
    public class RoomRepository:IRoomRepository
    {
        public readonly HmsContext _context;

        public RoomRepository(HmsContext context)
        {
            _context = context;
        }

        public List<Room> GetAllRooms()
        {
            return _context.Rooms.Include(r => r.RoomType).ToList();
        }
    }
}
