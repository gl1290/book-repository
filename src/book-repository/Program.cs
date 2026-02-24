using book_repository.Handlers;
using book_repository.Services;
using Microsoft.Extensions.DependencyInjection;

namespace book_reposistory;

public class Program
{
    public static void Main(string[] args)
    {
        var serviceProvider = SetUpServices();

        var handler = serviceProvider.GetRequiredService<ICommandHandler>();

        CancellationTokenSource cts = new CancellationTokenSource();

        while (!cts.Token.IsCancellationRequested)
        {
            var response = handler.Run();
            if (response == -1)
            {
                cts.Cancel();
            }
        }
    }

    private static IServiceProvider SetUpServices()
    {
        var services = new ServiceCollection();

        services.AddSingleton<IConsoleService, ConsoleService>();
        services.AddSingleton<IBookRespository, BookRepository>();
        services.AddSingleton<IBookServices, BookServices>();
        services.AddSingleton<ICommandHandler, BookCommandHandler>();

        var serviceProvider = services.BuildServiceProvider();

        return serviceProvider;
    }
}