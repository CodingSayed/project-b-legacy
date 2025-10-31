using System;
using ConsoleApp2.Core.Logic;

namespace ConsoleApp2.Core.Helpers
{
    public class Navigate
    {
        private readonly Start _start;
        private readonly Login _login;

        public Navigate(Start start)
        {
            _start = start;
            _login = Login.Instance;
        }

        public void NavigateUserDashboard(string userName)
        {
            Console.Write("[Y] Terug naar startscherm\n[X] Applicatie sluiten\n");
            string tempInput = Console.ReadLine().ToLower();
            Console.Clear();
            if (tempInput == "y")
            {
                _start.UserDashboard(_login.GetUserName());
            }
            else if (tempInput == "x")
            {
                Console.WriteLine("Goodbye, have a nice day");
            }
            else
            {
                Console.WriteLine("Onjuiste invoer");
                Console.ReadKey();
                NavigateUserDashboard(userName);
            }
        }

        public void NavigateDashboard()
        {
            Console.Write("Wat wilt u doen:\n[Y] Terug naar startscherm\n[X] Applicatie sluiten\n");
            string tempInput = Console.ReadLine().ToLower();
           
            if (tempInput == "y")
            {
                _start.Dashboard();
            }
            else if (tempInput == "x")
            {
                Console.Clear();
                Console.WriteLine("Goodbye, have a nice day");
            }
            else
            {
                Console.WriteLine("Onjuiste invoer");
                ClearLineNavigate();
                NavigateDashboard();
            }
        }

        public void CheckNavigateFlow()
        {
            if (_login.GetUserName() == null)
            {
                NavigateDashboard();
            }
            else
            {
                NavigateUserDashboard(_login.GetUserName());
            }
        }

        private void ClearLineNavigate()
        {
            Console.SetCursorPosition(0, Console.CursorTop);
            Console.Write(new string(' ', Console.WindowWidth));
            Console.SetCursorPosition(0, Console.CursorTop - 5);
        }
    }
}
