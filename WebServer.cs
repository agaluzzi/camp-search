namespace CampSearch;

public class WebServer
{
    private readonly CalendarManager calendarManager;

    public WebServer(CalendarManager calendarManager)
    {
        this.calendarManager = calendarManager;
    }

    public void Run()
    {
        const string url = "http://localhost:54321";
        Console.WriteLine($"Calendar will be available at {url}/index.html");

        var app = WebApplication.Create();
        app.UseStaticFiles();
        app.MapGet("/camping", GetCampingData);
        app.Run(url);
    }

    private async Task<IResult> GetCampingData(string start, string end)
    {
        var startDate = DateOnly.Parse(start[..10]);
        var endDate = DateOnly.Parse(end[..10]);
        var events = await calendarManager.GetEvents(startDate, endDate);
        return Results.Json(events);
    }
}