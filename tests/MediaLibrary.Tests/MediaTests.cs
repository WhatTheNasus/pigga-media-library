namespace MediaLibrary.Tests;

public class EBookTests
{
    [Fact]
    public void EBook_Constructor_SetsPropertiesCorrectly()
    {
        var ebook = new EBook("1984", "George Orwell", "Dystopian", 1949, "978-0-452-28423-4", "English", 328);
        
        Assert.Equal("1984", ebook.Title);
        Assert.Equal("George Orwell", ebook.Author);
        Assert.Equal("Dystopian", ebook.Genre);
        Assert.Equal(1949, ebook.Year);
        Assert.Equal("978-0-452-28423-4", ebook.ISBN);
        Assert.Equal("English", ebook.Language);
        Assert.Equal(328, ebook.Pages);
    }

    [Fact]
    public void EBook_InitialRating_IsZero()
    {
        var ebook = new EBook("Test", "Author", "Genre", 2020, "123", "English", 100);
        
        Assert.Equal(0, ebook.AverageRating);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    [InlineData(5)]
    public void EBook_AddValidRating_UpdatesAverageRating(double rating)
    {
        var ebook = new EBook("Test", "Author", "Genre", 2020, "123", "English", 100);
        
        ebook.AddRating(rating);
        
        Assert.Equal(rating, ebook.AverageRating);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    [InlineData(-1)]
    public void EBook_AddInvalidRating_ThrowsException(double rating)
    {
        var ebook = new EBook("Test", "Author", "Genre", 2020, "123", "English", 100);
        
        Assert.Throws<ArgumentException>(() => ebook.AddRating(rating));
    }

    [Fact]
    public void EBook_MultipleRatings_CalculatesAverageCorrectly()
    {
        var ebook = new EBook("Test", "Author", "Genre", 2020, "123", "English", 100);
        
        ebook.AddRating(2);
        ebook.AddRating(4);
        ebook.AddRating(5);
        
        Assert.Equal(3.666, ebook.AverageRating, 2);
    }

    [Fact]
    public void EBook_GetRatings_ReturnsAllRatings()
    {
        var ebook = new EBook("Test", "Author", "Genre", 2020, "123", "English", 100);
        
        ebook.AddRating(3);
        ebook.AddRating(4);
        
        var ratings = ebook.GetRatings();
        
        Assert.Equal(2, ratings.Count);
        Assert.Contains(3, ratings);
        Assert.Contains(4, ratings);
    }

    [Fact]
    public void EBook_ImplementsIDownloadable()
    {
        var ebook = new EBook("Test", "Author", "Genre", 2020, "123", "English", 100);
        
        Assert.IsAssignableFrom<IDownloadable>(ebook);
    }

    [Fact]
    public void EBook_ImplementsIViewable()
    {
        var ebook = new EBook("Test", "Author", "Genre", 2020, "123", "English", 100);
        
        Assert.IsAssignableFrom<IViewable>(ebook);
    }

    [Fact]
    public void EBook_AddRating_ThrowsException_WhenNotBorrowed()
    {
        var ebook = new EBook("Test", "Author", "Genre", 2020, "123", "English", 100);
        
        var exception = Assert.Throws<InvalidOperationException>(() => 
            ebook.AddRating(4, "John"));
        
        Assert.Contains("must borrow", exception.Message);
    }

    [Fact]
    public void EBook_AddRating_Success_WhenBorrowedByUser()
    {
        var ebook = new EBook("Test", "Author", "Genre", 2020, "123", "English", 100);
        ebook.IsBorrowed = true;
        ebook.BorrowedBy = "John";
        
        ebook.AddRating(4, "John");
        
        Assert.Equal(4, ebook.AverageRating);
    }

    [Fact]
    public void EBook_AddRating_ThrowsException_WhenBorrowedByDifferentUser()
    {
        var ebook = new EBook("Test", "Author", "Genre", 2020, "123", "English", 100);
        ebook.IsBorrowed = true;
        ebook.BorrowedBy = "Alice";
        
        var exception = Assert.Throws<InvalidOperationException>(() => 
            ebook.AddRating(4, "John"));
        
        Assert.Contains("must borrow", exception.Message);
    }
}

public class MovieTests
{
    [Fact]
    public void Movie_Constructor_SetsPropertiesCorrectly()
    {
        var movie = new Movie("The Matrix", "Wachowski", "Sci-Fi", 1999, "English", 136);
        
        Assert.Equal("The Matrix", movie.Title);
        Assert.Equal("Wachowski", movie.Director);
        Assert.Equal("Sci-Fi", movie.Genre);
        Assert.Equal(1999, movie.Year);
        Assert.Equal("English", movie.Language);
        Assert.Equal(136, movie.Duration);
    }

    [Fact]
    public void Movie_ImplementsIPlayable()
    {
        var movie = new Movie("Test", "Director", "Genre", 2020, "English", 120);
        
        Assert.IsAssignableFrom<IPlayable>(movie);
    }

    [Fact]
    public void Movie_ImplementsIDownloadable()
    {
        var movie = new Movie("Test", "Director", "Genre", 2020, "English", 120);
        
        Assert.IsAssignableFrom<IDownloadable>(movie);
    }
}

public class SongTests
{
    [Fact]
    public void Song_Constructor_SetsPropertiesCorrectly()
    {
        var song = new Song("Bohemian Rhapsody", "Queen", "Freddie Mercury", "Rock", 1975, "English", 354, "MP3");
        
        Assert.Equal("Bohemian Rhapsody", song.Title);
        Assert.Equal("Queen", song.Singer);
        Assert.Equal("Freddie Mercury", song.Composer);
        Assert.Equal("Rock", song.Genre);
        Assert.Equal(1975, song.Year);
        Assert.Equal("English", song.Language);
        Assert.Equal(354, song.Duration);
        Assert.Equal("MP3", song.FileType);
    }

    [Fact]
    public void Song_ImplementsIPlayable()
    {
        var song = new Song("Test", "Singer", "Composer", "Genre", 2020, "English", 180, "MP3");
        
        Assert.IsAssignableFrom<IPlayable>(song);
    }
}

public class VideoGameTests
{
    [Fact]
    public void VideoGame_Constructor_SetsPropertiesCorrectly()
    {
        var game = new VideoGame("The Witcher 3", "RPG", 2015, "CD Projekt", "PC");
        
        Assert.Equal("The Witcher 3", game.Title);
        Assert.Equal("RPG", game.Genre);
        Assert.Equal(2015, game.Year);
        Assert.Equal("CD Projekt", game.Publisher);
        Assert.Equal("PC", game.Platform);
    }

    [Fact]
    public void VideoGame_ImplementsIPlayable()
    {
        var game = new VideoGame("Test", "Genre", 2020, "Publisher", "PC");
        
        Assert.IsAssignableFrom<IPlayable>(game);
    }
}

public class AppTests
{
    [Fact]
    public void App_Constructor_SetsPropertiesCorrectly()
    {
        var app = new App("Spotify", "Music", 2023, "Spotify AB", "iOS", "8.7.0", 85.5);
        
        Assert.Equal("Spotify", app.Title);
        Assert.Equal("Music", app.Genre);
        Assert.Equal(2023, app.Year);
        Assert.Equal("Spotify AB", app.Publisher);
        Assert.Equal("iOS", app.Platform);
        Assert.Equal("8.7.0", app.Version);
        Assert.Equal(85.5, app.FileSize);
    }

    [Fact]
    public void App_ImplementsIDownloadable()
    {
        var app = new App("Test", "Genre", 2020, "Publisher", "iOS", "1.0", 50);
        
        Assert.IsAssignableFrom<IDownloadable>(app);
    }
}

public class PodcastTests
{
    [Fact]
    public void Podcast_Constructor_SetsPropertiesCorrectly()
    {
        var podcast = new Podcast("Joe Rogan Experience", "Talk", 2023, "English", "Joe Rogan", "Elon Musk", 1234);
        
        Assert.Equal("Joe Rogan Experience", podcast.Title);
        Assert.Equal("Talk", podcast.Genre);
        Assert.Equal(2023, podcast.Year);
        Assert.Equal("English", podcast.Language);
        Assert.Equal("Joe Rogan", podcast.Host);
        Assert.Equal("Elon Musk", podcast.Guest);
        Assert.Equal(1234, podcast.Episode);
    }

    [Fact]
    public void Podcast_ImplementsIPlayable()
    {
        var podcast = new Podcast("Test", "Genre", 2020, "English", "Host", "Guest", 1);
        
        Assert.IsAssignableFrom<IPlayable>(podcast);
    }
}

public class ImageTests
{
    [Fact]
    public void Image_Constructor_SetsPropertiesCorrectly()
    {
        var image = new Image("Sunset", "Nature", 2023, "1920x1080", "JPG", "2023-01-15");
        
        Assert.Equal("Sunset", image.Title);
        Assert.Equal("Nature", image.Genre);
        Assert.Equal(2023, image.Year);
        Assert.Equal("1920x1080", image.Resolution);
        Assert.Equal("JPG", image.FileFormat);
        Assert.Equal("2023-01-15", image.DateTaken);
    }

    [Fact]
    public void Image_ImplementsIViewable()
    {
        var image = new Image("Test", "Genre", 2020, "1920x1080", "PNG", "2020-01-01");
        
        Assert.IsAssignableFrom<IViewable>(image);
    }

    [Fact]
    public void Image_Constructor_IncludesFileSize()
    {
        var image = new Image("Sunset", "Nature", 2023, "1920x1080", "JPG", "2023-01-15", 2.5);
        
        Assert.Equal(2.5, image.FileSize);
    }

    [Fact]
    public void Image_DisplayDetails_ShowsFileSize()
    {
        var image = new Image("Test", "Genre", 2020, "1920x1080", "PNG", "2020-01-01", 3.2);
        
        using var sw = new StringWriter();
        Console.SetOut(sw);
        
        image.DisplayDetails();
        
        var output = sw.ToString();
        Assert.Contains("File Size: 3.2 MB", output);
    }
}
