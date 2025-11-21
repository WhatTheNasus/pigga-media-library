using MediaLibrary;
using Xunit;

namespace MediaLibrary.Tests;

public class LibraryTests
{
    [Fact]
    public void Library_AddMedia_IncreasesMediaCount()
    {
        var library = new Library();
        var ebook = new EBook("Test", "Author", "Genre", 2020, "123", "English", 100);
        
        library.AddMedia(ebook);
        
        Assert.Single(library.GetAllMedia());
    }

    [Fact]
    public void Library_RemoveMedia_DecreasesMediaCount()
    {
        var library = new Library();
        var ebook = new EBook("Test", "Author", "Genre", 2020, "123", "English", 100);
        
        library.AddMedia(ebook);
        library.RemoveMedia(ebook);
        
        Assert.Empty(library.GetAllMedia());
    }

    [Fact]
    public void Library_GetAllMedia_ReturnsAllItems()
    {
        var library = new Library();
        var ebook = new EBook("Test1", "Author", "Genre", 2020, "123", "English", 100);
        var movie = new Movie("Test2", "Director", "Genre", 2020, "English", 120);
        
        library.AddMedia(ebook);
        library.AddMedia(movie);
        
        var allMedia = library.GetAllMedia();
        
        Assert.Equal(2, allMedia.Count);
    }

    [Fact]
    public void Library_GetMediaByType_ReturnsOnlyEBooks()
    {
        var library = new Library();
        var ebook1 = new EBook("Test1", "Author", "Genre", 2020, "123", "English", 100);
        var ebook2 = new EBook("Test2", "Author", "Genre", 2020, "456", "English", 200);
        var movie = new Movie("Test3", "Director", "Genre", 2020, "English", 120);
        
        library.AddMedia(ebook1);
        library.AddMedia(ebook2);
        library.AddMedia(movie);
        
        var ebooks = library.GetMediaByType<EBook>();
        
        Assert.Equal(2, ebooks.Count);
        Assert.All(ebooks, e => Assert.IsType<EBook>(e));
    }

    [Fact]
    public void Library_GetMediaByType_ReturnsOnlyMovies()
    {
        var library = new Library();
        var ebook = new EBook("Test1", "Author", "Genre", 2020, "123", "English", 100);
        var movie1 = new Movie("Test2", "Director", "Genre", 2020, "English", 120);
        var movie2 = new Movie("Test3", "Director", "Genre", 2021, "English", 130);
        
        library.AddMedia(ebook);
        library.AddMedia(movie1);
        library.AddMedia(movie2);
        
        var movies = library.GetMediaByType<Movie>();
        
        Assert.Equal(2, movies.Count);
        Assert.All(movies, m => Assert.IsType<Movie>(m));
    }

    [Fact]
    public void Library_GetMediaByType_EmptyList_WhenNoMatches()
    {
        var library = new Library();
        var ebook = new EBook("Test1", "Author", "Genre", 2020, "123", "English", 100);
        
        library.AddMedia(ebook);
        
        var movies = library.GetMediaByType<Movie>();
        
        Assert.Empty(movies);
    }

    [Fact]
    public void Library_AddUser_IncreasesUserCount()
    {
        var library = new Library();
        var borrower = new Borrower("John", 25, "1234567890");
        
        library.AddUser(borrower);
        
        Assert.Single(library.GetAllUsers());
    }

    [Fact]
    public void Library_RemoveUser_DecreasesUserCount()
    {
        var library = new Library();
        var borrower = new Borrower("John", 25, "1234567890");
        
        library.AddUser(borrower);
        library.RemoveUser(borrower);
        
        Assert.Empty(library.GetAllUsers());
    }

    [Fact]
    public void Library_GetAllUsers_ReturnsAllUsers()
    {
        var library = new Library();
        var borrower = new Borrower("John", 25, "1234567890");
        var employee = new Employee("Jane", 30, "0987654321");
        var admin = new Admin("Bob", 35, "1122334455");
        
        library.AddUser(borrower);
        library.AddUser(employee);
        library.AddUser(admin);
        
        var users = library.GetAllUsers();
        
        Assert.Equal(3, users.Count);
    }
}
