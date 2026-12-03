namespace Api.Contracts;

public sealed record SaveMovieRequest(
    string? Title,
    string? Genre,
    int Year,
    int Duration)
{
    public Dictionary<string, string[]> Validate()
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(Title))
            errors["title"] = ["Назва фільму обов'язкова."];
        else if (Title.Length > 200)
            errors["title"] = ["Назва не може перевищувати 200 символів."];

        if (string.IsNullOrWhiteSpace(Genre))
            errors["genre"] = ["Жанр обов'язковий."];
        else if (Genre.Length > 50)
            errors["genre"] = ["Жанр не може перевищувати 50 символів."];

        if (Year < 1895 || Year > DateTime.Now.Year)
            errors["year"] = ["Некоректний рік випуску."];

        if (Duration <= 0)
            errors["duration"] = ["Тривалість має бути більшою за 0."];

        return errors;
    }
}