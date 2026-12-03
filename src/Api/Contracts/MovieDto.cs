namespace Api.Contracts;

public sealed record MovieDto(
    string Id,
    string Title,
    string Genre,
    int Year,
    int Duration,
    bool IsArchived);