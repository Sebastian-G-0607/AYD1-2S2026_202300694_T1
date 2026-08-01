var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/api/cancion-favorita", () =>
{
    return new CancionFavorita("Mourning", "Post Malone");
})
.WithName("GetCancionFavorita");

app.Run();

record CancionFavorita(string Cancion, string Artista);