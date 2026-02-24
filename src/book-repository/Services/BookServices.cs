using book_repository.Helpers;
using book_repository.Models;

namespace book_repository.Services;

public class BookServices : IBookServices
{
    private readonly IBookRespository _bookRespository;

    public BookServices(IBookRespository bookRespository) 
    { 
        _bookRespository = bookRespository;
    }

    public void AddBook(string isbn, string title, string author, string? description = null)
    {
        if (!IsbnUtility.IsValidIsbn(isbn))
        {
            throw new ArgumentException("Invalid ISBN format.");
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Title cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(author))
        {
            throw new ArgumentException("Author cannot be empty.");
        }

        var book = InstantiateBook(isbn, title, author, description);

        _bookRespository.AddBook(book);
    }

    public void DeleteBook(string isbn)
    {
        if (!IsbnUtility.IsValidIsbn(isbn))
        {
            throw new ArgumentException("Invalid ISBN format.");
        }

        _bookRespository.DeleteBook(isbn);
    }

    public IIsbnBook? GetBook(string isbn)
    {
        if (!IsbnUtility.IsValidIsbn(isbn))
        {
            throw new ArgumentException("Invalid ISBN format.");
        }

        return _bookRespository.GetBook(isbn);
    }

    public void UpdateBook(string isbn, string title, string author, string? description)
    {
        if (!IsbnUtility.IsValidIsbn(isbn))
        {
            throw new ArgumentException("Invalid ISBN format.");
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Title cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(author))
        {
            throw new ArgumentException("Author cannot be empty.");
        }

        var book = InstantiateBook(isbn, title, author, description);

        _bookRespository.UpdateBook(book);
    }

    public IEnumerable<IIsbnBook> GetAllBooks()
    {
        return _bookRespository.GetAllBooks();
    }

    private IIsbnBook InstantiateBook(string isbn, string title, string author, string? description)
    {
        // While the repository will already handle isbn formatting for store, my personal preference is to push in clean, sanitised and valid ISBN into the store.
        var sanitizedIsbn = IsbnUtility.FormatIsbn(isbn);

        if (string.IsNullOrWhiteSpace(description))
        {
            return new Book
            {
                Isbn = sanitizedIsbn,
                Author = author,
                Title = title
            };
        }
        else
        {
            return new DescriptiveBook
            {
                Isbn = sanitizedIsbn,
                Author = author,
                Title = title,
                Description = description
            };
        }
    }
}
