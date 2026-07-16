using System;
using GameStore.Dtos;

namespace GameStore.EndPoints;

public static class GamesEndpoints
{
    const string GetGameEndPointName = "GetGame";
    private static  readonly List<GameDto> games = [
        new (1,"GTA 6","free world",54.99m,new DateOnly(2026,7,1)),
        new (2,"COD","shooting",59.99m,new DateOnly(2004,7,1)),
        new (3,"GTA 5","free world",34.99m,new DateOnly(2013,7,1)),
    ];

    public static void MapGamesEndpoint(this WebApplication app)
    {
        app.MapGet("/games", () => games);

        app.MapGet("/games/{id}", (int id) =>
        {
            var game = games.Find(game => game.Id == id);
            return game is null ? Results.NotFound() : Results.Ok(game);
        })
            .WithName(GetGameEndPointName);

            
        app.MapPost("/games",(CreatGameDto newGame) =>
        {
            GameDto game = new (
                games.Count+1,
                newGame.Name,
                newGame.Genre,
                newGame.Price,
                newGame.ReleaseDate
            );
            games.Add(game);

            return Results.CreatedAtRoute(GetGameEndPointName,new {id = game.Id},game);
        });

        app.MapPut("/games/{id}", (int id, UpdateGameDto updatedGame) =>
        {
            var index = games.FindIndex(game => game.Id == id);
            if(index == -1)
            {
                return Results.NotFound();
            }

            games[index] = new GameDto(
                id,
                updatedGame.Name,
                updatedGame.Genre,
                updatedGame.Price,
                updatedGame.ReleaseDate
            );

            return Results.NoContent();
        });

        app.MapDelete("/games/{id}",(int id) =>
        {
            games.RemoveAll(game => game.Id == id);

            return Results.NoContent();
        });

    }
}