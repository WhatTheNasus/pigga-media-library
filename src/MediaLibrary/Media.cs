//Media.cs
namespace MediaLibrary;

public abstract class Media : IRatable
{
    public string Title { get; set; }
    public string Genre { get; set; }
    public int Year { get; set; }
    public bool IsBorrowed { get; set; }
    public string? BorrowedBy { get; set; }
    
    private List<double> ratings = new List<double>();
    
    public double AverageRating => ratings.Count > 0 ? ratings.Average() : 0;

    protected Media(string title, string genre, int year)
    {
        Title = title;
        Genre = genre;
        Year = year;
        IsBorrowed = false;
        BorrowedBy = null;
    }

    public void AddRating(double rating, string userName)
    {
        if (rating < 1 || rating > 5)
            throw new ArgumentException("Rating must be between 1 and 5");
        
        if (!IsBorrowed || BorrowedBy != userName)
            throw new InvalidOperationException("You must borrow this item before rating it");
        
        ratings.Add(rating);
    }

    public List<double> GetRatings()
    {
        return new List<double>(ratings);
    }

    public abstract void DisplayDetails();
}

public class EBook : Media, IDownloadable, IViewable
{
    public string Author { get; set; }
    public string Language { get; set; }
    public int Pages { get; set; }
    public string ISBN { get; set; }

    public EBook(string title, string author, string genre, int year, string isbn, string language, int pages)
        : base(title, genre, year)
    {
        Author = author;
        Language = language;
        Pages = pages;
        ISBN = isbn;
    }

    public void Download()
    {
        Console.WriteLine($"Downloading e-book: {Title}");
    }

    public void View()
    {
        Console.WriteLine($"Viewing e-book: {Title} by {Author}");
    }

    public override void DisplayDetails()
    {
        Console.WriteLine($"\n--- E-Book ---");
        Console.WriteLine($"Title: {Title}");
        Console.WriteLine($"Author: {Author}");
        Console.WriteLine($"Genre: {Genre}");
        Console.WriteLine($"Year: {Year}");
        Console.WriteLine($"ISBN: {ISBN}");
        Console.WriteLine($"Language: {Language}");
        Console.WriteLine($"Pages: {Pages}");
        Console.WriteLine($"Rating: {AverageRating:F1}/5.0 ({GetRatings().Count} ratings)");
    }
}

public class Movie : Media, IDownloadable, IPlayable
{
    public string Director { get; set; }
    public string Language { get; set; }
    public int Duration { get; set; }

    public Movie(string title, string director, string genre, int year, string language, int duration)
        : base(title, genre, year)
    {
        Director = director;
        Language = language;
        Duration = duration;
    }

    public void Download()
    {
        Console.WriteLine($"Downloading movie: {Title}");
    }

    public void Play()
    {
        Console.WriteLine($"Playing movie: {Title} directed by {Director}");
    }

    public override void DisplayDetails()
    {
        Console.WriteLine($"\n--- Movie ---");
        Console.WriteLine($"Title: {Title}");
        Console.WriteLine($"Director: {Director}");
        Console.WriteLine($"Genre: {Genre}");
        Console.WriteLine($"Year: {Year}");
        Console.WriteLine($"Language: {Language}");
        Console.WriteLine($"Duration: {Duration} minutes");
        Console.WriteLine($"Rating: {AverageRating:F1}/5.0 ({GetRatings().Count} ratings)");
    }
}

public class Song : Media, IDownloadable, IPlayable
{
    public string Singer { get; set; }
    public string Composer { get; set; }
    public string Language { get; set; }
    public int Duration { get; set; }
    public string FileType { get; set; }

    public Song(string title, string singer, string composer, string genre, int year, string language, int duration, string fileType)
        : base(title, genre, year)
    {
        Singer = singer;
        Composer = composer;
        Language = language;
        Duration = duration;
        FileType = fileType;
    }

    public void Download()
    {
        Console.WriteLine($"Downloading song: {Title}");
    }

    public void Play()
    {
        Console.WriteLine($"Playing song: {Title} by {Singer}");
    }

    public override void DisplayDetails()
    {
        Console.WriteLine($"\n--- Song ---");
        Console.WriteLine($"Title: {Title}");
        Console.WriteLine($"Singer: {Singer}");
        Console.WriteLine($"Composer: {Composer}");
        Console.WriteLine($"Genre: {Genre}");
        Console.WriteLine($"Year: {Year}");
        Console.WriteLine($"Language: {Language}");
        Console.WriteLine($"Duration: {Duration} seconds");
        Console.WriteLine($"File Type: {FileType}");
        Console.WriteLine($"Rating: {AverageRating:F1}/5.0 ({GetRatings().Count} ratings)");
    }
}

