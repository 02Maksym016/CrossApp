using Api.Endpoints;
using Core;
using Core.Abstractions;
using Core.Storage;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ICinemaStore>(
    new InMemoryCinemaStore(SampleData.CreateMovies()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapMovieEndpoints();

app.Run();