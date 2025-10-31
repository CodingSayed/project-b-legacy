using System;
using ConsoleApp2.Core.Logic;

namespace ConsoleApp2.UI
{
    public class ReservationUI
    {
        private readonly Reservation _reservation;

        public ReservationUI(Start start)
        {
            _reservation = new Reservation(start);
        }

        public void ReservationFlow()
        {
            GetInput();
        }

        public void GetInput()
        {
            Console.WriteLine("Welkom bij het reserveren.");
            Console.Write("Aantal personen: ");
            string input = Console.ReadLine();
           
            if (_reservation.CheckInput(input))
            {
                int totalTables = _reservation.GetTotalTables(input);
                int availableTables = _reservation.CountAvailableTables();
                CompareInputAndTable(totalTables, availableTables);         
            }
            else
            {
                Console.Clear();
                GetInput();
            }
        }

        public void CompareInputAndTable(int input, int countAvailable)
        {
            if (input > countAvailable)
            {
                NotEnoughTables(input, countAvailable);
                GetInput();
            }
            else
            {
                _reservation.UpdateAvailableTables();
            }
        }

        public void NotEnoughTables(int input, int countAvailable)
        {
            Console.Clear();
            Console.WriteLine("Er zijn niet genoeg tafels.");
            Console.WriteLine($"Totaal tafels nodig: {input}");
            Console.WriteLine($"Totaal tafels beschikbaar {countAvailable}");
            Console.Clear();
            GetInput();
        }
    }
}
