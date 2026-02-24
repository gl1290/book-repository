namespace book_repository.Models;

public interface IIsbnBook
{
    string Isbn { get; set; }

    string GetPrintableDetails();
}
