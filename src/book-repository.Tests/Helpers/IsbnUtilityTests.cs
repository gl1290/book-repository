using book_repository.Helpers;

namespace book_repository.Tests.Helpers;

public class IsbnUtilityTests
{
    [Theory]
    [InlineData("9783161484100")]
    [InlineData("978-3-16-148410-0")]
    [InlineData("9793161484100")]
    [InlineData("979-3-16-148410-0")]
    public void IsValidIsbn_ShouldReturnTrue_ForValidIsbn(string isbn)
    {
        // Act
        var result = IsbnUtility.IsValidIsbn(isbn);

        // Assert
        Assert.True(result);
    }

    [Theory]
    [InlineData("1234567890123")]
    [InlineData("123-4-56-148410-0")]
    [InlineData("123456")]
    [InlineData("123-4-56")]
    [InlineData("")]
    [InlineData(null)]
    public void IsValidIsbn_ShouldReturnFalse_ForInvalidIsbn(string? isbn)
    {
        // Act
        var result = IsbnUtility.IsValidIsbn(isbn);

        // Assert
        Assert.False(result);
    }

    [Theory]
    [InlineData("978-3 16-148410-0", "9783161484100")]
    [InlineData("979-3-16-148410-0", "9793161484100")]
    [InlineData("9793161484100", "9793161484100")]
    [InlineData(" 979-3-16-148410-0 ", "9793161484100")]
    public void StripIsbn_ShouldRemoveHyphensAndSpaces(string actualIsbn, string expectedIsbn)
    {
        // Act
        var result = IsbnUtility.StripIsbn(actualIsbn);

        // Assert
        Assert.Equal(expectedIsbn, result);
    }

    [Theory]
    [InlineData("978-3 16-148410-0", "978-3-16-148410-0")]
    [InlineData("978-3-16-148410-0", "978-3-16-148410-0")]
    [InlineData("9783161484100", "978-3-16-148410-0")]
    [InlineData(" 978-3-16-148410-0 ", "978-3-16-148410-0")]
    public void FormatIsbn_ShouldFormatIsbnCorrectly(string actualIsbn, string expectedIsbn)
    {
        // Act
        var result = IsbnUtility.FormatIsbn(actualIsbn);

        // Assert
        Assert.Equal(expectedIsbn, result);
    }

    [Fact]
    public void FormatIsbn_ShouldThrowArgumentException_ForInvalidIsbn()
    {
        // Arrange
        var invalidIsbn = "1234567890123";

        // Act & Assert
        Assert.Throws<ArgumentException>(() => IsbnUtility.FormatIsbn(invalidIsbn));
    }
}
