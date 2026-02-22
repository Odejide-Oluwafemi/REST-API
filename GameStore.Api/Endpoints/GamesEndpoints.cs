using GameStore.Api.Models;

namespace GameStore.Api.Endpoints;

using GameStore.Api.Data;
using GameStore.Api.Dtos;
using Microsoft.EntityFrameworkCore;

public static class GamesEndpoints
{
    const string GET_GAME_ENDPOINT_NAME = "GetGame";
    static int timesDeleted = 0;

    // Database
    private static readonly List<GameSummaryDto> allGames =
    [
        new(1, "Mortal Kombat XL", "Fighting", 250.00M, new DateOnly(2021, 09, 30)),
        new(2, "Need For Speed - Most Wanted", "Racing", 175.99M, new DateOnly(2013, 05, 02)),
        new(3, "Jump Force", "Fighting", 199.99M, new DateOnly(2015, 03, 19)),
    ];

    public static void MapGamesEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/games");

        /*
         * GET /games
         * returns all games in the list (database)
        */
        group.MapGet(
            "/",
            async (GameStoreContext dbContext) =>
                await dbContext
                    .Games.Include(game => game.Genre)
                    .Select(game => new GameSummaryDto(
                        game.Id,
                        game.Name,
                        game.Genre!.Name,
                        game.Price,
                        game.ReleaseDate
                    ))
                    .AsNoTracking()
                    .ToListAsync()
        );

        /*
         * GET /games/{id}
         * returns a single {GameDto}
        */
        group
            .MapGet(
                "/{id}",
                async (int id, GameStoreContext dbContext) =>
                {
                    var game = await dbContext.Games.FindAsync(id);
                    return (game is null)
                        ? Results.NotFound()
                        : Results.Ok(
                            new GameDetailsDto(
                                game.Id,
                                game.Name,
                                game.GenreId,
                                game.Price,
                                game.ReleaseDate
                            )
                        );
                }
            )
            .WithName(GET_GAME_ENDPOINT_NAME);

        /*
         * POST /games
         * adds a new {GameDto} object to the database via the {CreateGameDto} object/model
        */
        group
            .MapPost(
                "/",
                async (CreateGameDto newGame, GameStoreContext dbContext) =>
                {
                    Game game = new()
                    {
                        Name = newGame.Name,
                        GenreId = newGame.GenreId,
                        Price = newGame.Price,
                        ReleaseDate = newGame.ReleaseDate,
                    };

                    dbContext.Games.Add(game);
                    await dbContext.SaveChangesAsync();

                    GameDetailsDto gameDto = new(
                        game.Id,
                        game.Name,
                        game.GenreId,
                        game.Price,
                        game.ReleaseDate
                    );

                    return Results.CreatedAtRoute(
                        GET_GAME_ENDPOINT_NAME,
                        new { id = gameDto.Id },
                        gameDto
                    );
                }
            )
            .WithName("CreateRoute");

        /*
         * PUT /games/{id}
         * edit a {GameDto} in the database via the {UpdateGameDto} object/model
        */
        group.MapPut(
            "/{id}",
            async (int id, UpdateGameDto updatedGame, GameStoreContext dbContext) =>
            {
                var existingGame = await dbContext.Games.FindAsync(id);

                if (existingGame == null)
                {
                    Game game = new()
                    {
                        Name = updatedGame.Name,
                        GenreId = updatedGame.GenreId,
                        Price = updatedGame.Price,
                        ReleaseDate = updatedGame.ReleaseDate,
                    };

                    dbContext.Games.Add(game);
                    await dbContext.SaveChangesAsync();

                    GameDetailsDto gameDto = new(
                        game.Id,
                        game.Name,
                        game.GenreId,
                        game.Price,
                        game.ReleaseDate
                    );

                    return Results.CreatedAtRoute(
                        GET_GAME_ENDPOINT_NAME,
                        new { id = gameDto.Id },
                        gameDto
                    );
                }
                // return Results.NotFound();

                existingGame.Name = updatedGame.Name;
                existingGame.GenreId = updatedGame.GenreId;
                existingGame.Price = updatedGame.Price;
                existingGame.ReleaseDate = updatedGame.ReleaseDate;

                await dbContext.SaveChangesAsync();

                return Results.NoContent();
            }
        );

        /*
         * DELETE /games/{id}
         * delete a {GameDto} by its {id}
        */
        group.MapDelete(
            "/{id}",
            async (int id, GameStoreContext dbContext) =>
            {
                await dbContext.Games.Where(game => game.Id == id).ExecuteDeleteAsync();

                return Results.NoContent();
            }
        );
    }
}
