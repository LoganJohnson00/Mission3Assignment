// using Mission3Assignment;

// FoodItem fi = new FoodItem();

using Mission3Assignment;

int UserDecision = 0;

List<FoodItem> inventory = new List<FoodItem>();

while (UserDecision != 4)
{
    Console.WriteLine("\nHello, User.\n\n" +
                      "Please select one of the following options:\n\n" +
                      "[1] Add Food Items\n" +
                      "[2] Delete Food Items\n" +
                      "[3] Print List of Current Food Items\n" +
                      "[4] Exit Program\n");

    if (!int.TryParse(Console.ReadLine(), out UserDecision))
    {
        Console.WriteLine("Please enter a valid integer.");
    }
    else if (UserDecision < 1 || UserDecision > 4)
    {
        Console.WriteLine("Please enter a number between 1 and 4.");
    }
    else
    {
        if (UserDecision == 1)
        {
            AddItem(inventory);
        }
        else if (UserDecision == 2)
        {
            DeleteItem(inventory);
        }
        else if (UserDecision == 3)
        {
            PrintItems(inventory);
        }
        else if (UserDecision == 4)
        {
            return;
        }
    }
}

static void AddItem(List<FoodItem> inventory)
{
    Console.Write("Please enter a food name: ");
    string name = Console.ReadLine();
    
    Console.Write("Please enter a food category: ");
    string category = Console.ReadLine();

    int quantity;
    Console.Write("Please enter a food quantity: ");
    while (!int.TryParse(Console.ReadLine(), out quantity) || quantity < 0)
    {
        Console.WriteLine("Quantity must be a positive number.");
    }

    DateTime ExpDate;
    Console.Write("Please enter a date (YYYY-MM-DD): ");
    while (!DateTime.TryParse(Console.ReadLine(), out ExpDate))
    {
        Console.WriteLine("Please enter a valid date.");
    }
    
    FoodItem item = new FoodItem(name, category, quantity, ExpDate);
    
    inventory.Add(item);
    
    Console.WriteLine("Added Food Item.");
}

static void DeleteItem(List<FoodItem> inventory)
{
    if (inventory.Count == 0)
    {
        Console.WriteLine("No items found to delete.");
        return;
    }
    Console.Write("Enter the name of the food you wish to delete: ");
    string nameToDelete = Console.ReadLine();

    FoodItem itemToRemove = null;
    
    foreach (FoodItem item in inventory)
    {
        if (item.name.Equals(nameToDelete, StringComparison.OrdinalIgnoreCase))
        {
            itemToRemove = item;
            break;
        }
    }
    if  (itemToRemove != null)
    {
        inventory.Remove(itemToRemove);
        Console.WriteLine("Deleted Food Item.");
    }
    else
    {
        Console.WriteLine("Item not found.");
    }
}

static void PrintItems(List<FoodItem> inventory)
{
    if (inventory.Count == 0)
    {
        Console.WriteLine("No items found to display.");
        return;
    }
    Console.WriteLine("\nCurrent Food Items:\n");

    foreach (FoodItem item in inventory)
    {
        Console.WriteLine(
            $"{item.name} | {item.category} | {item.quantity} | {item.ExpDate:d}");
    }
}
    

      