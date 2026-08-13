using TicTactToeOnline.Response;
using TicTactToeOnline.TicTacToeGame;
using TicTactToeOnline.TicTacToeGame.enums;

namespace TicTactToeOnline.Endpoints;

public static class GameEndpoint
{
    public static void MapGameEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGetBoardStateEndpoint();
        app.MapMakeMoveEndpoint();
        app.MapResetGameEndpoint();
        app.MapGetCurrentPlayerEndpoint();
        app.MapProgressGameEndpoint();
        // app.MapCheckWinCondition();
    }

    record ProgressGameResponse(TurnResult Result, CellValue? Winner = null);
    
    private static void MapProgressGameEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/progressgame", (PostMove move, Game game) =>
        {
            Console.WriteLine($"Acquired move: {move.Move}");

            if (game.IsGameOver)
            {
                Console.WriteLine("Game already ended");
                return Results.Ok(new ProgressGameResponse(TurnResult.GameAlreadyOver));
            }

            var turnResult = game.ProgressTurn(move.Move);

            switch (turnResult)
            {
                case TurnResult.Continue:
                    Console.WriteLine($"Game progressed: {move.Move}");
                    return Results.Ok(new ProgressGameResponse(turnResult));

                case TurnResult.Draw:
                    Console.WriteLine("Game ended on a draw");
                    return Results.Ok(new ProgressGameResponse(turnResult));

                case TurnResult.Win:
                    var winner = (CellValue)game.GetCurrentPlayer();
                    Console.WriteLine($"Game ended, winner is: {winner}");
                    return Results.Ok(new ProgressGameResponse(turnResult, winner));

                case TurnResult.InvalidMove:
                    Console.WriteLine($"Invalid move: {move.Move}");
                    return Results.Ok(new ProgressGameResponse(turnResult));

                case TurnResult.GameAlreadyOver:
                    Console.WriteLine("Game already over");
                    return Results.Ok(new ProgressGameResponse(turnResult));

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }).WithName("ProgressGame");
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
            if (!game.IsGameOver)
            {
                var turnResult = game.ProgressTurn(move.Move);
                switch (turnResult)
                {
                    case TurnResult.Continue:
                        Console.WriteLine($"Game progressed: {move.Move}");
                        break;
                    case TurnResult.Draw:
                        Console.WriteLine("Game ended on a draw");
                        break;
                    case TurnResult.Win:
                        Console.WriteLine($"Game ended, winner is : {(CellValue)game.GetCurrentPlayer()}");
                        break;
                    case TurnResult.InvalidMove:
                        Console.WriteLine($"Invalid move: {move.Move}");
                        break;
                    case TurnResult.GameAlreadyOver:
                        Console.WriteLine("Game already over:");
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
            else
            {
                Console.WriteLine("Game already  ended");
            }
        }).WithName("MakeMove");
    }

    private static void MapResetGameEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/resetgame", (Game game) => { game.ResetGame(); }).WithName("ResetGame");
    }
}