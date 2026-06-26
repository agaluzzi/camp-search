using CampSearch;

var config = Config.Load($"{Environment.CurrentDirectory}/config.yaml");
var calendarManager = new CalendarManager(config);
var server = new WebServer(calendarManager);
server.Run();