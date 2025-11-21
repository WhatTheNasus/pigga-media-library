//Interfaces.cs
namespace MediaLibrary;

public interface IDownloadable
{
    void Download();
}

public interface IPlayable
{
    void Play();
}

public interface IRatable
{
    double AverageRating { get; }
    void AddRating(double rating, string userName);
    List<double> GetRatings();
}

public interface IViewable
{
    void View();
}
