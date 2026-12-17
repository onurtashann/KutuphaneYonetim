using KutuphaneYonetim.Models;

namespace KutuphaneYonetim.Controllers;

public class AuthController
{
    private readonly UserRepository users = new();
    public void Prepare() => users.EnsureAdmin();
    public AppUser? Login(string username, string password) => users.Login(username, password);
    public void Register(string username, string email, string password) => users.Register(username, email, password);
}
