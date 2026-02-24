using System.Text.RegularExpressions;

namespace book_repository.Helpers;

public static class IsbnUtility
{
    /// <summary>
    /// Handles 13 digit ISBN validation. It will also validate 978 / 979 prefix. 
    /// This will not handle 10 digit ISBN as this is outside the scope of current work.
    /// </summary>
    /// <param name="isbn"></param>
    /// <returns></returns>
    public static bool IsValidIsbn(string? isbn)
    {
        if (string.IsNullOrWhiteSpace(isbn))
        {
            return false;
        }

        isbn = StripIsbn(isbn);

        return Regex.IsMatch(isbn, @"^(97[89])\d{10}$");
    }

    public static string StripIsbn(string isbn)
    {
        return isbn.Replace("-", "").Replace(" ", "");
    }

    public static string FormatIsbn(string isbn)
    {
        if (!IsValidIsbn(isbn))
        {
            throw new ArgumentException("Invalid ISBN format.");
        }

        isbn = StripIsbn(isbn);

        if (isbn.Length == 13)
        {
            return $"{isbn.Substring(0, 3)}-{isbn.Substring(3, 1)}-{isbn.Substring(4, 2)}-{isbn.Substring(6, 6)}-{isbn.Substring(12, 1)}";
        }

        return isbn;
    }
}
