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
    public class UserRepository : IUserRepository
    {
        private readonly HmsContext _context;

        public UserRepository(HmsContext context)
        {
            _context = context;
        }

        public List<UserRoomDTO> GetUserRooms(int userId)
        {
            return _context.Rooms
                .Where(r => r.UserId == userId)
                .Include(r => r.RoomType)
                .Select(r => new UserRoomDTO
                {
                    RoomNumber = r.RoomNumber,
                    RoomTypeName = r.RoomType.Name
                })
                .ToList();
        }



        public UserLoginDTO ValidateUser(string email, string password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == email && u.Password == password);
            if (user == null) return null;

            return new UserLoginDTO
            {
                Id = user.Id,
                FullName = user.Name
            };
        }

    }
} 

