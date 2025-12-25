using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HotelManagementSystem.Core.Concrete;
using HotelManagementSystem.Core.Contexts;

namespace HotelManagementSystem.DAL.Services
{
    public class SystemDateService
    {
        private readonly HmsContext _context;

        public SystemDateService(HmsContext context)
        {
            _context = context;
        }

        public void InitializeOrValidateSystemDate()
        {
            var now = DateTime.Now.Date;
            var systemDate = _context.SystemDates.FirstOrDefault();

            if (systemDate == null)
            {
                _context.SystemDates.Add(new SystemDate
                {
                    
                    CurrentDate = now
                });

               _context.SaveChanges();

                Console.WriteLine($"[SystemDateService] Sistem tarihi oluşturuldu: {now:dd.MM.yyyyy}");
            }
            else
            {

                if (systemDate.CurrentDate > now)
                {
                    Console.WriteLine($"!! Sistem Tarihi bugünün ilerisinde! ({systemDate.CurrentDate:dd.MM.yyyy})");

                }
                else if ((now -systemDate.CurrentDate).TotalDays >= 1)
                {
                    Console.WriteLine($" Sistem tarihi eski ({systemDate.CurrentDate:dd.MM.yyyy}), gün kapatılmalı.");
                }
                else
                {
                    Console.WriteLine($" Sistem tarihi güncel = {systemDate.CurrentDate:dd.MM.yyyy}");
                }
            }

        }
    }
}
