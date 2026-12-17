namespace KutuphaneYonetim.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public string Isbn { get; set; } = "";
    public int Stock { get; set; }
    public override string ToString() => $"{Title} - {Author}";
}

public class AppUser
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string Role { get; set; } = "User";
}
