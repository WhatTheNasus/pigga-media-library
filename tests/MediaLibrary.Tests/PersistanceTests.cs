using MediaLibrary;
using Xunit;

namespace MediaLibrary.Tests;

public class CsvDataLoaderTests
{
    [Fact]
    public void CsvDataLoader_LoadMedia_ThrowsException_WhenFileNotFound()
    {
        var loader = new CsvDataLoader();
        
        Assert.Throws<FileNotFoundException>(() => loader.LoadMedia("nonexistent.csv"));
    }

    [Fact]
    public void CsvDataLoader_LoadMedia_ReturnsEmptyList_WhenOnlyHeader()
    {
        var loader = new CsvDataLoader();
        var tempFile = Path.GetTempFileName();
        File.WriteAllText(tempFile, "Type,Title,Author,Director,Genre,Year");
        
        var result = loader.LoadMedia(tempFile);
        
        Assert.Empty(result);
        File.Delete(tempFile);
    }

    [Fact]
    public void CsvDataLoader_LoadMedia_ParsesEBookCorrectly()
    {
        var loader = new CsvDataLoader();
        var tempFile = Path.GetTempFileName();
        File.WriteAllText(tempFile, 
            "Type,Title,Author,Director,Genre,Year,ISBN,Language,Pages,Duration,Singer,Composer,FileType,Publisher,Platform,Version,FileSize,Resolution,FileFormat,DateTaken,Host,Guest,Episode\n" +
            "EBook,Test Book,Test Author,,Fiction,2020,123456789,English,300,,,,,,,,,,,,,,"
        );
        
        var result = loader.LoadMedia(tempFile);
        
        Assert.Single(result);
        Assert.IsType<EBook>(result[0]);
        var ebook = (EBook)result[0];
        Assert.Equal("Test Book", ebook.Title);
        Assert.Equal("Test Author", ebook.Author);
        
        File.Delete(tempFile);
    }

    [Fact]
    public void CsvDataLoader_LoadMedia_ParsesMovieCorrectly()
    {
        var loader = new CsvDataLoader();
        var tempFile = Path.GetTempFileName();
        File.WriteAllText(tempFile,
            "Type,Title,Author,Director,Genre,Year,ISBN,Language,Pages,Duration,Singer,Composer,FileType,Publisher,Platform,Version,FileSize,Resolution,FileFormat,DateTaken,Host,Guest,Episode\n" +
            "Movie,Test Movie,,Test Director,Action,2021,,English,,120,,,,,,,,,,,,,");
        
        var result = loader.LoadMedia(tempFile);
        
        Assert.Single(result);
        Assert.IsType<Movie>(result[0]);
        var movie = (Movie)result[0];
        Assert.Equal("Test Movie", movie.Title);
        Assert.Equal("Test Director", movie.Director);
        
        File.Delete(tempFile);
    }
}
