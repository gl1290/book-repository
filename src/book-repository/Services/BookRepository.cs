using book_repository.Helpers;
using book_repository.Models;

namespace book_repository.Services;

public class BookRepository : IBookRespository
{
    private readonly IDictionary<string, IIsbnBook> _books = new Dictionary<string, IIsbnBook>();

    public void AddBook(IIsbnBook book)
    {
        var id = GetId(book.Isbn);

        if (_books.ContainsKey(id))
        {
            throw new ArgumentException($"A book with ISBN {book.Isbn} already exists.");
        }

        _books.Add(id, book);
    }

    public void UpdateBook(IIsbnBook book)
    {
        var id = GetId(book.Isbn);

        if (!_books.ContainsKey(id))
        {
            throw new KeyNotFoundException($"No book found with ISBN {book.Isbn}.");
        }

        _books[id] = book;
    }

    public void DeleteBook(string isbn)
    {
        var id = GetId(isbn);

        if (!_books.ContainsKey(id))
        {
            throw new KeyNotFoundException($"No book found with ISBN {isbn}.");
        }

        _books.Remove(id);
    }

    public IIsbnBook? GetBook(string isbn)
    {
        var id = GetId(isbn);

        if (_books.TryGetValue(id, out var book))
        {
            return book;
        }

        return null;
    }

    public IEnumerable<IIsbnBook> GetAllBooks()
    {
        return _books.Values;
    }

    /// <summary>
    /// Create ID to use in dictionary.
    /// </summary>
    /// <param name="isbn"></param>
    /// <returns></returns>
    private string GetId(string isbn)
    {
        return IsbnUtility.StripIsbn(isbn);
    }
}
