//Presentation.cs
namespace MediaLibrary;

public static class InputValidator
{
    public static int GetIntInput(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int result))
            {
                if (result >= min && result <= max)
                    return result;
                Console.WriteLine($"Please enter a number between {min} and {max}.");
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a number.");
            }
        }
    }

    public static string GetStringInput(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
                return input;
            Console.WriteLine("Input cannot be empty.");
        }
    }

    public static double GetDoubleInput(string prompt, double min, double max)
    {
        while (true)
        {
            Console.Write(prompt);
            if (double.TryParse(Console.ReadLine(), out double result))
            {
                if (result >= min && result <= max)
                    return result;
                Console.WriteLine($"Please enter a number between {min} and {max}.");
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a number.");
            }
        }
    }
}

public class MenuSystem
{
    private Library library;
    private User? currentUser;

    public MenuSystem(Library library)
    {
        this.library = library;
    }

    public void Start()
    {
        Console.WriteLine("=== Sønderborg Library Media System ===\n");
        SelectUserRole();
        ShowMainMenu();
    }

    private void SelectUserRole()
    {
        Console.WriteLine("Select your role:");
        Console.WriteLine("1. Borrower");
        Console.WriteLine("2. Employee");
        Console.WriteLine("3. Admin");
        
        int choice = InputValidator.GetIntInput("Enter choice: ", 1, 3);

        var name = InputValidator.GetStringInput("Enter your name: ");
        var age = InputValidator.GetIntInput("Enter your age: ", 1, 120);
        var cpr = InputValidator.GetStringInput("Enter your CPR: ");

        currentUser = choice switch
        {
            1 => new Borrower(name, age, cpr),
            2 => new Employee(name, age, cpr),
            3 => new Admin(name, age, cpr),
            _ => new Borrower(name, age, cpr)
        };

        library.AddUser(currentUser);
        Console.WriteLine($"\nWelcome, {currentUser.Name} ({currentUser.Role})!\n");
    }

    private void ShowMainMenu()
    {
        while (true)
        {
            Console.WriteLine("\n=== Main Menu ===");
            
            if (currentUser?.Role == "Borrower")
                ShowBorrowerMenu();
            else if (currentUser?.Role == "Employee")
                ShowEmployeeMenu();
            else if (currentUser?.Role == "Admin")
                ShowAdminMenu();
        }
    }

    private void ShowBorrowerMenu()
    {
        Console.WriteLine("1. List all media");
        Console.WriteLine("2. List E-Books");
        Console.WriteLine("3. List Movies");
        Console.WriteLine("4. List Songs");
        Console.WriteLine("5. List Video Games");
        Console.WriteLine("6. List Apps");
        Console.WriteLine("7. List Podcasts");
        Console.WriteLine("8. List Images");
        Console.WriteLine("9. Borrow media");
        Console.WriteLine("10. Return media");
        Console.WriteLine("11. Rate media");
        Console.WriteLine("0. Exit");

        int choice = InputValidator.GetIntInput("Enter choice: ", 0, 11);

        switch (choice)
        {
            case 1: ListAllMedia(); break;
            case 2: ListMediaByType<EBook>(); break;
            case 3: ListMediaByType<Movie>(); break;
            case 4: ListMediaByType<Song>(); break;
            case 5: ListMediaByType<VideoGame>(); break;
            case 6: ListMediaByType<App>(); break;
            case 7: ListMediaByType<Podcast>(); break;
            case 8: ListMediaByType<Image>(); break;
            case 9: RateMedia(); break;
            case 9: BorrowMedia(); break;
            case 10: ReturnMedia(); break;
            case 11: RateMedia(); break;
           case 0: Environment.Exit(0); break;
        }
    }

    private void ShowEmployeeMenu()
    {
        Console.WriteLine("1. List all media");
        Console.WriteLine("2. Add media (simplified)");
        Console.WriteLine("3. Remove media");
        Console.WriteLine("0. Exit");

        int choice = InputValidator.GetIntInput("Enter choice: ", 0, 3);

        switch (choice)
        {
            case 1: ListAllMedia(); break;
            case 2: Console.WriteLine("Add media functionality not fully implemented"); break;
            case 3: RemoveMedia(); break;
            case 0: Environment.Exit(0); break;
        }
    }

    private void ShowAdminMenu()
    {
        Console.WriteLine("1. List all media");
        Console.WriteLine("2. Add media (simplified)");
        Console.WriteLine("3. Remove media");
        Console.WriteLine("4. List all users");
        Console.WriteLine("5. Remove user");
        Console.WriteLine("0. Exit");

        int choice = InputValidator.GetIntInput("Enter choice: ", 0, 5);

        switch (choice)
        {
            case 1: ListAllMedia(); break;
            case 2: Console.WriteLine("Add media functionality not fully implemented"); break;
            case 3: RemoveMedia(); break;
            case 4: ListAllUsers(); break;
            case 5: RemoveUser(); break;
            case 0: Environment.Exit(0); break;
        }
    }

    private void ListAllMedia()
    {
        var items = library.GetAllMedia();
        Console.WriteLine($"\n=== All Media ({items.Count} items) ===");
        
        for (int i = 0; i < items.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {items[i].Title} ({items[i].GetType().Name})");
        }

        if (items.Count > 0)
        {
            int choice = InputValidator.GetIntInput("\nSelect item to view details (0 to go back): ", 0, items.Count);
            if (choice > 0)
            {
                items[choice - 1].DisplayDetails();
                PerformMediaActions(items[choice - 1]);
            }
        }
    }

