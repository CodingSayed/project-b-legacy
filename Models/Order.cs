using System.Collections.Generic;

namespace ConsoleApp2.Models
{
    public class Order
    {
        public int Id { get; set; }

        public string Emailaddress { get; set; }

        public List<string> Dishes { get; set; }

        public double TotalPrice { get; set; }

        public bool Delivered { get; set; }

        public bool Ready { get; set; }

        public bool PaymentReceived { get; set; }
    }
}
