namespace library_api.dto.response;

public record BookResponse
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Author { get; init; } = string.Empty;
    public string Genre { get; init; } = string.Empty;
    public int Year { get; init; }
}
