using book_repository.Models;

namespace book_repository.Services;

public interface IBookRespository
{
    void AddBook(IIsbnBook book);

    void UpdateBook(IIsbnBook book);

    void DeleteBook(string isbn);

    IIsbnBook? GetBook(string isbn);

    IEnumerable<IIsbnBook> GetAllBooks();
}
