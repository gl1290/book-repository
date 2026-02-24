namespace book_repository.Services;

public interface IConsoleService
{
    void Write(string message);

    void WriteLine();

    void WriteLine(string message);

    string? ReadLine();
}
