using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HotelManagementSystem.Core.Concrete;
using HotelManagementSystem.Core.Contexts;
using HotelManagementSystem.DAL.Abstract;
using HotelManagementSystem.DTO.DTOs;

namespace HotelManagementSystem.DAL.Concrete
{
    public class GuestRepository:IGuestRepository
    {
        private readonly HmsContext _context;

        public GuestRepository(HmsContext context)
        {
            _context = context;
        }

        public List<GuestDTO> GetGuestsByUserId(int userId)
        {
            return _context.Guests
                .Where(g => g.UserId == userId)
                .Select(g => new GuestDTO
                {
                    Id = g.Id,
                    FirstName = g.FirstName,
                    LastName = g.LastName,
                    NationalId = g.NationalId,
                    Phone = g.PhoneNumber,
                    Email = g.Email
                })
                .ToList();
        }

        public GuestDTO AddGuest(GuestAddDTO dto, int userId)
        {
            var guest = new Guest
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                NationalId = dto.NationalId,
                PhoneNumber = dto.Phone,
                Email = dto.Email,
                UserId = userId
            };

            _context.Guests.Add(guest);
            _context.SaveChanges();

            return new GuestDTO { Id = guest.Id, FirstName = guest.FirstName, LastName = guest.LastName };
        }

       
    }
}
