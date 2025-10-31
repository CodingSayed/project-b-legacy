using ConsoleApp2.Core.Helpers;
using ConsoleApp2.Models;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleApp2.Core.Repositories
{
    public class DishRepository
    {
        public List<Dish> GetDishes()
        {
            return JsonConvert.DeserializeObject<List<Dish>>(JsonHelper.GetJsonString("dishes"));
        }

        public List<Dish> FilterDish(string keyWord)
        {
            var dishes = GetDishes();
            return dishes.Where(x => x.Type.Contains(keyWord)).Select(x => x).ToList();
        }
    }
}
