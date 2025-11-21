//Users.cs
namespace MediaLibrary;

public abstract class User
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string CPR { get; set; }
    public string Role { get; protected set; }

    protected User(string name, int age, string cpr, string role)
    {
        Name = name;
        Age = age;
        CPR = cpr;
        Role = role;
    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Name: {Name}, Age: {Age}, Role: {Role}");
    }
}

public class Borrower : User
{
    public List<string> BorrowedItems { get; private set; }

    public Borrower(string name, int age, string cpr) 
        : base(name, age, cpr, "Borrower")
    {
        BorrowedItems = new List<string>();
    }

    public void BorrowItem(string itemTitle)
    {
        if (!BorrowedItems.Contains(itemTitle))
            BorrowedItems.Add(itemTitle);
    }

    public void ReturnItem(string itemTitle)
    {
        BorrowedItems.Remove(itemTitle);
    }

    public bool HasBorrowed(string itemTitle)
    {
        return BorrowedItems.Contains(itemTitle);
    }
}

public class Employee : User
{
    public Employee(string name, int age, string cpr) 
        : base(name, age, cpr, "Employee")
    {
    }
}

public class Admin : User
{
    public Admin(string name, int age, string cpr) 
        : base(name, age, cpr, "Admin")
    {
    }
}
