
using MovieTicketBookingSystem.Interfaces;

namespace MovieTicketBookingSystem
{
    public abstract class Ticket: IPrint,IBooking,ICloneable
    {
        private string _movieName = string.Empty;
        private decimal _price;
        public int TicketId { get; }
        public decimal PriceAfterTax { get { return _price + (_price * 0.14m); } }

        private static int _totalTickets = 0;
        public string MovieName
        {
            get { return _movieName; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                    _movieName = value;
            }
        }

        public decimal Price
        {
            get { return _price; }
            set
            {
                if (value > 0)
                {
                    _price = value;
                }
            }
        }
        public Ticket(string movieName, decimal price)
        {
            if (price > 0)
            {
                TicketId = ++_totalTickets;
                MovieName = movieName;
                _price = price;
            }
        }
        public bool IsBooked { get; private set; }

        public bool Book()
        {
            if (IsBooked) return false;

            IsBooked = true;
            return true;
        }

        public bool Cancel()
        {
            if (!IsBooked) return false;

            IsBooked = false;
            return true;
        }
        public virtual void Print()
        {
            Console.WriteLine(
                $"Ticket #{TicketId} | {MovieName} | Price: {Price} | After Tax: {PriceAfterTax:F2} | Status: {(IsBooked ? "Booked" : "Available")}");
        }

        public abstract object Clone();

    }
}
