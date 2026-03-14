using MovieTicketBookingSystem.Interfaces;
using System;
using System.Buffers;
using System.Collections.Generic;
using System.Text;

namespace MovieTicketBookingSystem
{
    public static class BookingHelper
    {
        public static void PrintAll(IPrint[] items)
        {
            foreach (var item in items)
            {
                item?.Print();
            }
        }
    }
}
