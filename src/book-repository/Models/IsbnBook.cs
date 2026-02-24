namespace book_repository.Models
{
    public abstract class IsbnBook : IIsbnBook
    {
        public required string Isbn { get; set; }

        public abstract string GetPrintableDetails();
    }
}
