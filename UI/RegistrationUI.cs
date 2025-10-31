using System;
using ConsoleApp2.Core.Repositories;
using ConsoleApp2.Core.Logic;

namespace ConsoleApp2.UI
{
    public class RegistrationUI
    {
        private readonly AccountRepository _accountRepository;
        private readonly Start _start;
        private readonly Registration _registration;

        public RegistrationUI(Start start)
        {
            _start = start;
            _accountRepository = new AccountRepository();
            _registration = new Registration();
        }

        public void RegisterFlow()
        {
            StartRegister();
        }
        public void StartRegister()
        {
            Console.Clear();
            Console.WriteLine("Registreren");
            Console.WriteLine("Vul de gegevens in om te registreren:\n\n");
            GetInput();
        }

        public void GetInput()
        {          
            Console.Write($"Voornaam en achternaam: ");
            string name = Console.ReadLine();
            Console.WriteLine("\n");

            int age = _registration.GetAge();
            Console.WriteLine("\n");

            Console.Write("Emailadres: ");
            string email = Console.ReadLine();
            Console.WriteLine("\n");

            Console.Write("Wachtwoord: ");
            string pass = Console.ReadLine();
            Console.WriteLine("\n");

            Console.Write("Creditcardnummer: ");
            string credit = Console.ReadLine();
            Console.WriteLine("\n");

            Console.Clear();
            _accountRepository.CreateAccount(name, age, email, credit, pass);

            Console.ReadKey();
            _start.UserDashboard(name);
        }
    }
}
