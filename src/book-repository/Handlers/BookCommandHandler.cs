using book_repository.Helpers;
using book_repository.Services;
using System.Threading;

namespace book_repository.Handlers;

public class BookCommandHandler : ICommandHandler
{
    private readonly IBookServices _bookServices;
    private readonly IConsoleService _consoleService;

    public BookCommandHandler(IBookServices bookServices, IConsoleService consoleService)
    {
        _bookServices = bookServices;
        _consoleService = consoleService;
    }

    public int Run()
    {
        int? mainMenuOption = null;
        do
        {
            mainMenuOption = RunMainMenu();
        } while (mainMenuOption == null);

        switch (mainMenuOption)
        {
            case 1:
                HandleAddBookPrompt();
                break;
            case 2:
                HandleUpdateBookPrompt();
                break;
            case 3:
                HandleDeleteBookPrompt();
                break;
            case 4:
                HandleListBooksPrompt();
                break;
            case 5:
                HandleGetBookPrompt();
                break;
            case 6:
                _consoleService.WriteLine("Exiting the application. Goodbye!");
                return -1;
        }

        return 0;
    }

    private int? RunMainMenu()
    {
        var prompts = new List<string>
        {
            "1. Add a new book",
            "2. Update an existing book",
            "3. Delete abook",
            "4. List all books",
            "5. View details of a specific book",
            "6. Exit"
        };

        _consoleService.WriteLine("Please select an option: ");
        foreach (var prompt in prompts)
        {
            _consoleService.WriteLine(prompt);
        }

        var response = AcceptUserInput("Please select an option: ");

        if (int.TryParse(response, out var option) && IsMainMenuOption(option, prompts.Count))
        {
            return option;
        }

        return null;
    }

    private bool IsMainMenuOption(int option, int maxOption)
    {
        if (option < 1 || option > maxOption)
        {
            _consoleService.WriteLine($"Invalid option. Please enter a number between 1 and {maxOption}.");
            return false;
        }
        return true;
    }

    #region Handlers for each menu option

    private void HandleAddBookPrompt()
    {
        var bookDetails = GetBookDetailsFromUser();

        try
        {
            _bookServices.AddBook(bookDetails.Isbn, bookDetails.Title, bookDetails.Author, bookDetails.Description);
        }
        catch (ArgumentException ex)
        {            
            _consoleService.WriteLine($"Error adding book: {ex.Message}");
        }
    }

    private void HandleUpdateBookPrompt()
    {
        var bookDetails = GetBookDetailsFromUser();

        try
        {
            _bookServices.UpdateBook(bookDetails.Isbn, bookDetails.Title, bookDetails.Author, bookDetails.Description);
        }
        catch (ArgumentException ex)
        {
            _consoleService.WriteLine($"Invalid input was entered: {ex.Message}");
        }
        catch (KeyNotFoundException ex)
        {
            _consoleService.WriteLine($"ISBN was not found: {ex.Message}");
        }
    }


    private void HandleDeleteBookPrompt()
    {
        string? isbn;
        do
        {
            isbn = GetIsbnFromUser();
        } while (string.IsNullOrWhiteSpace(isbn));

        try
        {
            _bookServices.DeleteBook(isbn);
        }
        catch (ArgumentException ex)
        {
            _consoleService.WriteLine($"Invalid input was entered: {ex.Message}");
        }
        catch (KeyNotFoundException ex)
        {
            _consoleService.WriteLine($"ISBN was not found: {ex.Message}");
        }
    }

    private void HandleGetBookPrompt()
    {
        string isbn;
        do
        {
            isbn = GetIsbnFromUser();
        } while (string.IsNullOrWhiteSpace(isbn));

        try
        {
            var book = _bookServices.GetBook(isbn);

            if (book == null)
            {
                _consoleService.WriteLine($"Book with ISBN {isbn} not found.");
            }
            else
            {
                _consoleService.WriteLine(book.GetPrintableDetails());
            }
        }
        catch (ArgumentException ex)
        {
            _consoleService.WriteLine($"Invalid input was entered: {ex.Message}");
        }
    }

    private void HandleListBooksPrompt()
    {
        var books = _bookServices.GetAllBooks();

        if (!books.Any())
        {
            _consoleService.WriteLine("No books found.");
        }
        else
        {
            foreach (var book in books)
            {
                _consoleService.WriteLine(book.GetPrintableDetails());
            }
        }
    }

    #endregion

    #region Input accepting utility methods

    private (string Isbn, string Title, string Author, string? Description) GetBookDetailsFromUser()
    {
        string isbn, title, author;

        do
        {
            isbn = GetIsbnFromUser();
        } while (string.IsNullOrWhiteSpace(isbn));

        do
        {
            title = AcceptUserInput("Enter the title of the book: ") ?? string.Empty;
        } while (string.IsNullOrWhiteSpace(title));

        do
        {
            author = AcceptUserInput("Enter the author of the book: ") ?? string.Empty;
        } while (string.IsNullOrWhiteSpace(author));

        var description = AcceptUserInput("Enter the description of the book (optional): ");

        return (Isbn: isbn, Title: title, Author: author, Description: description);
    }

    private string GetIsbnFromUser()
    {
        var isbn = AcceptUserInput("Enter the ISBN of the book: ") ?? string.Empty;
        if (!IsbnUtility.IsValidIsbn(isbn))
        {
            _consoleService.WriteLine("Invalid ISBN format. Please enter a valid ISBN.");
            return string.Empty;
        }

        return isbn;
    }

    private string? AcceptUserInput(string prompt)
    {
        _consoleService.Write(prompt);
        return _consoleService.ReadLine();
    }

    #endregion
}
