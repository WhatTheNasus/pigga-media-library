//Library.cs
namespace MediaLibrary;

public class Library
{
    private List<Media> mediaItems = new List<Media>();
    private List<User> users = new List<User>();
    private DatabaseManager? dbManager;

    public void SetDatabaseManager(DatabaseManager manager)
    {
        dbManager = manager;
    }

    public void AddMedia(Media media)
    {
        mediaItems.Add(media);
        dbManager?.SaveMedia(media);
    }

    public void RemoveMedia(Media media)
    {
        mediaItems.Remove(media);
        dbManager?.DeleteMedia(media.Title);
    }

    public List<Media> GetAllMedia()
    {
        return new List<Media>(mediaItems);
    }

    public List<T> GetMediaByType<T>() where T : Media
    {
        return mediaItems.OfType<T>().ToList();
    }

    public void AddUser(User user)
    {
        users.Add(user);
        dbManager?.SaveUser(user);
    }

    public void RemoveUser(User user)
    {
        users.Remove(user);
        dbManager?.DeleteUser(user.Name);
    }

    public List<User> GetAllUsers()
    {
        return new List<User>(users);
    }

    public void UpdateMediaRatings(Media media)
    {
        dbManager?.UpdateMediaRatings(media.Title, media.GetRatings());
    }

    public void BorrowMedia(Media media, string userName)
    {
        if (media.IsBorrowed)
            throw new InvalidOperationException($"This item is already borrowed by {media.BorrowedBy}");
        
        media.IsBorrowed = true;
        media.BorrowedBy = userName;
        dbManager?.UpdateMediaBorrowStatus(media.Title, true, userName);
    }

    public void ReturnMedia(Media media, string userName)
    {
        if (!media.IsBorrowed || media.BorrowedBy != userName)
            throw new InvalidOperationException("You cannot return an item you haven't borrowed");
        
        media.IsBorrowed = false;
        media.BorrowedBy = null;
        dbManager?.UpdateMediaBorrowStatus(media.Title, false, null);
    }


    public void LoadFromDatabase(DatabaseManager manager)
    {
        mediaItems = manager.LoadAllMedia();
        users = manager.LoadAllUsers();
    }
}
