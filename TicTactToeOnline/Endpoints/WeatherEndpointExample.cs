using TicTactToeOnline.Response;
using TicTactToeOnline.Service;

namespace TicTactToeOnline.Endpoints;

public static class WeatherEndpointExample
{
    public static void MapWeatherEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/weatherforecast", Handle).WithName("GetWeatherForecast");
    }

    private static WeatherForecastExample[] Handle(RequestCounterExample counterExample)
    {
        var summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };


        var forecast = Enumerable.Range(1, 5).Select(index =>
                new WeatherForecastExample
                (
                    DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                    Random.Shared.Next(-20, 55),
                    summaries[Random.Shared.Next(summaries.Length)]
                ))
            .ToArray();
        Console.WriteLine($"{counterExample.Count} Connection received, waiting");
        Thread.Sleep(5000);
        Console.WriteLine($"{counterExample.Count} Sending response");
        counterExample.Increment();
        return forecast;
    }
}