using System.Collections.Generic;

namespace ConsoleApp2.Models
{
    public class Table
    {
        public int TableId { get; set; }

        public string EmailAddress { get; set; }

        public List<string> Dishes { get; set; }

        public bool Open { get; set; }
    }
}
