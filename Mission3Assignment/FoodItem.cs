namespace Mission3Assignment;

using System.Collections.Generic;
using System.Linq;

    internal class FoodItem
    {
        public string name { get; }
        public string category { get; }
        public int quantity { get; private set; }
        public DateTime ExpDate { get; }

        public FoodItem(string name, string category, int quantity, DateTime ExpDate)
        {
            this.name = name;
            this.category = category;
            this.quantity = quantity;
            this.ExpDate = ExpDate;
        }
        
        // private List<string> food = new List<string>();
        //
        // public void Add(List food)
        // {
        //     Console.Write("Please enter a food name: ");
        //     name = Console.ReadLine();
        //     Console.Write("Please enter a food category: ");
        //     category = Console.ReadLine();
        //     Console.Write("Please enter a food quantity: ");
        //     quantity = int.Parse(Console.ReadLine());
        //     ExpDate = DateTime.Parse(Console.ReadLine());
        //     food.Add(name);
        //     food.Add(category);
        //     food.Add(quantity.ToString());
        //     food.Add(ExpDate.ToString());
        // }
        //
        // public void DeleteItem(List Items)
        // {
        //     Console.Write("What food would you like to delete: ");
        //     name = Console.ReadLine();
        //     food.Remove(name);
        // }
        //
        // public void Print(List Items)
        // {
        //     foreach (string item in food)
        //     {
        //         Console.WriteLine(item);
        //     }
        // }
    }