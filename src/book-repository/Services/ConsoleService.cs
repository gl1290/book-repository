namespace book_repository.Services;

public class ConsoleService : IConsoleService
{
    public void Write(string message) => Console.Write(message);

    public void WriteLine() => Console.WriteLine();

    public void WriteLine(string message) => Console.WriteLine(message);
    
    public string? ReadLine() => Console.ReadLine();
}
