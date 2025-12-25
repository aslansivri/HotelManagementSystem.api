using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HotelManagementSystem.Core.Concrete;
using HotelManagementSystem.DTO.DTOs;

namespace HotelManagementSystem.DAL.Abstract
{
    public interface IGuestRepository
    {
        List<GuestDTO> GetGuestsByUserId(int userId);

        GuestDTO AddGuest(GuestAddDTO dto, int userId);
    }
}
