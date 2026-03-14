using MovieTicketBookingSystem;
using MovieTicketBookingSystem.Interfaces;
using System.Buffers;

namespace OOP_Assignment05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region part 1
            #region Q.1
            /*
             interface:- a contract that a class must follow. It specifies what a class can do, not how it does it.
             i use interface when i want to make multiple inheritance.
             to Enable multiple inheritance & polymorphism without inheritance,Remove tight coupling between classes.
             */
            #endregion
            #region Q.2
            /*
             a)
            Both interfaces have a method called Greet() with same signature , it execute one of them.
            b)
             solve it with Explicit Interface Implementation
            class Translator : IEnglishSpeaker, IArabicSpeaker
            {
                void IEnglishSpeaker.Greet()
                {
                    Console.WriteLine("Hello");
                }
            
                void IArabicSpeaker.Greet()
                {
                    Console.WriteLine("Ahlan");
                }
            }
            c) 
            no i can't , Explicit members are hidden from the class reference. You must cast to the interface first.
            Translator translator = new Translator();
            ((IEnglishSpeaker)translator).Greet(); 
            ((IArabicSpeaker)translator).Greet(); 
             */
            #endregion
            #region Q.3
            /*
            shallow copy:-
            copies the object but copies references for reference-type fields.
            object is immutable, no nested reference state, performance is critical.
            Two objects, same inner references, Changing inner object affects both copies.

            deep copy:-
            copies the object and all nested objects, creating fully independent duplicates.
            objects must be isolated, modifications should not affect original.
             */
            #endregion
            #region Q.4
            /*
             Dev - Testing
             QA - Testing
             because MemberwiseClone() creates a shallow copy,
             department in mutable so changing e2 name aaffects a1,
             changing Title does not affect e1 because string is immutable—assigning a new value creates a new string object instead of modifying the existing one.
             */
            #endregion
            #endregion

            #region part 2

            var original = new VIPTicket("Avengers", 200, true);
            original.Book();
            var copy = (VIPTicket)original.Clone();
            copy.MovieName = "Batman";
            copy.LoungeAccess = false;
            copy.Cancel();
            Console.WriteLine("Original:");
            original.Print();
            Console.WriteLine("Copy:");
            copy.Print();


           
            var cinema = new Cinema("Downtown");
            Console.WriteLine("=== Cinema Opened ===");
            cinema.OpenCinema();
            Console.WriteLine();
            var standard = new StandardTicket("Inception", 80, "A5");
            var vip = new VIPTicket("Avengers", 200, true);
            var imax = new IMAXTicket("Dune", 130, true);
            standard.Book();
            vip.Book();
            imax.Book();
            cinema.AddTicket(standard);
            cinema.AddTicket(vip);
            cinema.AddTicket(imax);
            Console.WriteLine("--- All Tickets ---");
            cinema.PrintAllTickets();
            Console.WriteLine();
            Console.WriteLine("--- Clone Test ---");
            var vipClone = (VIPTicket)vip.Clone();
            vipClone.MovieName = "Interstellar";
            Console.Write("Original : ");
            vip.Print();
            Console.Write("Clone    : ");
            vipClone.Print();
            Console.WriteLine();
            standard.Cancel();
            Console.WriteLine("--- After Cancellation ---");
            standard.Print();
            Console.WriteLine();
            Console.WriteLine("--- BookingHelper.PrintAll ---");
            IPrint[] arr ={standard,vip,imax};
            BookingHelper.PrintAll(arr);
            Console.WriteLine();
            Console.WriteLine("=== Cinema Closed ===");
            cinema.CloseCinema();
            #endregion
        }
    }
}
