# isbn-checker

A small .NET 8 library and CLI sample to add and look up book metadata by ISBN.

## Features

- Do basic validationg of ISBN-13. No complex validations are added except for 13 digit checking and basic regex.
- Simple book repository and command handler sample.
- Unit tests covering utilities and handlers.

## Prerequisites

- .NET 8 SDK

## Run

- Run from Visual Studio or run ".\book-repository.exe" from .\src\book-repository\bin\Debug\net8.0

## Project layout and design decision
### book-repository
- Aside from utility class and `Program.cs`, all methods will have accompanying interface which will be used to inject into the dependency as required. Classes not conforming with this will have rationale written in the individual descriptions.
- As per usual, using interfaces allows loose coupling and easier testing.
- I've kept the presentation layer, service layer and repository layer separate to clearly separate the responsibilities each layers would need to perform.

- `Program.cs`
	- The usual entry point into a console application.
	- This class is responsible solely for start up related activities - dependency injection, cancellation management and triggering the handler.
	- I have considered using more full implementation of `Host.CreateDefaultBuilder`. However, I felt that with current set of requirements, it added no real value while adding to the effort. The primary benefits of using `Host.CreateDefaultBuilder` in console applications would have been lifetime management, configuration loading, logging and dependency injection. However, considering the simplicity of the application itself, lifetime management and configuration loading would have not provided any benefit. While logging was tempting, there wasn't much to log as exception has been made to bubble up to either handled exceptions or cause a critical failure that would shut the application down. Dependency injection on the other hand could be easily provided by `Microsoft.Extensions.DependencyInjection` instead of requiring full host solution thus implemented in current fashion.
	- I did want to make sure Cancellation token was added so I personally can exit out of the process at any time without resorting to either closing the command prompt or typing everything out until Exit option is available.

- `Handlers\BookCommandHandler.cs`
	- Implements `ICommandHandler` interface
	- This is the presentation layer of the application.
	- This class is solely responsible for I/O operation of the entire application. No other classes (apart from issuance of cancellation tokens) should concern itself with I/O such that this method can be replaced easily with other implementation to revamp the look and feel of the application.
	- Do note that I have separated the actual input and output to `ConsoleService.cs`. The sole reason for this was to make `BookCommandHandler.cs` testable by `nSubstitute` as there is no reasonable way to test raw `Console.Read*` or `Console.Write*`.
	- I have also decided to keep the Cancellation token loop outside of this method and in `Program.cs`. This is because it keeps this method more focused on handling individual interaction between user and the application as well as keeping the presentation layer more cleanly testable.
	- One decision made as personal preference was to apply `IsbnUtility.IsValidIsbn` in both presentation layer and service layer. The rationale for applying this method in this class was so that user may be notified immediately when invalid ISBN is entered.
	- Note that this layer is ultimately responsible for exception handling. In case of problematic inputs bubbling up from either service layer or data layer, I have opted to allow the process to continue after displaying the appropriate message on screen. However, any unexpected and unhandled exception will cause the application to exit.

- `Helpers\IsbnUtility.cs`
	- This is a static helper class that can be called anywhere.
	- This helper class is responsible for checking and providing formatting for ISBN 13 string. 
	- I wanted to keep this as static helper class because it does not need to keep any states nor depend on any other services while having ability to be called anywhere needed.

- `Services\BookServices.cs`
	- Implements `IBookServices` interface
	- This is the service layer connecting the presentation layer and the data layer.
	- This service class was implemented such that there is a clear decoupling from implementation of the presentation layer and data layer.
	- This service class would implement its own set of validations to transformations. As such it would parse the input into appropriate concrete class namely `Book` and `DescriptiveBook` after applying the required validations. Do note that purpose of this validation is different from validations in either the presentation layer or data layer. Presentation layer validation is responsible for validating input for the purposes of providing feedback to the users while data layer validations are to maintain correctness of the data store. This layer's validation was to validate that the input matches the business requirements.

