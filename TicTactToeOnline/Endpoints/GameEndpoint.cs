using TicTactToeOnline.Response;
using TicTactToeOnline.TicTacToeGame;

namespace TicTactToeOnline.Endpoints;

public static class GameEndpoint
{
    public static void MapGameEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGetBoardStateEndpoint();
        app.MapMakeMoveEndpoint();
        app.MapResetGameEndpoint();
        app.MapGetCurrentPlayerEndpoint();
        // app.MapCheckWinCondition();
    }
    
    
    //Get
    private static void MapGetBoardStateEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/getboardstate", (Game game) =>
        {
            Console.WriteLine("Response from GameEndpoint");
            var gameState = new GetBoardState(game.GetFullBoard(), game.GetCurrentPlayer());
            return gameState;
        }).WithName("GetBoardState");
    }
    
    private static void MapGetCurrentPlayerEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/getcurrentplayer", (Game game) => game.GetCurrentPlayer()).WithName("GetCurrentPlayer");
    }

    // private static void MapCheckWinCondition(this IEndpointRouteBuilder app)
    // {
    //     app.MapGet("/checkwincondition", (Game game) =>
    //     {
    //         return game.IsGameOver();
    //     }).WithName("CheckWinCondition");
    // }
    
    
    //Post
    private static void MapMakeMoveEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/makemove", (PostMove move, Game game) =>
        {
            Console.WriteLine($"Acquired move: {move.Move}");
            game.MakeMove(move.Move);
            
        }).WithName("MakeMove");
    }

    private static void MapResetGameEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/resetgame", (Game game) =>
        {
            game.ResetGame();
        }).WithName("ResetGame"); 
    }
    
}