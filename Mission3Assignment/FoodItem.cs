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
    }