public class VideoGame : Media, IDownloadable, IPlayable
{
    public string Publisher { get; set; }
    public string Platform { get; set; }

    public VideoGame(string title, string genre, int year, string publisher, string platform)
        : base(title, genre, year)
    {
        Publisher = publisher;
        Platform = platform;
    }

    public void Download()
    {
        Console.WriteLine($"Downloading video game: {Title}");
    }

    public void Play()
    {
        Console.WriteLine($"Playing video game: {Title} on {Platform}");
    }

    public override void DisplayDetails()
    {
        Console.WriteLine($"\n--- Video Game ---");
        Console.WriteLine($"Title: {Title}");
        Console.WriteLine($"Genre: {Genre}");
        Console.WriteLine($"Year: {Year}");
        Console.WriteLine($"Publisher: {Publisher}");
        Console.WriteLine($"Platform: {Platform}");
        Console.WriteLine($"Rating: {AverageRating:F1}/5.0 ({GetRatings().Count} ratings)");
    }
}

public class App : Media, IDownloadable
{
    public string Publisher { get; set; }
    public string Platform { get; set; }
    public string Version { get; set; }
    public double FileSize { get; set; }

    public App(string title, string genre, int year, string publisher, string platform, string version, double fileSize)
        : base(title, genre, year)
    {
        Publisher = publisher;
        Platform = platform;
        Version = version;
        FileSize = fileSize;
    }

    public void Download()
    {
        Console.WriteLine($"Downloading app: {Title} v{Version}");
    }

    public void Execute()
    {
        Console.WriteLine($"Executing app: {Title}");
    }

    public override void DisplayDetails()
    {
        Console.WriteLine($"\n--- App ---");
        Console.WriteLine($"Title: {Title}");
        Console.WriteLine($"Genre: {Genre}");
        Console.WriteLine($"Year: {Year}");
        Console.WriteLine($"Publisher: {Publisher}");
        Console.WriteLine($"Platform: {Platform}");
        Console.WriteLine($"Version: {Version}");
        Console.WriteLine($"File Size: {FileSize} MB");
        Console.WriteLine($"Rating: {AverageRating:F1}/5.0 ({GetRatings().Count} ratings)");
    }
}

public class Podcast : Media, IDownloadable, IPlayable
{
    public string Host { get; set; }
    public string Guest { get; set; }
    public int Episode { get; set; }
    public string Language { get; set; }

    public Podcast(string title, string genre, int year, string language, string host, string guest, int episode)
        : base(title, genre, year)
    {
        Host = host;
        Guest = guest;
        Episode = episode;
        Language = language;
    }

    public void Download()
    {
        Console.WriteLine($"Downloading podcast: {Title} - Episode {Episode}");
    }

    public void Play()
    {
        Console.WriteLine($"Playing podcast: {Title} hosted by {Host}");
    }

    public override void DisplayDetails()
    {
        Console.WriteLine($"\n--- Podcast ---");
        Console.WriteLine($"Title: {Title}");
        Console.WriteLine($"Genre: {Genre}");
        Console.WriteLine($"Year: {Year}");
        Console.WriteLine($"Host: {Host}");
        Console.WriteLine($"Guest: {Guest}");
        Console.WriteLine($"Episode: {Episode}");
        Console.WriteLine($"Language: {Language}");
        Console.WriteLine($"Rating: {AverageRating:F1}/5.0 ({GetRatings().Count} ratings)");
    }
}

public class Image : Media, IDownloadable, IViewable
{
    public string Resolution { get; set; }
    public string FileFormat { get; set; }
    public string DateTaken { get; set; }
    public double FileSize { get; set; }

    public Image(string title, string genre, int year, string resolution, string fileFormat, string dateTaken, double fileSize)
        : base(title, genre, year)
    {
        Resolution = resolution;
        FileFormat = fileFormat;
        DateTaken = dateTaken;
        FileSize = fileSize;
    }

    public override void DisplayDetails()
    {
        Console.WriteLine($"\n--- Image ---");
        Console.WriteLine($"Title: {Title}");
        Console.WriteLine($"Genre: {Genre}");
        Console.WriteLine($"Year: {Year}");
        Console.WriteLine($"Resolution: {Resolution}");
        Console.WriteLine($"File Format: {FileFormat}");
        Console.WriteLine($"Date Taken: {DateTaken}");
        Console.WriteLine($"File Size: {FileSize} MB");
        Console.WriteLine($"Rating: {AverageRating:F1}/5.0 ({GetRatings().Count} ratings)");
    }

    public void Download()
    {
        Console.WriteLine($"Downloading image: {Title}");
    }

    public void View()
    {
        Console.WriteLine($"Viewing image: {Title} ({Resolution})");
    }
}
