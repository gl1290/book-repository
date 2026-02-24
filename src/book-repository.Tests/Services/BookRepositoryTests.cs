using book_repository.Models;
using book_repository.Services;

namespace book_repository.Tests.Services;

public class BookRepositoryTests
{
    [Fact]
    public void AddBook_ShouldAddBookToRepository()
    {
        // Arrange
        var expectedIsbn = "978-3-16-148410-0";
        var expectedTitle = "Test Book";
        var expectedAuthor = "Test Author";

        var repository = new BookRepository();
        var book = new Book { Isbn = expectedIsbn, Title = expectedTitle, Author = expectedAuthor };
        // Act
        repository.AddBook(book);

        // Assert
        var retrievedBook = repository.GetBook(expectedIsbn) as Book;

        Assert.NotNull(retrievedBook);
        Assert.Equal(expectedTitle, retrievedBook.Title);
        Assert.Equal(expectedAuthor, retrievedBook.Author);
    }

    [Fact]
    public void AddDescriptiveBook_ShouldAddBookToRepository()
    {
        // Arrange
        var expectedIsbn = "978-3-16-148410-0";
        var expectedTitle = "Test Book";
        var expectedAuthor = "Test Author";
        var expectedDescription = "Test description";

        var repository = new BookRepository();
        var book = new DescriptiveBook { Isbn = expectedIsbn, Title = expectedTitle, Author = expectedAuthor, Description = expectedDescription };
        // Act
        repository.AddBook(book);

        // Assert
        var retrievedBook = repository.GetBook(expectedIsbn) as DescriptiveBook;

        Assert.NotNull(retrievedBook);
        Assert.Equal(expectedTitle, retrievedBook.Title);
        Assert.Equal(expectedAuthor, retrievedBook.Author);
        Assert.Equal(expectedDescription, retrievedBook.Description);
    }

    [Fact]
    public void AddBook_ShouldThrowException_WhenBookWithSameIsbnExists()
    {
        // Arrange
        var expectedIsbn = "978-3-16-148410-0";
        var repository = new BookRepository();
        var book1 = new Book { Isbn = expectedIsbn, Title = "Test Book 1", Author = "Test Author 1" };
        var book2 = new Book { Isbn = expectedIsbn, Title = "Test Book 2", Author = "Test Author 2" };

        // Act
        repository.AddBook(book1);
        var exception = Assert.Throws<ArgumentException>(() => repository.AddBook(book2));

        // Assert
        Assert.Equal($"A book with ISBN {expectedIsbn} already exists.", exception.Message);
    }

    [Fact]
    public void UpdateBook_ShouldUpdateExistingBook()
    {
        // Arrange
        var expectedIsbn = "978-3-16-148410-0";
        var repository = new BookRepository();
        var book = new Book { Isbn = expectedIsbn, Title = "Test Book", Author = "Test Author" };
        repository.AddBook(book);

        var updatedTitle = "Updated Title";
        var updatedAuthor = "Updated Author";
        // Act
        var updatedBook = new Book { Isbn = expectedIsbn, Title = updatedTitle, Author = updatedAuthor };
        repository.UpdateBook(updatedBook);

        // Assert
        var retrievedBook = repository.GetBook(expectedIsbn) as Book;
        Assert.NotNull(retrievedBook);
        Assert.Equal(updatedTitle, retrievedBook.Title);
        Assert.Equal(updatedAuthor, retrievedBook.Author);
    }

    [Fact]
    public void UpdateBook_ToDescriptionBook_ShouldUpdateExistingBook()
    {
        // Arrange
        var expectedIsbn = "978-3-16-148410-0";
        var repository = new BookRepository();
        var book = new DescriptiveBook { Isbn = expectedIsbn, Title = "Test Book", Author = "Test Author", Description = "Test Description" };
        repository.AddBook(book);

        var updatedTitle = "Updated Title";
        var updatedAuthor = "Updated Author";
        var updatedDescription = "Updated Description";

        // Act
        var updatedBook = new DescriptiveBook { Isbn = expectedIsbn, Title = updatedTitle, Author = updatedAuthor, Description = updatedDescription };
        repository.UpdateBook(updatedBook);

        // Assert
        var retrievedBook = repository.GetBook(expectedIsbn) as DescriptiveBook;
        Assert.NotNull(retrievedBook);
        Assert.Equal(updatedTitle, retrievedBook.Title);
        Assert.Equal(updatedAuthor, retrievedBook.Author);
        Assert.Equal(updatedDescription, retrievedBook.Description);
    }

    [Fact]
    public void UpdateBook_ShouldThrowException_WhenBookDoesNotExist()
    {
        // Arrange
        var expectedIsbn = "978-3-16-148410-0";
        var repository = new BookRepository();
        var updatedBook = new Book { Isbn = expectedIsbn, Title = "Updated Title", Author = "Updated Author" };

        // Act
        var exception = Assert.Throws<KeyNotFoundException>(() => repository.UpdateBook(updatedBook));

        // Assert
        Assert.Equal($"No book found with ISBN {expectedIsbn}.", exception.Message);
    }

    [Fact]
    public void DeleteBook_ShouldRemoveBookFromRepository()
    {
        // Arrange
        var expectedIsbn = "978-3-16-148410-0";
        var repository = new BookRepository();
        var book = new Book { Isbn = expectedIsbn, Title = "Test Book", Author = "Test Author" };
        repository.AddBook(book);

        // Act
        repository.DeleteBook(expectedIsbn);

        // Assert
        var retrievedBook = repository.GetBook(expectedIsbn);
        Assert.Null(retrievedBook);
    }

    [Fact]
    public void DeleteBook_ShouldThrowException_WhenBookDoesNotExist()
    {
        // Arrange
        var expectedIsbn = "978-3-16-148410-0";
        var repository = new BookRepository();

        // Act
        var exception = Assert.Throws<KeyNotFoundException>(() => repository.DeleteBook(expectedIsbn));

        // Assert
        Assert.Equal($"No book found with ISBN {expectedIsbn}.", exception.Message);
    }

    [Fact]
    public void GetBook_ShouldReturnNull_WhenBookDoesNotExist()
    {
        // Arrange
        var expectedIsbn = "978-3-16-148410-0";
        var repository = new BookRepository();
        // Act
        var retrievedBook = repository.GetBook(expectedIsbn);
        // Assert
        Assert.Null(retrievedBook);
    }

    [Fact]
    // A little bit redundant but good to establish that the GetBook method works as expected when the book exists in the repository.
    public void GetBook_ShouldReturnBook_WhenBookExists()
    {
        // Arrange
        var expectedIsbn = "978-3-16-148410-0";
        var expectedTitle = "Test Book";
        var expectedAuthor = "Test Author";
        var repository = new BookRepository();
        var book = new Book { Isbn = expectedIsbn, Title = expectedTitle, Author = expectedAuthor };
        repository.AddBook(book);

        // Act
        var retrievedBook = repository.GetBook(expectedIsbn) as Book;

        // Assert
        Assert.NotNull(retrievedBook);
        Assert.Equal(expectedTitle, retrievedBook.Title);
        Assert.Equal(expectedAuthor, retrievedBook.Author);
    }
}
