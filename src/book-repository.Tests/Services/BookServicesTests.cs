using book_repository.Models;
using book_repository.Services;
using NSubstitute;

namespace book_repository.Tests.Services;

public class BookServicesTests
{
    private readonly IBookRespository _bookRespository;

    public BookServicesTests()
    {
        _bookRespository = Substitute.For<IBookRespository>();
    }

    [Theory]
    [InlineData("978-3-16-148410-0", "978-3-16-148410-0")]
    [InlineData("9783161484100", "978-3-16-148410-0")]
    public void AddBook_ShouldAddBookToRepository(string actualIsbn, string expectedIsbn)
    {
        // Arrange
        var expectedTitle = "Test Book";
        var expectedAuthor = "Test Author";
        var bookServices = new BookServices(_bookRespository);

        // Act
        bookServices.AddBook(actualIsbn, expectedTitle, expectedAuthor);

        // Assert
        _bookRespository.Received(1).AddBook(Arg.Is<Book>(b =>
            b.Isbn == expectedIsbn &&
            b.Title == expectedTitle &&
            b.Author == expectedAuthor
        ));
    }

    [Theory]
    [InlineData("978-3-16-148410-0", "978-3-16-148410-0")]
    [InlineData("9783161484100", "978-3-16-148410-0")]
    public void AddBook_DescriptiveBook_ShouldAddBookToRepository(string actualIsbn, string expectedIsbn)
    {
        // Arrange
        var expectedTitle = "Test Book";
        var expectedAuthor = "Test Author";
        var expectedDescription = "Test description";
        var bookServices = new BookServices(_bookRespository);

        // Act
        bookServices.AddBook(actualIsbn, expectedTitle, expectedAuthor, expectedDescription);

        // Assert
        _bookRespository.Received(1).AddBook(Arg.Is<DescriptiveBook>(b =>
            b.Isbn == expectedIsbn &&
            b.Title == expectedTitle &&
            b.Author == expectedAuthor &&
            b.Description == expectedDescription
        ));
    }

    [Fact]
    public void AddBook_ShouldThrowException_WhenBookWithSameIsbnExists()
    {
        // Arrange
        var expectedIsbn = "978-3-16-148410-0";
        var bookServices = new BookServices(_bookRespository);

        _bookRespository.When(r => r.AddBook(Arg.Any<Book>())).Do(call =>
        {
            var book = call.Arg<Book>();
            if (book.Isbn == expectedIsbn)
            {
                throw new ArgumentException($"A book with ISBN {expectedIsbn} already exists.");
            }
        });

        // Act & Assert
        Assert.Throws<ArgumentException>(() => bookServices.AddBook(expectedIsbn, "Test Book", "Test Author"));
    }

