using book_repository.Helpers;

namespace book_repository.Models;

public class DescriptiveBook : IsbnBook
{
    public required string Title { get; set; }

    public required string Author { get; set; }

    public required string Description { get; set; }

    public override string GetPrintableDetails()
    {
        return $"ISBN: {IsbnUtility.FormatIsbn(Isbn)}\nTitle: {Title}\nAuthor: {Author}\nDescription: {Description}";
    }
}
