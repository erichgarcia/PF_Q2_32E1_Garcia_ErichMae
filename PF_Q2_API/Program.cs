using Microsoft.EntityFrameworkCore;
using PF_Q2_API.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=app.db"));

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact", policy =>
    {
        policy.AllowAnyHeader()
              .AllowAnyMethod()
              .WithOrigins("http://localhost:5173");
    });
});

var app = builder.Build();

app.UseCors("AllowReact");

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    db.Database.EnsureCreated();

    db.Database.ExecuteSqlRaw(@"
        CREATE TABLE IF NOT EXISTS Pokemon (
            Id INTEGER PRIMARY KEY,
            Name TEXT NOT NULL,
            Type TEXT NOT NULL,
            ImageUrl TEXT NOT NULL,
            Description TEXT NOT NULL
        );
    ");

    db.Database.ExecuteSqlRaw(@"
        INSERT INTO Pokemon (Name, Type, ImageUrl, Description)
        SELECT 'Pikachu', 'Electric', 'https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/25.png', 'Electric mouse Pokemon'
        WHERE NOT EXISTS (SELECT 1 FROM Pokemon WHERE Name = 'Pikachu');

        INSERT INTO Pokemon (Name, Type, ImageUrl, Description)
        SELECT 'Charmander', 'Fire', 'https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/4.png', 'Fire lizard Pokemon'
        WHERE NOT EXISTS (SELECT 1 FROM Pokemon WHERE Name = 'Charmander');

        INSERT INTO Pokemon (Name, Type, ImageUrl, Description)
        SELECT 'Squirtle', 'Water', 'https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/7.png', 'Water turtle Pokemon'
        WHERE NOT EXISTS (SELECT 1 FROM Pokemon WHERE Name = 'Squirtle');

        INSERT INTO Pokemon (Name, Type, ImageUrl, Description)
        SELECT 'Bulbasaur', 'Grass', 'https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/1.png', 'Grass seed Pokemon'
        WHERE NOT EXISTS (SELECT 1 FROM Pokemon WHERE Name = 'Bulbasaur');
    ");
}

app.Run();