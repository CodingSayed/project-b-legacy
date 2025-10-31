using ConsoleApp2.Models;
using System;
using System.Collections.Generic;
using ConsoleApp2.Core.Repositories;

namespace ConsoleApp2.Core.Logic
{
    public class OrderLogic
    {
        private readonly Login _login;
        private readonly OrderRepository _orderRepository;
        private readonly TableRepository _tableRepository;
        private readonly DishRepository _dishRepository;

        public OrderLogic()
        {
            _login = Login.Instance;
            _orderRepository = new OrderRepository();
            _tableRepository = new TableRepository();
            _dishRepository = new DishRepository();
        }

        public void SelectionOne(string info, string select)
        {
            string type;
            ConsoleKeyInfo userInput = Console.ReadKey();
            Console.Clear();

            switch (userInput.Key)
            {
                case ConsoleKey.D1:
                    type = "vis";
                    CheckDishType(type);
                    break;
                case ConsoleKey.D2:
                    type = "vlees";
                    CheckDishType(type);
                    break;
                case ConsoleKey.D3:
                    type = "vegetarisch";
                    CheckDishType(type);
                    break;
                default:
                    Console.WriteLine($"{info}{select}");
                    SelectionOne(info, select);
                    break;
            }
        }

        public void CheckDishType(string type)
        {
            string dishOne;
            string dishTwo;
            string dishThree;

            if (type == "vis")
            {
                dishOne = "[1] Tonijn";
                dishTwo = "[2] Makreel";
                dishThree = "[3] Zalm";
                GetStrings(type, dishOne, dishTwo, dishThree);
            }
            else if (type == "vlees")
            {
                dishOne = "[1] Kip";
                dishTwo = "[2] Rund";
                dishThree = "";
                GetStrings(type, dishOne, dishTwo, dishThree);
            }
            else if (type == "vegetarisch")
            {
                dishOne = "[1] Tofu";
                dishTwo = "[2] Tempeh";
                dishThree = "[3] Soja";
                GetStrings(type, dishOne, dishTwo, dishThree);
            }
        }

        public void GetStrings(string type, string dishOne, string dishTwo, string dishThree)
        {
            string info = $"Selecteer een {type}dishes:\n";
            string select = $"{dishOne}\n{dishTwo}\n{dishThree}";
            Console.WriteLine($"{info}{select}");
            UpdateStrings(type, dishOne, dishTwo, dishThree, info, select);
        }

        public void UpdateStrings(string type, string dishOne, string dishTwo, string dishThree, string info, string select)
        {
            dishOne = dishOne.Remove(0, 4);
            dishTwo = dishTwo.Remove(0, 4);
            if (dishThree != String.Empty)
            {
                dishThree = dishThree.Remove(0, 4);
            }
            SelectionTwo(type, dishOne, dishTwo, dishThree, info, select);
        }

        public void SelectionTwo(string type, string dishOne, string dishTwo, string dishThree, string info, string select)
        {
            string category;
            ConsoleKeyInfo userInput = Console.ReadKey();
            switch (userInput.Key)
            {
                case ConsoleKey.D1:
                    category = dishOne;
                    DisplayDishes(category);
                    break;
                case ConsoleKey.D2:
                    category = dishTwo;
                    DisplayDishes(category);
                    break;
                case ConsoleKey.D3:
                    category = dishThree;
                    DisplayDishes(category);
                    break;
                default:
                    Console.WriteLine($"{info}{select}");
                    SelectionTwo(type, dishOne, dishTwo, dishThree, info, select);
                    break;
            }
        }

        public void DisplayDishes(string category)
        {
            int count = 0;
            List<string> dishNameList = new List<string>();
            List<double> dishPriceList = new List<double>();

            var x = _dishRepository.FilterDish(category);
            Console.Clear();
            Console.WriteLine("Kies uit een van deze gerechten: ");

            foreach (var item in x)
            {
                count++;
                Console.WriteLine($"[{count}] {item.Name} | {item.Price}\n");

                dishNameList.Add(item.Name);
                dishPriceList.Add(item.Price);
            }
            SetLists(dishNameList, dishPriceList);
        }

        public void SetLists(List<string> dishNameList, List<double> dishPriceList)
        {
            string dishName;
            double dishPrice;

            ConsoleKeyInfo userInput = Console.ReadKey();
            switch (userInput.Key)
            {
                case ConsoleKey.D1:
                    dishName = dishNameList[0];
                    dishPrice = dishPriceList[0];
                    AddDishToJson(dishName, dishPrice);
                    break;
                case ConsoleKey.D2:
                    dishName = dishNameList[1];
                    dishPrice = dishPriceList[1];
                    AddDishToJson(dishName, dishPrice);
                    break;
                case ConsoleKey.D3:
                    dishName = dishNameList[2];
                    dishPrice = dishPriceList[2];
                    AddDishToJson(dishName, dishPrice);
                    break;
                default:
                    SetLists(dishNameList, dishPriceList);
                    break;
            }
        }

        public void AddDishToJson(string dishName, double dishPrice)
        {
            var orderList = _orderRepository.OrderFileReader();
            List<string> emailList = new List<string>();
            List<string> dishesToUpdate = new List<string>();

            foreach (Order order in orderList)
            {
                emailList.Add(order.Emailaddress);
            }

            if (emailList.Contains(_login.GetEmailAddress()))
            {
                var order = _orderRepository.GetOrder(_login.GetEmailAddress());
                foreach (var dish in order.Dishes)
                {
                    dishesToUpdate.Add(dish);

                }
                dishesToUpdate.Add(dishName);
                _orderRepository.UpdateOrder(order.Id, order.Emailaddress, dishesToUpdate, dishPrice);
                _tableRepository.UpdateTable(order.Emailaddress, dishesToUpdate, false);
            }
            else
            {
                _orderRepository.CreateOrder(_login.GetEmailAddress(), new List<string>() { dishName }, false, dishPrice);
                _tableRepository.UpdateTable(_login.GetEmailAddress(), dishesToUpdate, false);
            }
        }

        public void GetShoppingList()
        {
            Console.Clear();
            var orderList = _orderRepository.OrderFileReader();
            int count = 0;
            double totalPrice = 0;

            foreach (Order order in orderList)
            {
                if (order.Emailaddress == _login.GetEmailAddress())
                {
                    foreach (var dish in order.Dishes)
                    {
                        count++;
                        totalPrice = order.TotalPrice;
                        Console.WriteLine($"{count}. {dish}");
                    }
                    Console.WriteLine($"\nTe betalen: ${totalPrice}");
                }
            }
            Console.WriteLine("\n");
            Console.ReadKey();
        }
    }
}


