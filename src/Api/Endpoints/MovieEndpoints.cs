using Api.Contracts;
using Core.Abstractions;
using Core.Domain;

namespace Api.Endpoints;

public static class MovieEndpoints
{
    public static IEndpointRouteBuilder MapMovieEndpoints(
        this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/movies")
            .WithTags("Movies");

        group.MapGet("/", (ICinemaStore store) =>
        {
            var movies = store.List()
                .Select(ToDto);

            return Results.Ok(movies);
        });

        group.MapGet("/{id}", (string id, ICinemaStore store) =>
        {
            var movie = store.GetById(id);

            return movie is null
                ? Results.NotFound()
                : Results.Ok(ToDto(movie));
        });

        group.MapPost("/", (SaveMovieRequest request, ICinemaStore store) =>
        {
            var errors = request.Validate();

            if (errors.Count > 0)
                return Results.ValidationProblem(errors);

            var movie = Movie.Create(
                Guid.NewGuid().ToString(),
                request.Title!.Trim(),
                request.Genre!.Trim(),
                request.Year,
                request.Duration);

            store.Add(movie);

            return Results.Created(
                $"/api/movies/{movie.Id}",
                ToDto(movie));
        });

        group.MapPut("/{id}", (
            string id,
            SaveMovieRequest request,
            ICinemaStore store) =>
        {
            var movie = store.GetById(id);

            if (movie is null)
                return Results.NotFound();

            var errors = request.Validate();

            if (errors.Count > 0)
                return Results.ValidationProblem(errors);

            try
            {
                movie.UpdateDetails(
                    request.Title!.Trim(),
                    request.Genre!.Trim(),
                    request.Year,
                    request.Duration);

                store.Update(movie);

                return Results.Ok(ToDto(movie));
            }
            catch (InvalidOperationException ex)
            {
                return Results.Conflict(new { error = ex.Message });
            }
        });

        group.MapDelete("/{id}", (string id, ICinemaStore store) =>
        {
            return store.Remove(id)
                ? Results.NoContent()
                : Results.NotFound();
        });

        return app;
    }

    private static MovieDto ToDto(Movie movie) =>
        new(
            movie.Id,
            movie.Title,
            movie.Genre,
            movie.Year,
            movie.Duration,
            movie.IsArchived);
}