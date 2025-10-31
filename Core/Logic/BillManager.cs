using Newtonsoft.Json;
using System;
using System.IO;
using ConsoleApp2.Core.Repositories;

namespace ConsoleApp2.Core.Logic
{
    public class BillManager
    {
        private readonly Start _start;
        private readonly Login _login;
        private readonly OrderRepository _orderRepository;
        private readonly AccountRepository _accountRepository;

        public BillManager(Start start)
        {
            _start = start;
            _login = Login.Instance;
            _orderRepository = new OrderRepository();
            _accountRepository = new AccountRepository();
        }

        public void ManageOrderKitchen()
        {
            var orders = _orderRepository.OrderFileReader();
            var accounts = _accountRepository.AccountFileReader();
            string userEmail = _login.GetEmailAddress();

            foreach (var account in accounts)
            {
                foreach (var order in orders)
                {
                    if (order.Emailaddress == userEmail)
                    {
                        Console.WriteLine(  $"Emailadres: {order.Emailaddress}\n\n" +
                                            $"Gerechten:\n\t   {string.Join("\n\t   ", order.Dishes)}\n\n" +
                                            $"Te betalen: ${order.TotalPrice}");

                        Console.WriteLine("\nIs de bestelling klaar om te serveren?");
                        Console.WriteLine("[1] Ja\n[2] Nee");
                        ConsoleKeyInfo input = Console.ReadKey();
                        Console.Clear();

                        switch (input.Key)
                        {
                            case ConsoleKey.D1:
                                order.Ready = true;
                                File.WriteAllText("../../../Json/orders.json", JsonConvert.SerializeObject(orders));
                                _start.UserDashboard(_login.GetUserName());
                                break;
                            case ConsoleKey.D2:
                                _start.UserDashboard(_login.GetUserName());
                                break;
                            default:
                                ManageOrderKitchen();
                                break;
                        }
                    }
                }
            }
        }

        public void ManageOrderDelivery()
        {
            var orders = _orderRepository.OrderFileReader();
            var accounts = _accountRepository.AccountFileReader();
            string userEmail = _login.GetEmailAddress();

            foreach (var account in accounts)
            {
                foreach (var order in orders)
                {
                    if (order.Emailaddress == userEmail)
                    {
                        Console.WriteLine(  $"Emailadres: {order.Emailaddress}\n\n" +
                                            $"Gerechten:\n\t   {string.Join("\n\t   ", order.Dishes)}\n\n" +
                                            $"Te betalen: ${order.TotalPrice}\n\n" +
                                            $"Klaar in keuken?: {order.Ready}");

                        Console.WriteLine("\nIs de bestelling geserveerd aan de gasten?");
                        Console.WriteLine("[1] Ja\n[2] Nee");
                        ConsoleKeyInfo input = Console.ReadKey();
                        Console.Clear();

                        switch (input.Key)
                        {
                            case ConsoleKey.D1:
                                Console.WriteLine("Bestelling is geserveerd");
                                order.Delivered = true;
                                File.WriteAllText("../../../Json/orders.json", JsonConvert.SerializeObject(orders));
                                _start.UserDashboard(_login.GetUserName());
                                break;
                            case ConsoleKey.D2:
                                _start.UserDashboard(_login.GetUserName());
                                break;
                            default:
                                ManageOrderDelivery();
                                break;
                        }
                    }
                }
            }
        }
    }
}
