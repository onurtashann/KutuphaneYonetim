using MySqlConnector;

namespace KutuphaneYonetim.Data;

public static class Database
{
    // YOUR_MYSQL_ROOT_PASSWORD metnini kendi MySQL root parolanızla değiştirin.
    // Builder kullanımı, parolada özel karakter olduğunda bağlantı dizesini korur.
    private static readonly MySqlConnectionStringBuilder Settings = new()
    {
        Server = "localhost",
        Port = 3306,
        Database = "kutuphane_db",
        UserID = "root",
        Password = "YOUR_MYSQL_ROOT_PASSWORD"
    };

    public static MySqlConnection CreateConnection() => new(Settings.ConnectionString);
}