    [Fact]
    public void AddBook_ShouldThrowException_WhenIsbnIsInvalid()
    {
        // Arrange
        var invalidIsbn = "invalid-isbn";
        var bookServices = new BookServices(_bookRespository);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => bookServices.AddBook(invalidIsbn, "Test Book", "Test Author"));
    }

    [Fact]
    public void AddBook_ShouldThrowException_WhenTitleIsEmpty()
    {
        // Arrange
        var validIsbn = "978-3-16-148410-0";
        var bookServices = new BookServices(_bookRespository);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => bookServices.AddBook(validIsbn, "", "Test Author"));
    }

    [Fact]
    public void AddBook_ShouldThrowException_WhenAuthorIsEmpty()
    {
        // Arrange
        var validIsbn = "978-3-16-148410-0";
        var bookServices = new BookServices(_bookRespository);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => bookServices.AddBook(validIsbn, "Test Book", ""));
    }

    [Fact]
    public void UpdateBook_ShouldUpdateBookInRepository()
    {
        // Arrange
        var expectedIsbn = "978-3-16-148410-0";
        var expectedTitle = "Updated Test Book";
        var expectedAuthor = "Updated Test Author";
        var bookServices = new BookServices(_bookRespository);
        // Act
        bookServices.UpdateBook(expectedIsbn, expectedTitle, expectedAuthor, null);
        // Assert
        _bookRespository.Received(1).UpdateBook(Arg.Is<Book>(b =>
            b.Isbn == expectedIsbn &&
            b.Title == expectedTitle &&
            b.Author == expectedAuthor
        ));
    }

    [Fact]
    public void UpdateBook_DescriptiveBook_ShouldUpdateBookInRepository()
    {
        // Arrange
        var expectedIsbn = "978-3-16-148410-0";
        var expectedTitle = "Updated Test Book";
        var expectedAuthor = "Updated Test Author";
        var expectedDescription = "Updated description";
        var bookServices = new BookServices(_bookRespository);

        // Act
        bookServices.UpdateBook(expectedIsbn, expectedTitle, expectedAuthor, expectedDescription);

        // Assert
        _bookRespository.Received(1).UpdateBook(Arg.Is<DescriptiveBook>(b =>
            b.Isbn == expectedIsbn &&
            b.Title == expectedTitle &&
            b.Author == expectedAuthor &&
            b.Description == expectedDescription
        ));
    }

    [Fact]
    public void UpdateBook_ShouldUpdateSanitisedIsbnBookInRepository()
    {
        // Arrange
        var sanitisedIsbn = "978-3-16-148410-0";
        var expectedIsbn = "9783161484100";
        var expectedTitle = "Updated Test Book";
        var expectedAuthor = "Updated Test Author";
        var bookServices = new BookServices(_bookRespository);
        // Act
        bookServices.UpdateBook(expectedIsbn, expectedTitle, expectedAuthor, null);
        // Assert
        _bookRespository.Received(1).UpdateBook(Arg.Is<Book>(b =>
            b.Isbn == sanitisedIsbn &&
            b.Title == expectedTitle &&
            b.Author == expectedAuthor
        ));
    }

    [Fact]
    public void UpdateBook_DescriptiveBook_ShouldUpdateSanitisedIsbnBookInRepository()
    {
        // Arrange
        var sanitisedIsbn = "978-3-16-148410-0";
        var expectedIsbn = "9783161484100";
        var expectedTitle = "Updated Test Book";
        var expectedAuthor = "Updated Test Author";
        var expectedDescription = "Updated description";
        var bookServices = new BookServices(_bookRespository);

        // Act
        bookServices.UpdateBook(expectedIsbn, expectedTitle, expectedAuthor, expectedDescription);

        // Assert
        _bookRespository.Received(1).UpdateBook(Arg.Is<DescriptiveBook>(b =>
            b.Isbn == sanitisedIsbn &&
            b.Title == expectedTitle &&
            b.Author == expectedAuthor &&
            b.Description == expectedDescription
        ));
    }

    [Fact]
    public void UpdateBook_ShouldThrowException_WhenBookDoesNotExist()
    {
        // Arrange
        var expectedIsbn = "978-3-16-148410-0";
        var bookServices = new BookServices(_bookRespository);
        _bookRespository.When(r => r.UpdateBook(Arg.Any<Book>())).Do(call =>
        {
            var book = call.Arg<Book>();
            throw new KeyNotFoundException($"No book found with ISBN {book.Isbn}.");
        });

        // Act & Assert
        Assert.Throws<KeyNotFoundException>(() => bookServices.UpdateBook(expectedIsbn, "Test Book", "Test Author", null));
    }

    [Fact]
    public void UpdateBook_ShouldThrowException_WhenIsbnIsInvalid()
    {
        // Arrange
        var invalidIsbn = "invalid-isbn";
        var bookServices = new BookServices(_bookRespository);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => bookServices.UpdateBook(invalidIsbn, "Test Book", "Test Author", null));
    }

    [Fact]
    public void UpdateBook_ShouldThrowException_WhenTitleIsEmpty()
    {
        // Arrange
        var validIsbn = "978-3-16-148410-0";
        var bookServices = new BookServices(_bookRespository);
        // Act & Assert
        Assert.Throws<ArgumentException>(() => bookServices.UpdateBook(validIsbn, "", "Test Author", null));
    }

    [Fact]
    public void UpdateBook_ShouldThrowException_WhenAuthorIsEmpty()
    {
        // Arrange
        var validIsbn = "978-3-16-148410-0";
        var bookServices = new BookServices(_bookRespository);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => bookServices.UpdateBook(validIsbn, "Test Book", "", null));
    }

    [Fact]
    public void GetBook_ShouldReturnBookFromRepository()
    {
        // Arrange
        var expectedIsbn = "978-3-16-148410-0";
        var expectedBook = new Book
        { 
            Isbn = expectedIsbn,
            Author = "Test Author", 
            Title = "Test Book" 
        };
        var bookServices = new BookServices(_bookRespository);
        _bookRespository.GetBook(expectedIsbn).Returns(expectedBook);

        // Act
        var result = bookServices.GetBook(expectedIsbn);

        // Assert
        Assert.Equal(expectedBook, result);
    }

    [Fact]
    public void GetBook_ShouldThrowException_WhenIsbnIsInvalid()
    {
        // Arrange
        var invalidIsbn = "invalid-isbn";
        var bookServices = new BookServices(_bookRespository);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => bookServices.GetBook(invalidIsbn));
    }

    [Fact]
    public void GetBook_ShouldReturnNull_WhenBookDoesNotExist()
    {
        // Arrange
        var expectedIsbn = "978-3-16-148410-0";
        var bookServices = new BookServices(_bookRespository);
        _bookRespository.GetBook(expectedIsbn).Returns((IIsbnBook?)null);

        // Act
        var result = bookServices.GetBook(expectedIsbn);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void GetAllBooks_ShouldReturnAllBooksFromRepository()
    {
        // Arrange
        var expectedBooks = new List<IIsbnBook>
        {
            new Book { Isbn = "978-3-16-148410-0", Author = "Test Author 1", Title = "Test Book 1" },
            new Book { Isbn = "978-1-23-456789-7", Author = "Test Author 2", Title = "Test Book 2" }
        };
        var bookServices = new BookServices(_bookRespository);
        _bookRespository.GetAllBooks().Returns(expectedBooks);

        // Act
        var result = bookServices.GetAllBooks();

        // Assert
        Assert.Equivalent(expectedBooks, result);
    }

    [Fact]
    public void DeleteBook_ShouldDeleteBookFromRepository()
    {
        // Arrange
        var expectedIsbn = "978-3-16-148410-0";
        var bookServices = new BookServices(_bookRespository);

        // Act
        bookServices.DeleteBook(expectedIsbn);

        // Assert
        _bookRespository.Received(1).DeleteBook(expectedIsbn);
    }

    [Fact]
    public void DeleteBook_ShouldThrowException_WhenIsbnIsInvalid()
    {
        // Arrange
        var invalidIsbn = "invalid-isbn";
        var bookServices = new BookServices(_bookRespository);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => bookServices.DeleteBook(invalidIsbn));
    }

    [Fact]
    public void DeleteBook_ShouldThrowException_WhenBookDoesNotExist()
    {
        // Arrange
        var expectedIsbn = "978-3-16-148410-0";
        var bookServices = new BookServices(_bookRespository);
        _bookRespository.When(r => r.DeleteBook(expectedIsbn)).Do(call =>
        {
            throw new KeyNotFoundException($"No book found with ISBN {expectedIsbn}.");
        });

        // Act & Assert
        Assert.Throws<KeyNotFoundException>(() => bookServices.DeleteBook(expectedIsbn));
    }
}
