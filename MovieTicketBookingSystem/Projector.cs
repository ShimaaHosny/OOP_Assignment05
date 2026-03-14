using System;
using System.Collections.Generic;
using System.Text;

namespace MovieTicketBookingSystem
{
    public class Projector
    {
        public bool IsStart { get; set; }
        public void Start()
        {
            IsStart = true;
            Console.WriteLine("Projector Started");
        }
        public void Stop()
        {
            IsStart = false;
            Console.WriteLine("Projector Stopped..");
        }
    }
}
