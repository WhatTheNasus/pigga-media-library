using Microsoft.Data.Sqlite;
using System.Text.Json;

namespace MediaLibrary;

public class DatabaseManager
{
    private readonly string connectionString;

    public DatabaseManager(string dbPath = "medialibrary.db")
    {
        connectionString = $"Data Source={dbPath}";
        InitializeDatabase();
    }

    private void InitializeDatabase()
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = @"
            CREATE TABLE IF NOT EXISTS Media (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                MediaType TEXT NOT NULL,
                Title TEXT NOT NULL,
                Genre TEXT,
                Year INTEGER,
                Ratings TEXT,
                IsBorrowed INTEGER DEFAULT 0,
                BorrowedBy TEXT,
                Author TEXT,
                Director TEXT,
                Singer TEXT,
                Composer TEXT,
                Publisher TEXT,
                Host TEXT,
                Guest TEXT,
                Language TEXT,
                ISBN TEXT,
                Pages INTEGER,
                Duration INTEGER,
                FileType TEXT,
                Platform TEXT,
                Version TEXT,
                FileSize REAL,
                Resolution TEXT,
                FileFormat TEXT,
                DateTaken TEXT,
                Episode INTEGER
            );

            CREATE TABLE IF NOT EXISTS Users (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                Age INTEGER,
                CPR TEXT,
                Role TEXT NOT NULL,
                BorrowedItems TEXT
            );
        ";
        command.ExecuteNonQuery();
    }

    public void SaveMedia(Media media)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var ratingsJson = JsonSerializer.Serialize(media.GetRatings());
        var mediaType = media.GetType().Name;

        var command = connection.CreateCommand();
        command.CommandText = @"
            INSERT INTO Media (MediaType, Title, Genre, Year, Ratings, IsBorrowed, BorrowedBy,
                Author, Director, Singer, Composer, Publisher, Host, Guest,
                Language, ISBN, Pages, Duration, FileType, Platform, Version,
                FileSize, Resolution, FileFormat, DateTaken, Episode)
            VALUES (@type, @title, @genre, @year, @ratings, @isBorrowed, @borrowedBy,
                @author, @director, @singer, @composer, @publisher, @host, @guest,
                @language, @isbn, @pages, @duration, @fileType, @platform, @version,
                @fileSize, @resolution, @fileFormat, @dateTaken, @episode)
        ";

        command.Parameters.AddWithValue("@type", mediaType);
        command.Parameters.AddWithValue("@title", media.Title);
        command.Parameters.AddWithValue("@genre", media.Genre ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@year", media.Year);
        command.Parameters.AddWithValue("@ratings", ratingsJson);
        command.Parameters.AddWithValue("@isBorrowed", media.IsBorrowed ? 1 : 0);
        command.Parameters.AddWithValue("@borrowedBy", media.BorrowedBy ?? (object)DBNull.Value);

        command.Parameters.AddWithValue("@author", media is EBook eb ? eb.Author : DBNull.Value);
        command.Parameters.AddWithValue("@director", media is Movie mv ? mv.Director : DBNull.Value);
        command.Parameters.AddWithValue("@singer", media is Song sg ? sg.Singer : DBNull.Value);
        command.Parameters.AddWithValue("@composer", media is Song sg2 ? sg2.Composer : DBNull.Value);
        command.Parameters.AddWithValue("@publisher", media is VideoGame vg ? vg.Publisher : media is App ap ? ap.Publisher : DBNull.Value);
        command.Parameters.AddWithValue("@host", media is Podcast pc ? pc.Host : DBNull.Value);
        command.Parameters.AddWithValue("@guest", media is Podcast pc2 ? pc2.Guest : DBNull.Value);
        command.Parameters.AddWithValue("@language", media is EBook eb2 ? eb2.Language : media is Movie mv2 ? mv2.Language : media is Song sg3 ? sg3.Language : media is Podcast pc3 ? pc3.Language : DBNull.Value);
        command.Parameters.AddWithValue("@isbn", media is EBook eb3 ? eb3.ISBN : DBNull.Value);
        command.Parameters.AddWithValue("@pages", media is EBook eb4 ? eb4.Pages : DBNull.Value);
        command.Parameters.AddWithValue("@duration", media is Movie mv3 ? mv3.Duration : media is Song sg4 ? sg4.Duration : DBNull.Value);
        command.Parameters.AddWithValue("@fileType", media is Song sg5 ? sg5.FileType : DBNull.Value);
        command.Parameters.AddWithValue("@platform", media is VideoGame vg2 ? vg2.Platform : media is App ap2 ? ap2.Platform : DBNull.Value);
        command.Parameters.AddWithValue("@version", media is App ap3 ? ap3.Version : DBNull.Value);
        command.Parameters.AddWithValue("@fileSize", media is App ap4 ? ap4.FileSize : media is Image img4 ? img4.FileSize : DBNull.Value);
        command.Parameters.AddWithValue("@resolution", media is Image img ? img.Resolution : DBNull.Value);
        command.Parameters.AddWithValue("@fileFormat", media is Image img2 ? img2.FileFormat : DBNull.Value);
        command.Parameters.AddWithValue("@dateTaken", media is Image img3 ? img3.DateTaken : DBNull.Value);
        command.Parameters.AddWithValue("@episode", media is Podcast pc4 ? pc4.Episode : DBNull.Value);

        command.ExecuteNonQuery();
    }

    public List<Media> LoadAllMedia()
    {
        var mediaList = new List<Media>();

        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM Media";

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            var mediaType = reader.GetString(reader.GetOrdinal("MediaType"));
            var title = reader.GetString(reader.GetOrdinal("Title"));
            var genre = reader.IsDBNull(reader.GetOrdinal("Genre")) ? "" : reader.GetString(reader.GetOrdinal("Genre"));
            var year = reader.GetInt32(reader.GetOrdinal("Year"));
            var ratingsJson = reader.GetString(reader.GetOrdinal("Ratings"));
            var ratings = JsonSerializer.Deserialize<List<double>>(ratingsJson) ?? new List<double>();

            Media? media = mediaType switch
            {
                "EBook" => new EBook(
                    title,
                    reader.GetString(reader.GetOrdinal("Author")),
                    genre,
                    year,
                    reader.IsDBNull(reader.GetOrdinal("ISBN")) ? "" : reader.GetString(reader.GetOrdinal("ISBN")),
                    reader.IsDBNull(reader.GetOrdinal("Language")) ? "" : reader.GetString(reader.GetOrdinal("Language")),
                    reader.IsDBNull(reader.GetOrdinal("Pages")) ? 0 : reader.GetInt32(reader.GetOrdinal("Pages"))
                ),
                "Movie" => new Movie(
                    title,
                    reader.GetString(reader.GetOrdinal("Director")),
                    genre,
                    year,
                    reader.IsDBNull(reader.GetOrdinal("Language")) ? "" : reader.GetString(reader.GetOrdinal("Language")),
                    reader.IsDBNull(reader.GetOrdinal("Duration")) ? 0 : reader.GetInt32(reader.GetOrdinal("Duration"))
                ),
                "Song" => new Song(
                    title,
                    reader.GetString(reader.GetOrdinal("Singer")),
                    reader.GetString(reader.GetOrdinal("Composer")),
                    genre,
                    year,
                    reader.IsDBNull(reader.GetOrdinal("Language")) ? "" : reader.GetString(reader.GetOrdinal("Language")),
                    reader.IsDBNull(reader.GetOrdinal("Duration")) ? 0 : reader.GetInt32(reader.GetOrdinal("Duration")),
                    reader.IsDBNull(reader.GetOrdinal("FileType")) ? "" : reader.GetString(reader.GetOrdinal("FileType"))
                ),
                "VideoGame" => new VideoGame(
                    title,
                    genre,
                    year,
                    reader.GetString(reader.GetOrdinal("Publisher")),
                    reader.GetString(reader.GetOrdinal("Platform"))
                ),
                "App" => new App(
                    title,
                    genre,
                    year,
                    reader.GetString(reader.GetOrdinal("Publisher")),
                    reader.GetString(reader.GetOrdinal("Platform")),
                    reader.GetString(reader.GetOrdinal("Version")),
                    reader.GetDouble(reader.GetOrdinal("FileSize"))
                ),
                "Podcast" => new Podcast(
                    title,
                    genre,
                    year,
                    reader.IsDBNull(reader.GetOrdinal("Language")) ? "" : reader.GetString(reader.GetOrdinal("Language")),
                    reader.GetString(reader.GetOrdinal("Host")),
                    reader.IsDBNull(reader.GetOrdinal("Guest")) ? "" : reader.GetString(reader.GetOrdinal("Guest")),
                    reader.GetInt32(reader.GetOrdinal("Episode"))
                ),
                "Image" => new Image(
                    title,
                    genre,
                    year,
                    reader.GetString(reader.GetOrdinal("Resolution")),
                    reader.GetString(reader.GetOrdinal("FileFormat")),
                    reader.IsDBNull(reader.GetOrdinal("DateTaken")) ? "" : reader.GetString(reader.GetOrdinal("DateTaken")),
                    reader.IsDBNull(reader.GetOrdinal("FileSize")) ? 0.0 : reader.GetDouble(reader.GetOrdinal("FileSize"))
                ),
                _ => null
            };

            if (media != null)
            {
                media.IsBorrowed = reader.GetInt32(reader.GetOrdinal("IsBorrowed")) == 1;
                media.BorrowedBy = reader.IsDBNull(reader.GetOrdinal("BorrowedBy")) 
                    ? null 
                    : reader.GetString(reader.GetOrdinal("BorrowedBy"));
                
                foreach (var rating in ratings)
                {
                    media.GetRatings().Add(rating);
                }
                
                mediaList.Add(media);
            }
        }

        return mediaList;
    }

    public void DeleteMedia(string title)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Media WHERE Title = @title";
        command.Parameters.AddWithValue("@title", title);
        command.ExecuteNonQuery();
    }

    public void UpdateMediaRatings(string title, List<double> ratings)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var ratingsJson = JsonSerializer.Serialize(ratings);
        var command = connection.CreateCommand();
        command.CommandText = "UPDATE Media SET Ratings = @ratings WHERE Title = @title";
        command.Parameters.AddWithValue("@ratings", ratingsJson);
        command.Parameters.AddWithValue("@title", title);
        command.ExecuteNonQuery();
    }


    public void UpdateMediaBorrowStatus(string title, bool isBorrowed, string? borrowedBy)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = "UPDATE Media SET IsBorrowed = @isBorrowed, BorrowedBy = @borrowedBy WHERE Title = @title";
        command.Parameters.AddWithValue("@isBorrowed", isBorrowed ? 1 : 0);
        command.Parameters.AddWithValue("@borrowedBy", borrowedBy ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@title", title);
        command.ExecuteNonQuery();
    }

    public void SaveUser(User user)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var borrowedItemsJson = user is Borrower borrower 
            ? JsonSerializer.Serialize(borrower.BorrowedItems) 
            : "[]";

        var command = connection.CreateCommand();
        command.CommandText = @"
            INSERT INTO Users (Name, Age, CPR, Role, BorrowedItems)
            VALUES (@name, @age, @cpr, @role, @borrowedItems)
        ";

        command.Parameters.AddWithValue("@name", user.Name);
        command.Parameters.AddWithValue("@age", user.Age);
        command.Parameters.AddWithValue("@cpr", user.CPR);
        command.Parameters.AddWithValue("@role", user.Role);
        command.Parameters.AddWithValue("@borrowedItems", borrowedItemsJson);

        command.ExecuteNonQuery();
    }

    public List<User> LoadAllUsers()
    {
        var userList = new List<User>();

        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM Users";

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            var name = reader.GetString(reader.GetOrdinal("Name"));
            var age = reader.GetInt32(reader.GetOrdinal("Age"));
            var cpr = reader.GetString(reader.GetOrdinal("CPR"));
            var role = reader.GetString(reader.GetOrdinal("Role"));

            User? user = role switch
            {
                "Borrower" => new Borrower(name, age, cpr),
                "Employee" => new Employee(name, age, cpr),
                "Admin" => new Admin(name, age, cpr),
                _ => null
            };

            if (user is Borrower borrower)
            {
                var borrowedItemsJson = reader.GetString(reader.GetOrdinal("BorrowedItems"));
                var borrowedItems = JsonSerializer.Deserialize<List<string>>(borrowedItemsJson) ?? new List<string>();
                foreach (var item in borrowedItems)
                {
                    borrower.BorrowItem(item);
                }
            }

            if (user != null)
            {
                userList.Add(user);
            }
        }

        return userList;
    }

    public void DeleteUser(string name)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Users WHERE Name = @name";
        command.Parameters.AddWithValue("@name", name);
        command.ExecuteNonQuery();
    }

    public void ClearAllData()
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Media; DELETE FROM Users;";
        command.ExecuteNonQuery();
    }
}

