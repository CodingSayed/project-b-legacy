using ConsoleApp2.Core.Helpers;
using ConsoleApp2.Models;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace ConsoleApp2.Core.Repositories
{
    public class OrderRepository
    {
        private readonly Dictionary<string, Order> _orderDictionary;
        private readonly List<Order> _orderList;

        public OrderRepository()
        {
            _orderDictionary = new Dictionary<string, Order>();
            _orderList = OrderFileReader();
            Initialize();
        }

        public List<Order> OrderFileReader()
        {
            string json = JsonHelper.GetJsonString("orders");
            return JsonConvert.DeserializeObject<List<Order>>(json) ?? new List<Order>();
        }

        public void OrderFileSave(List<Order> orders)
        {
            string json = JsonConvert.SerializeObject(orders);
            JsonHelper.WriteJsonFile("orders", json);
        }

        public Order GetOrder(string email)
        {
            if (_orderDictionary[email] != null)
            {
                return _orderDictionary[email];
            }
            return null;
        }

        public void CreateOrder(string email, List<string> dishes, bool available, double dishPrice)
        {
            var order = new Order()
            {
                Id = CreateOrderId(),
                Emailaddress = email,
                Dishes = dishes,
                TotalPrice = dishPrice
            };

            _orderList.Add(order);
            OrderFileSave(_orderList);
            _orderDictionary.Add(order.Emailaddress, order);
        }

        public void UpdateOrder(int orderId, string email, List<string> dishes, double totalPrice)
        {
            var index = _orderList.FindIndex(x => x.Id == orderId );
            if (index != -1)
            {
                var order = _orderList[index];
                order.Emailaddress = email;
                order.Dishes = dishes;
                order.TotalPrice += totalPrice;

                _orderList[index] = order;
                OrderFileSave(_orderList);
            }
        }

        private void Initialize()
        {
            foreach (var order in _orderList)
            {
                _orderDictionary.Add(order.Emailaddress, order);
            }
        }

        private int CreateOrderId()
        {
            int NewID = 0;
            foreach (var order in _orderList)
            {
                if (order.Id > NewID)
                {
                    NewID = order.Id;
                }
            }
            NewID = NewID + 1;
            return NewID;
        }
    }
}
