using System;
using ConsoleApp2.Core.Logic;

namespace ConsoleApp2.UI
{
    public class LoginUI
    {
        public readonly Login _login;
        public readonly Start _start;

        public LoginUI(Start start)
        {
            _login = Login.Instance;
            _start = start;
        }

        public void LoginFlow()
        {
            if (LoginInput())
            {
                _start.UserDashboard(_login.GetUserName());
            }
        }

        public bool LoginInput()
        {
            bool succesfull = false;
            while (!succesfull)
            {
                Console.WriteLine("Welkom bij het inloggen\n\n");
                Console.WriteLine($"Emailadres: ");

                string emailAddress = Console.ReadLine();

                Console.WriteLine("\n");
                Console.WriteLine($"Wachtwoord: ");

                string password = Console.ReadLine();

                if (_login.CheckLogin(emailAddress, password))
                {
                    return true;
                }
                else
                {
                    Console.WriteLine("\nHet emailadres of wachtwoord is onjuist.");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
            return false;
        }      
    }
}
