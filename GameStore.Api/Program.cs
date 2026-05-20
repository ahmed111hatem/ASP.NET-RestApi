using GameStore.api.Dtos;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

List<GameDto> games = [
  new (1, "Resident Evil Village", "Horror", 29.99M, new DateOnly(2021, 5, 7)),
  new (2, "Dark Souls 3", "Souls", 39.99M, new DateOnly(2016, 4, 11)),
  new (3, "Final Fantast VII Rebirth", "RPG", 69.99M, new DateOnly(2024, 2, 29)),
  new (4, "Astro Bot", "Platformer", 59.99M, new DateOnly(2024, 9, 6)),
];

// GET /games
app.MapGet("/games", () => games);

// GET/games/1
app.MapGet("/games/{id}", (int id) => games.Find(game => game.Id == id));

app.Run();
