using MovieTicketBookingSystem.Interfaces;
using System.Buffers;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;

namespace MovieTicketBookingSystem
{
    public class Cinema
    {
        public string CinemaName { get; set; } = string.Empty;

        private IPrint[] _tickets = new IPrint[20];
        private Projector _projector = new();
        public Cinema(string cinemaName)
        {
            CinemaName= cinemaName;
        }

        public void AddTicket(Ticket ticket)
        {
            for (int i = 0; i < _tickets.Length; i++)
            {
                if (_tickets[i] == null)
                {
                    _tickets[i] = ticket;
                    return;
                }

            }
        }
        public void PrintAllTickets()
        {
            foreach (var ticket in _tickets)
            {
                if (ticket != null)
                    ticket.Print();
            }
        }

        public static void ProcessTicket(IPrint ticket)
        {
            if (ticket == null)
                throw new ArgumentNullException(nameof(ticket));

            ticket.Print();
        }

        public void OpenCinema()
        {
            _projector.Start();
        }
        public void CloseCinema()
        {
            _projector.Stop();
        }
    }
}
