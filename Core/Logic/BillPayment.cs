using ConsoleApp2.Core.Repositories;
using ConsoleApp2.Core.Helpers;
using System;

namespace ConsoleApp2.Core.Logic
{
    public class BillPayment
    {
        private readonly Start _start;
        private readonly Navigate navigate;
        private readonly Login _login;
        private readonly OrderRepository _orderRepository;
        private readonly AccountRepository _accountRepository;

        public BillPayment(Start start)
        {
            navigate = new Navigate(start);
            _start = start;
            _login = Login.Instance;
            _orderRepository = new OrderRepository();
            _accountRepository = new AccountRepository();
        }

        public void CheckIfPaymentIsFalse()
        {
            var orders = _orderRepository.OrderFileReader();
            foreach (var order in orders)
            {
                if (order.Emailaddress == _login.GetEmailAddress())
                {
                    if (order.PaymentReceived == false)
                    {
                        CheckIfReady();
                    }
                    else if (order.PaymentReceived == true)
                    {
                        Console.WriteLine("Er is geen openstaande rekening...\n\n");
                        Console.ReadKey();
                        Console.Clear();
                        _start.UserDashboard(_login.GetUserName());
                    }
                }
            }
        }

        public void CheckIfReady()
        {
            var orders = _orderRepository.OrderFileReader();
            foreach (var order in orders)
            {
                if (order.Emailaddress == _login.GetEmailAddress())
                {
                    if (order.Ready == true)
                    {
                        CheckIfDelivered();
                    }
                    else if (order.Ready == false)
                    {
                        Console.WriteLine("De bestelling is nog niet klaar in de keuken...\n\n");
                        Console.ReadKey();
                        Console.Clear();
                        _start.UserDashboard(_login.GetUserName());
                    }
                }
            }
        }

        public void CheckIfDelivered()
        {
            var orders = _orderRepository.OrderFileReader();
            var accounts = _accountRepository.AccountFileReader();

            foreach (var account in accounts)
            {
                foreach (var order in orders)
                {
                    if (order.Emailaddress == _login.GetEmailAddress())
                    {
                        if (order.Delivered == true)
                        {
                            ReadOrder();
                        }
                        else if (order.Delivered == false)
                        {
                            Console.WriteLine("De bestelling is nog niet geserveerd...\n\n");
                            Console.ReadKey();
                            Console.Clear();
                            _start.UserDashboard(_login.GetUserName());
                        }
                        else
                        {
                            CheckIfDelivered();
                        }
                    }
                }
            }
        }

        public void ReadOrder()
        {
            var orders = _orderRepository.OrderFileReader();
            var accounts = _accountRepository.AccountFileReader();

            foreach (var account in accounts)
            {
                if (account.Emailaddress == _login.GetEmailAddress())
                {
                    foreach (var order in orders)
                    {
                        if (order.Emailaddress == _login.GetEmailAddress())
                        {
                            if (order.Delivered == true)
                            {
                                Console.WriteLine(  $"Emailadres: {order.Emailaddress}\n\n" +
                                                    $"Gerecht:\n\t   {string.Join("\n\t   ", order.Dishes)}\n\n" +
                                                    $"Te betalen: ${order.TotalPrice}");
                            }
                        }
                    }
                }
            }
            PaymentSelection();
        }

        public void PaymentSelection()
        {
            Console.WriteLine("\nWilt u betalen?");
            Console.WriteLine("[1] Ja, betalen");
            Console.WriteLine("[2] Nee");

            ConsoleKeyInfo key = Console.ReadKey();
            switch (key.Key)
            {
                case ConsoleKey.D1:
                    PaymentConfirmation();
                    break;
                case ConsoleKey.D2:
                    Console.Clear();
                    navigate.NavigateUserDashboard(_login.GetUserName());
                    break;
            }
        }

        public void PaymentConfirmation()
        {
            Console.Clear();
            var orders = _orderRepository.OrderFileReader();
            var accounts = _accountRepository.AccountFileReader();

            Console.WriteLine("Voer uw creditcardgegevens in:");
            string input = Console.ReadLine();

            foreach (var account in accounts)
            {
                foreach (var order in orders)
                {
                    if (order.Emailaddress == _login.GetEmailAddress())
                    {
                        if (input == account.CreditcardInfo)
                        {
                            order.PaymentReceived = true;
                            _orderRepository.OrderFileSave(orders);
                            Console.WriteLine("Betaling voltooid.");
                            Console.ReadKey();
                            Console.Clear();
                            _start.UserDashboard(_login.GetUserName());
                        }
                    }
                }
            }
        }
    }
}
