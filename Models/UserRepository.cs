using KutuphaneYonetim.Data;
using KutuphaneYonetim.Services;
using MySqlConnector;

namespace KutuphaneYonetim.Models;

public class UserRepository
{
    public AppUser? Login(string username, string password)
    {
        using var con = Database.CreateConnection(); con.Open();
        using var cmd = new MySqlCommand("SELECT id,username,password_hash,role FROM users WHERE username=@u", con);
        cmd.Parameters.AddWithValue("@u", username);
        using var r = cmd.ExecuteReader();
        if (!r.Read() || !PasswordService.Verify(password, r.GetString("password_hash"))) return null;
        return new AppUser { Id=r.GetInt32("id"), Username=r.GetString("username"), Role=r.GetString("role") };
    }

    public void Register(string username, string email, string password)
    {
        using var con = Database.CreateConnection(); con.Open();
        using (var checkName = new MySqlCommand("SELECT COUNT(*) FROM users WHERE username=@u", con))
        {
            checkName.Parameters.AddWithValue("@u", username);
            if (Convert.ToInt32(checkName.ExecuteScalar()) > 0)
                throw new InvalidOperationException("Bu kullanıcı adı zaten kayıtlı.");
        }
        using (var checkEmail = new MySqlCommand("SELECT COUNT(*) FROM users WHERE email=@e", con))
        {
            checkEmail.Parameters.AddWithValue("@e", email);
            if (Convert.ToInt32(checkEmail.ExecuteScalar()) > 0)
                throw new InvalidOperationException("Bu e-posta adresi zaten kayıtlı.");
        }

        try
        {
            using var cmd = new MySqlCommand("INSERT INTO users(username,email,password_hash,role) VALUES(@u,@e,@p,'User')", con);
            cmd.Parameters.AddWithValue("@u", username); cmd.Parameters.AddWithValue("@e", email); cmd.Parameters.AddWithValue("@p", PasswordService.Hash(password)); cmd.ExecuteNonQuery();
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            throw new InvalidOperationException("Bu kullanıcı adı veya e-posta adresi zaten kayıtlı.", ex);
        }
    }

    public void EnsureAdmin()
    {
        using var con = Database.CreateConnection(); con.Open();
        using var check = new MySqlCommand("SELECT COUNT(*) FROM users", con);
        if (Convert.ToInt32(check.ExecuteScalar()) == 0)
        {
            using var add = new MySqlCommand("INSERT INTO users(username,email,password_hash,role) VALUES('admin','admin@kutuphane.local',@p,'Admin')", con);
            add.Parameters.AddWithValue("@p", PasswordService.Hash("Admin123!")); add.ExecuteNonQuery();
        }
    }
}
