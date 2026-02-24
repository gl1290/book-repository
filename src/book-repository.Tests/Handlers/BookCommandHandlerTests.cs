using book_repository.Handlers;
using book_repository.Services;
using NSubstitute;

namespace book_repository.Tests.Handlers;

public class BookCommandHandlerTests
{
    private readonly IBookServices _bookServices;
    private readonly IConsoleService _consoleService;

    public BookCommandHandlerTests()
    {
        _bookServices = Substitute.For<IBookServices>();
        _consoleService = Substitute.For<IConsoleService>();
    }

    [Fact]
    public void HandleAddBookCommand_ShouldAddBookToRepository()
    {
        // Arrange
        var expectedIsbn = "978-3-16-148410-0";
        var expectedTitle = "Test Book";
        var expectedAuthor = "Test Author";

        _consoleService.ReadLine().Returns("1", expectedIsbn, expectedTitle, expectedAuthor, null);

        var handler = new BookCommandHandler(_bookServices, _consoleService);
        
        // Act
        handler.Run();

        // Assert
        _bookServices.Received(1).AddBook(expectedIsbn, expectedTitle, expectedAuthor, null);
    }

    [Fact]
    public void HandleAddBookCommand_DescriptiveBook_ShouldAddBookToRepository()
    {
        // Arrange
        var expectedIsbn = "978-3-16-148410-0";
        var expectedTitle = "Test Book";
        var expectedAuthor = "Test Author";
        var expectedDescription = "Test Description";

        _consoleService.ReadLine().Returns("1", expectedIsbn, expectedTitle, expectedAuthor, expectedDescription);

        var handler = new BookCommandHandler(_bookServices, _consoleService);

        // Act
        handler.Run();

        // Assert
        _bookServices.Received(1).AddBook(expectedIsbn, expectedTitle, expectedAuthor, expectedDescription);
    }

    [Fact]
    public void HandleAddBookCommand_InvalidIsbn_ShouldRepeatIsbnInput()
    {
        // Arrange
        var invalidIsbn = "invalid-isbn";
        var expectedIsbn = "978-3-16-148410-0";
        var expectedTitle = "Test Book";
        var expectedAuthor = "Test Author";

        _consoleService.ReadLine().Returns("1", invalidIsbn, expectedIsbn, expectedTitle, expectedAuthor, null);

        var handler = new BookCommandHandler(_bookServices, _consoleService);

        // Act
        handler.Run();

        // Assert
        _bookServices.Received(1).AddBook(expectedIsbn, expectedTitle, expectedAuthor, null);
    }

    [Fact]
    public void HandleAddBookCommand_DescriptiveBook_InvalidIsbn_ShouldRepeatIsbnInput()
    {
        // Arrange
        var invalidIsbn = "invalid-isbn";
        var expectedIsbn = "978-3-16-148410-0";
        var expectedTitle = "Test Book";
        var expectedAuthor = "Test Author";
        var expectedDescription = "Test Description";

        _consoleService.ReadLine().Returns("1", invalidIsbn, expectedIsbn, expectedTitle, expectedAuthor, expectedDescription);

        var handler = new BookCommandHandler(_bookServices, _consoleService);

        // Act
        handler.Run();

        // Assert
        _bookServices.Received(1).AddBook(expectedIsbn, expectedTitle, expectedAuthor, expectedDescription);
    }

    [Fact]
    public void HandleUpdateBookCommand_ShouldUpdateBookInRepository()
    {
        // Arrange
        var expectedIsbn = "978-3-16-148410-0";
        var expectedTitle = "Updated Test Book";
        var expectedAuthor = "Updated Test Author";
        var expectedDescription = "Updated description";

        _consoleService.ReadLine().Returns("2", expectedIsbn, expectedTitle, expectedAuthor, expectedDescription);

        var handler = new BookCommandHandler(_bookServices, _consoleService);
        
        // Act
        handler.Run();

        // Assert
        _bookServices.Received(1).UpdateBook(expectedIsbn, expectedTitle, expectedAuthor, expectedDescription);
    }

    [Fact]
    public void HandleDeleteBookCommand_ShouldDeleteBookFromRepository()
    {
        // Arrange
        var expectedIsbn = "978-3-16-148410-0";

        _consoleService.ReadLine().Returns("3", expectedIsbn);

        var handler = new BookCommandHandler(_bookServices, _consoleService);
        
        // Act
        handler.Run();

        // Assert
        _bookServices.Received(1).DeleteBook(expectedIsbn);
    }

    [Fact]
    public void HandleListBooksCommand_ShouldListBooksFromRepository()
    {
        // Arrange
        _consoleService.ReadLine().Returns("4");

        var handler = new BookCommandHandler(_bookServices, _consoleService);
        
        // Act
        handler.Run();

        // Assert
        _bookServices.Received(1).GetAllBooks();
    }

    [Fact]
    public void HandleGetBookCommand_ShouldGetBookFromRepository()
    {
        // Arrange
        var expectedIsbn = "978-3-16-148410-0";

        _consoleService.ReadLine().Returns("5", expectedIsbn);

        var handler = new BookCommandHandler(_bookServices, _consoleService);
        
        // Act
        handler.Run();

        // Assert
        _bookServices.Received(1).GetBook(expectedIsbn);
    }

    [Fact]
    public void HandleExitCommand_ShouldExitApplication()
    {
        // Arrange
        _consoleService.ReadLine().Returns("6");
        var handler = new BookCommandHandler(_bookServices, _consoleService);
        
        // Act
        var result = handler.Run();

        // Assert
        Assert.Equal(-1, result);
        _consoleService.Received(1).WriteLine("Exiting the application. Goodbye!");
    }
}
