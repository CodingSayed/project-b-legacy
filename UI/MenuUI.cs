using System;
using ConsoleApp2.Core.Logic;
using ConsoleApp2.Core.Helpers;

namespace ConsoleApp2.UI
{
    public class MenuUI
    {
        private readonly Menu _menu;
        private readonly Navigate _navigate;

        public MenuUI(Start start)
        {
            _menu = new Menu();
            _navigate = new Navigate(start);
        }

        public void MenuFlow()
        {
            ViewMenu();
        }

        public void ViewMenu()
        {
            Console.WriteLine("Vis dishes:\n");
            _menu.FilterKeyWordsFish();

            Console.WriteLine("\nVlees dishes:\n");
            _menu.FilterKeyWordsMeat();

            Console.WriteLine("\nVegetarische dishes:\n");
            _menu.FilterKeyWordsVegetarian();

            Console.WriteLine("\n\n\n");
            _navigate.CheckNavigateFlow();
        }   
    }
}
