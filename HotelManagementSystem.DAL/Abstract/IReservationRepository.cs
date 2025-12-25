using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HotelManagementSystem.DTO.DTOs;

namespace HotelManagementSystem.DAL.Abstract
{
    public interface IReservationRepository
    {
        List<UserReservationDTO> GetReservationsByUserId(int userId);

        Task<bool> CreateReservationAsync(ReservationCreateDTO dto);

        List<RoomCalendarDTO> GetCalendarDataByUserId(int userId);

        ReservationResultDTO CheckOut(int reservationId);

        ReservationResultDTO CheckIn(int reservationId);

        ReservationResultDTO CancelReservation(ReservationCancelDTO dto);

        Task<bool> UpdateReservationAsync(ReservationUpdateDTO dto);

        Task<ReservationDetailDTO> GetReservationDetailAsync(int reservationId);

        ReservationOverviewViewModel GetReservationOverview(ReservationFilterDTO filter);

        bool HasReservationConflict(ReservationConflictDTO dto);


    }
}
