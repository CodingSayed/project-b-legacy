using System;
using ConsoleApp2.Core.Helpers;

namespace ConsoleApp2.Core.Logic
{
    public class Registration
    {
        public Registration()
        {

        }

        public int GetAge()
        {
            Console.Write("Leeftijd: ");
            string ageInput = Console.ReadLine();
            while (!CheckInput.CheckIntInput(ageInput))
            {
                ClearLineRegister();
                Console.Write("Leeftijd: ");
                ageInput = Console.ReadLine();
            }
            int age = int.Parse(ageInput);
            return age;
        }
       
        private void ClearLineRegister()
        {
            Console.SetCursorPosition(0, Console.CursorTop - 1);
            Console.Write(new string(' ', Console.WindowWidth));
            Console.SetCursorPosition(0, Console.CursorTop);
        }    
    }
}
