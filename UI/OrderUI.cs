using System;
using ConsoleApp2.Core.Logic;

namespace ConsoleApp2.UI
{
    public class OrderUI
    {
        private readonly OrderLogic _orderLogic;
        private readonly Start _start;
        private readonly Login _login;

        public OrderUI(Start start)
        {
            _orderLogic = new OrderLogic();
            _start = start;
            _login = Login.Instance;
        }

        public void OrderFlow()
        {
            StartOrder();
            SelectMoreDishes();
        }

        public void StartOrder()
        {
            string info = "Selecteer een categorie uit de volgende opties:\n";
            string select = "[1] Vis\n[2] Vlees\n[3] Vegetarisch";

            Console.WriteLine($"{info}{select}");
            _orderLogic.SelectionOne(info, select);
        }

        public void SelectMoreDishes()
        {
            Console.Clear();
            Console.WriteLine("Nog een gerecht?\n[1] Ja\n[2] Nee\n[3] Geselecteerde items bekijken");

            ConsoleKeyInfo userInput = Console.ReadKey();
            if (userInput.Key == ConsoleKey.D1)
            {
                Console.Clear();
                OrderFlow();
            }
            if (userInput.Key == ConsoleKey.D2)
            {
                Console.WriteLine();

                _start.UserDashboard(_login.GetUserName());
            }
            if (userInput.Key == ConsoleKey.D3)
            {
                _orderLogic.GetShoppingList();
                SelectMoreDishes();
            }
        }
    }
}


