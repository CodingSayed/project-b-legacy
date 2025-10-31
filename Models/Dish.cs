using Newtonsoft.Json;

namespace ConsoleApp2.Models
{
    public class Dish
    {
        [JsonProperty("Id")]
        public int Id { get; set; }

        [JsonProperty("Category")]
        public string Category { get; set; }

        [JsonProperty("Type")]
        public string Type { get; set; }

        [JsonProperty("Name")]
        public string Name { get; set; }

        [JsonProperty("Price")]
        public double Price { get; set; }
    }

}
