using System;
using ConsoleApp2.Core.Logic;

namespace ConsoleApp2.UI
{
    public class BillManagerUI
    {
        private readonly BillManager _billManager;

        public BillManagerUI(Start start)
        {
            _billManager = new BillManager(start);
        }

        public void BillManagerFlow()
        {
            StartOrder();
        }

        public void StartOrder()
        {
            Console.WriteLine("Kies uit een van de opties:\n");
            Console.WriteLine("[1] Bestelling klaar in keuken\n[2] Bestelling serveren");
            ManageOrder();
        }

        public void ManageOrder()
        {
            ConsoleKeyInfo input = Console.ReadKey();
            Console.Clear();

            switch (input.Key)
            {
                case ConsoleKey.D1:
                    _billManager.ManageOrderKitchen();
                    break;
                case ConsoleKey.D2:
                    _billManager.ManageOrderDelivery();
                    break;
                default:
                    ManageOrder();
                    break;
            }
        }
    }
}