- `Services\BookRepository.cs`
	- Implements `IBookRespository` interface
	- This is the data layer of the application.
	- As stated on the requirements of this exercise, I have decided to use simple `IDictionary` that has been keyed with ISBN that has been formatted to strip the hyphens and containing `IIsbnBook` instances.
	- In current implementation, I am making an assumption that we are keeping 1 book each and ISBN is unique per book. If we had to make an assumption that we are keeping multiple books of each type, I would change the implementation to `IDictionary<string, IEnumerable<IIsbnBook>>` or different in-memory data structure. However, I decided to keep it simple in light of the objectives of this exercise.
	- Key is ISBN without hyphens. There was no particular reason to choose this except any stable formatting would do the job as a key.
	- Like `BookServices` service class, I wanted this class to be clearly decoupled from the other layers. As such the interface of this class abstracts away the actual implementation of how the data is stored.
	- To further decouple the layers, I have made sure the parameters are either only the keys or `IIsbnBook`. No methods in this class will explicitly require either of the concrete types as parameter. If concrete type is required for handling, the individual layers will handle it independently (as is in `BookServices` where concrete type is declared depending on input parameters).

- `Services\ConsoleService`.cs`
	- Implements `IConsoleService` interface
	- This is closer to service layer of the application though not strictly necessary to be a service as part of the operation of the application.
	- This class and interface was made to make `BookCommandHandler` testable via mocking.

- `Models\*`
	- Representing individual "Book" in this repository. I wanted to put some simple examples of SOLID principles as asked for in the task.
	- `IIsbnBook` is the top level interface presenting a simple book that details all books needs ISBN code in this repository and ability to generate a printable detail to be displayed to console when requested.
	- `IsbnBook` is abstract class that other ISBN books will inherit from that further details that `Isbn` is a required parameter and has abstract `GetPrintableDetails()` methods all inheriting class must implement. I wanted this abstract class so all inherited classes doesn't need to independently declare `Isbn` attribute.
	- `Book` and `DescriptiveBook` both inherit `IsbnBook`. I wanted to show that `Book` and `DescriptiveBook` can have different attributes and overrides while other layers may still use `IIsbnBook` to reference them. In particular I wanted to show that `GetPrintableDetails()` will print different values regardless in I/O layer without specific implementations to do so.


### book-repository.Tests
- In all test methods, we try to mock the classes via its interface so that we can specifically target the service being tested without inadvertently polluting the results with erroneous results that could arise from dependent classes.

- `BookCommandHandlerTests.cs`
	- Tests individual application flow depending on the menu selection.
	- In particular we use mock of `ĪConsoleService` to mock the console inputs. This allows us to simulate navigation via key press and verify that intended method in `IBookServices` is called.
	- As we are only verifying that intended method in `IBookServices` is received, no further verification is done.

- `IsbnUtilityTests.cs`
	- Tests the ISBN related utility class. We are being more thorough with testing the various formats as ISBN validation and formatting hinges entirely on this class.
	- We want to test both the valid and invalid scenarios for `IsValidIsbn` method as well as both formatting methods which will be used for either storage key or display.

- `BookServicesTests.cs`
	- Tests the service class that acts as the service layer between `BookCommandHandler.cs` and `BookRepository.cs`.
	- In this service test, we are particularly interested in input and output. As such we introduce both valid and invalid ISBN and checking the received parameter into relevant `IBookRespository` method.

- `BookRepositoryTests.cs`
	- Tests the data access layer of the application.
	- Unfortunately, the current implementation uses internally instantiated `IDictionary` to storage thus we can't mock a context without trying to inject something odd that doesn't really reasonably belong in the overall implementation. We could access modifier of the `IDictionary` as internal and expose it via `InternalsVisibleTo` but that introduces a code smell to broader application without providing significant benefit. As such, we are using the classes actual methods - for example using `GetBook()` after `AddBook()` to verify that storage has correctly received the data.