    private void ListMediaByType<T>() where T : Media
    {
        var items = library.GetMediaByType<T>();
        Console.WriteLine($"\n=== {typeof(T).Name}s ({items.Count} items) ===");
        
        for (int i = 0; i < items.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {items[i].Title}");
        }

        if (items.Count > 0)
        {
            int choice = InputValidator.GetIntInput("\nSelect item to view details (0 to go back): ", 0, items.Count);
            if (choice > 0)
            {
                items[choice - 1].DisplayDetails();
                PerformMediaActions(items[choice - 1]);
            }
        }
    }

    private void PerformMediaActions(Media media)
    {
        Console.WriteLine("\nAvailable actions:");
        int actionNum = 1;

        if (media is IDownloadable)
            Console.WriteLine($"{actionNum++}. Download");
        if (media is IPlayable)
            Console.WriteLine($"{actionNum++}. Play");
        if (media is IViewable)
            Console.WriteLine($"{actionNum++}. View");
        
        Console.WriteLine("0. Go back");

        int choice = InputValidator.GetIntInput("Enter choice: ", 0, actionNum - 1);
        
        if (choice == 0) return;

        int current = 1;
        if (media is IDownloadable downloadable && choice == current++)
            downloadable.Download();
        else if (media is IPlayable playable && choice == current++)
            playable.Play();
        else if (media is IViewable viewable && choice == current++)
            viewable.View();
    }

    private void RateMedia()
    {
        if (currentUser is not Borrower borrower)
        {
            Console.WriteLine("Only borrowers can rate media.");
            return;
        }

        var items = library.GetAllMedia().Where(m => m.BorrowedBy == currentUser.Name).ToList();
        Console.WriteLine("\n=== Rate Media (Your Borrowed Items) ===");
        
        for (int i = 0; i < items.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {items[i].Title}");
        }

        if (items.Count == 0)
        {
            Console.WriteLine("You must borrow an item before you can rate it.");
            return;
        }

        int choice = InputValidator.GetIntInput("Select item to rate (0 to cancel): ", 0, items.Count);
        if (choice > 0)
        {
            try
            {
                double rating = InputValidator.GetDoubleInput("Enter rating (1-5): ", 1, 5);
                items[choice - 1].AddRating(rating, currentUser.Name);
                library.UpdateMediaRatings(items[choice - 1]);
                Console.WriteLine($"Rating added! New average: {items[choice - 1].AverageRating:F1}/5.0");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }

    private void RemoveMedia()
    {
        var items = library.GetAllMedia();
        Console.WriteLine("\n=== Remove Media ===");
        
        for (int i = 0; i < items.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {items[i].Title}");
        }

        int choice = InputValidator.GetIntInput("Select item to remove (0 to cancel): ", 0, items.Count);
        if (choice > 0)
        {
            library.RemoveMedia(items[choice - 1]);
            Console.WriteLine("Media removed successfully!");
        }
    }

    private void ListAllUsers()
    {
        var users = library.GetAllUsers();
        Console.WriteLine($"\n=== All Users ({users.Count}) ===");
        
        foreach (var user in users)
        {
            user.DisplayInfo();
        }
    }

    private void RemoveUser()
    {
        var users = library.GetAllUsers();
        Console.WriteLine("\n=== Remove User ===");
        
        for (int i = 0; i < users.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {users[i].Name} ({users[i].Role})");
        }

        int choice = InputValidator.GetIntInput("Select user to remove (0 to cancel): ", 0, users.Count);
        if (choice > 0)
        {
            library.RemoveUser(users[choice - 1]);
            Console.WriteLine("User removed successfully!");
        }
    }

    private void BorrowMedia()
    {
        var items = library.GetAllMedia().Where(m => !m.IsBorrowed).ToList();
        Console.WriteLine("\n=== Borrow Media (Available Items) ===");
        
        for (int i = 0; i < items.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {items[i].Title}");
        }

        if (items.Count == 0)
        {
            Console.WriteLine("No items available to borrow.");
            return;
        }

        int choice = InputValidator.GetIntInput("Select item to borrow (0 to cancel): ", 0, items.Count);
        if (choice > 0)
        {
            try
            {
                library.BorrowMedia(items[choice - 1], currentUser!.Name);
                if (currentUser is Borrower borrower)
                    borrower.BorrowItem(items[choice - 1].Title);
                Console.WriteLine($"Successfully borrowed: {items[choice - 1].Title}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }

    private void ReturnMedia()
    {
        if (currentUser is not Borrower borrower)
            return;

        var borrowedTitles = borrower.BorrowedItems;
        if (borrowedTitles.Count == 0)
        {
            Console.WriteLine("You have no borrowed items.");
            return;
        }

        Console.WriteLine("\n=== Return Media ===");
        for (int i = 0; i < borrowedTitles.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {borrowedTitles[i]}");
        }

        int choice = InputValidator.GetIntInput("Select item to return (0 to cancel): ", 0, borrowedTitles.Count);
        if (choice > 0)
        {
            var title = borrowedTitles[choice - 1];
            var media = library.GetAllMedia().FirstOrDefault(m => m.Title == title);
            if (media != null)
            {
                try
                {
                    library.ReturnMedia(media, currentUser.Name);
                    borrower.ReturnItem(title);
                    Console.WriteLine($"Successfully returned: {title}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }
    }


}
