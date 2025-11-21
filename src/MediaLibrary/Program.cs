//Program.cs
using MediaLibrary;
var library = new Library();
var dbManager = new DatabaseManager();
library.SetDatabaseManager(dbManager);

Console.WriteLine("=== Database Loading ===");
Console.WriteLine("1. Load from database");
Console.WriteLine("2. Import from CSV (clears database)");
var choice = Console.ReadLine();

if (choice == "2")
{
    dbManager.ClearAllData();
    var loader = new CsvDataLoader();
    try
    {
        var mediaItems = loader.LoadMedia("data.csv");
        foreach (var item in mediaItems)
        {
            library.AddMedia(item);
        }
        Console.WriteLine($"Imported {mediaItems.Count} items from CSV to database.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error loading CSV: {ex.Message}");
    }
}
else
{
    library.LoadFromDatabase(dbManager);
    Console.WriteLine($"Loaded {library.GetAllMedia().Count} media items from database.");
}

var menu = new MenuSystem(library);
menu.Start();
