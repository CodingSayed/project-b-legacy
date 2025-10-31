using System;
using System.Linq;
using ConsoleApp2.Core.Repositories;

namespace ConsoleApp2.Core.Logic
{
    public class Menu
    {
        private readonly DishRepository _dishRepository;

        public Menu()
        {
            _dishRepository = new DishRepository();
        }

        public void FilterKeyWordsFish()
        {
            ForEachDish("Vis");
        }

        public void FilterKeyWordsMeat()
        {
            ForEachDish("Vlees");
        }

        public void FilterKeyWordsVegetarian()
        {            
            ForEachDish("Vegetarisch");
        }
  
        public void ForEachDish( string typeDish)
        {
            int count = 0;
            var dishes = _dishRepository.GetDishes();
            var filteredDishes = dishes.Where(x => x.Category.Contains(typeDish)).Select(x => x).ToList();
            foreach (var item in filteredDishes)
            {
                count++;
                string dish = $"[{count}] {item.Name} | {item.Price}";
                Console.WriteLine(dish);
            }         
        }
    }
}
