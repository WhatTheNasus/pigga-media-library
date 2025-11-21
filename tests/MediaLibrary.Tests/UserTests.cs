using MediaLibrary;
using Xunit;

namespace MediaLibrary.Tests;

public class BorrowerTests
{
    [Fact]
    public void Borrower_Constructor_SetsPropertiesCorrectly()
    {
        var borrower = new Borrower("John Doe", 25, "1234567890");
        
        Assert.Equal("John Doe", borrower.Name);
        Assert.Equal(25, borrower.Age);
        Assert.Equal("1234567890", borrower.CPR);
        Assert.Equal("Borrower", borrower.Role);
    }

    [Fact]
    public void Borrower_BorrowedItems_InitiallyEmpty()
    {
        var borrower = new Borrower("John", 25, "1234567890");
        
        Assert.Empty(borrower.BorrowedItems);
    }

    [Fact]
    public void Borrower_BorrowItem_AddsToList()
    {
        var borrower = new Borrower("John", 25, "1234567890");
        
        borrower.BorrowItem("The Great Gatsby");
        
        Assert.Single(borrower.BorrowedItems);
        Assert.Contains("The Great Gatsby", borrower.BorrowedItems);
    }

    [Fact]
    public void Borrower_BorrowMultipleItems_AddsAllToList()
    {
        var borrower = new Borrower("John", 25, "1234567890");
        
        borrower.BorrowItem("Item 1");
        borrower.BorrowItem("Item 2");
        borrower.BorrowItem("Item 3");
        
        Assert.Equal(3, borrower.BorrowedItems.Count);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(18)]
    [InlineData(120)]
    public void Borrower_ValidAge_CreatesSuccessfully(int age)
    {
        var borrower = new Borrower("John", age, "1234567890");
        
        Assert.Equal(age, borrower.Age);
    }
}

public class EmployeeTests
{
    [Fact]
    public void Employee_Constructor_SetsPropertiesCorrectly()
    {
        var employee = new Employee("Jane Smith", 30, "0987654321");
        
        Assert.Equal("Jane Smith", employee.Name);
        Assert.Equal(30, employee.Age);
        Assert.Equal("0987654321", employee.CPR);
        Assert.Equal("Employee", employee.Role);
    }

    [Fact]
    public void Employee_InheritsFromUser()
    {
        var employee = new Employee("Jane", 30, "0987654321");
        
        Assert.IsAssignableFrom<User>(employee);
    }
}

public class AdminTests
{
    [Fact]
    public void Admin_Constructor_SetsPropertiesCorrectly()
    {
        var admin = new Admin("Bob Admin", 35, "1122334455");
        
        Assert.Equal("Bob Admin", admin.Name);
        Assert.Equal(35, admin.Age);
        Assert.Equal("1122334455", admin.CPR);
        Assert.Equal("Admin", admin.Role);
    }

    [Fact]
    public void Admin_InheritsFromUser()
    {
        var admin = new Admin("Bob", 35, "1122334455");
        
        Assert.IsAssignableFrom<User>(admin);
    }
}
