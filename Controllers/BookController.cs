using KutuphaneYonetim.Models;

namespace KutuphaneYonetim.Controllers;

public class BookController
{
    private readonly BookRepository books = new();
    public List<Book> List(string search = "") => books.GetAll(search);
    public void Save(Book book, AppUser user)
    {
        if (user.Role != "Admin") throw new UnauthorizedAccessException("Bu işlem yalnızca yöneticiye açıktır.");
        if (string.IsNullOrWhiteSpace(book.Title) || string.IsNullOrWhiteSpace(book.Author)) throw new ArgumentException("Kitap adı ve yazar zorunludur.");
        if (book.Stock < 0) throw new ArgumentException("Stok eksi olamaz.");
        books.Save(book);
    }
    public void Delete(int id, AppUser user)
    {
        if (user.Role != "Admin") throw new UnauthorizedAccessException("Bu işlem yalnızca yöneticiye açıktır.");
        if (id <= 0) throw new ArgumentException("Önce listeden bir kitap seçin.");
        books.Delete(id);
    }
}
