using book_repository.Models;

namespace book_repository.Services;

public interface IBookServices
{
    void AddBook(string isbn, string title, string author, string? description);

    void UpdateBook(string isbn, string title, string author, string? description);

    void DeleteBook(string isbn);

    IIsbnBook? GetBook(string isbn);

    IEnumerable<IIsbnBook> GetAllBooks();
}