public class CsvDataLoader
{
    public List<Media> LoadMedia(string filePath)
    {
        var mediaList = new List<Media>();
        
        if (!File.Exists(filePath))
        {
            Console.WriteLine($"CSV file not found: {filePath}");
            return mediaList;
        }
        
        var lines = File.ReadAllLines(filePath);

        for (int i = 1; i < lines.Length; i++)
        {
            var fields = lines[i].Split(',');
            
            if (fields.Length < 23)
            {
                Console.WriteLine($"Skipping line {i}: insufficient fields");
                continue;
            }
            
            var type = fields[0];

            try
            {
                Media? media = type switch
                {
                    "EBook" => new EBook(
                        fields[1], fields[2], fields[4], 
                        ParseInt(fields[5]), fields[6], fields[7], ParseInt(fields[8])),
                    
                    "Movie" => new Movie(
                        fields[1], fields[3], fields[4], 
                        ParseInt(fields[5]), fields[7], ParseInt(fields[9])),
                    
                    "Song" => new Song(
                        fields[1], fields[10], fields[11], fields[4], 
                        ParseInt(fields[5]), fields[7], ParseInt(fields[9]), fields[12]),
                    
                    "VideoGame" => new VideoGame(
                        fields[1], fields[4], ParseInt(fields[5]), fields[13], fields[14]),
                    
                    "App" => new App(
                        fields[1], fields[4], ParseInt(fields[5]), 
                        fields[13], fields[14], fields[15], ParseDouble(fields[16])),
                    
                    "Podcast" => new Podcast(
                        fields[1], fields[4], ParseInt(fields[5]), 
                        fields[7], fields[20], fields[21], ParseInt(fields[22])),
                    
                    "Image" => new Image(
                        fields[1], fields[4], ParseInt(fields[5]), 
                        fields[17], fields[18], fields[19], ParseDouble(fields[16])),  // Added FileSize from field 16
                    
                    _ => null
                };

                if (media != null)
                {
                    mediaList.Add(media);
                    Console.WriteLine($"Loaded {type}: {media.Title}");  // Debug output
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error parsing line {i} ({type}): {ex.Message}");
            }
        }

        Console.WriteLine($"Total loaded: {mediaList.Count} items");
        return mediaList;
    }

    private int ParseInt(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return 0;
        return int.TryParse(value, out int result) ? result : 0;
    }

    private double ParseDouble(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return 0.0;
        return double.TryParse(value, out double result) ? result : 0.0;
    }

}
