using KutuphaneYonetim.Data;
using MySqlConnector;

namespace KutuphaneYonetim.Models;

public class BookRepository
{
    public List<Book> GetAll(string search = "")
    {
        using var con = Database.CreateConnection(); con.Open();
        using var cmd = new MySqlCommand("SELECT id,title,author,isbn,stock FROM books WHERE title LIKE @q OR author LIKE @q ORDER BY id ASC", con);
        cmd.Parameters.AddWithValue("@q", "%" + search + "%");
        using var reader = cmd.ExecuteReader(); var result = new List<Book>();
        while (reader.Read()) result.Add(new Book { Id=reader.GetInt32("id"), Title=reader.GetString("title"), Author=reader.GetString("author"), Isbn=reader.GetString("isbn"), Stock=reader.GetInt32("stock") });
        return result;
    }

    public void Save(Book book)
    {
        using var con = Database.CreateConnection(); con.Open();
        string sql = book.Id == 0
            ? "INSERT INTO books(title,author,isbn,stock) VALUES(@title,@author,@isbn,@stock)"
            : "UPDATE books SET title=@title,author=@author,isbn=@isbn,stock=@stock WHERE id=@id";
        using var cmd = new MySqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@title", book.Title); cmd.Parameters.AddWithValue("@author", book.Author);
        cmd.Parameters.AddWithValue("@isbn", book.Isbn); cmd.Parameters.AddWithValue("@stock", book.Stock);
        if (book.Id != 0) cmd.Parameters.AddWithValue("@id", book.Id);
        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var con = Database.CreateConnection(); con.Open();
        using var cmd = new MySqlCommand("DELETE FROM books WHERE id=@id", con);
        cmd.Parameters.AddWithValue("@id", id); cmd.ExecuteNonQuery();
    }
}
