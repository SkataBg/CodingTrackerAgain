using Dapper;
using Microsoft.Data.Sqlite;
using Spectre.Console;
using CodingTracker2.Model;


namespace CodingTracker2;
internal class CRUD_Controller
{
    static string connectionString = DatabaseHelper.GetConnectionString();
    internal void CreateTable()
    {

        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();

            connection.Execute(@"CREATE TABLE IF NOT EXISTS coding_sessions(
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            StartTime TEXT,
            EndTime TEXT,
            Duration TEXT)");

            connection.Close();
        }
    }

    internal void Insert()
    {
        string startTime;
        string endTime;
        string duration;

        do
        {
            startTime = InputValidation.GetTimeInput("starting time");
            if (startTime == null) return;
            endTime = InputValidation.GetTimeInput("ending time");
            if (endTime == null) return;
            duration = InputValidation.GetDuration(startTime, endTime);
        } while (duration == null);

        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();
            string sql = "INSERT INTO coding_sessions(StartTime, EndTime, Duration) VALUES (@StartTime, @EndTime, @Duration)";
            var codingSession = new { StartTime = startTime, EndTime = endTime, Duration = duration };
            connection.Execute(sql, codingSession);
            connection.Close();
        }

        AnsiConsole.MarkupLine($"\nSuccessfuly inserted the following session:\n" +
       $"[green]Start: {startTime}[/] " +
       $"[yellow]End: {endTime}[/] " +
       $"[blue]Duration: {duration}[/] ");
        Console.ReadKey();
    }

    internal void ShowSessionList()
    {
        Console.Clear();
        List<CodingSession> tableData = GetSessionList();
        if (tableData.Count == 0)
        {
            AnsiConsole.MarkupLine("[red]No rows found.[/]");
            Console.ReadKey();
            return;
        }

        AnsiConsole.MarkupLine("-----------------------------------------------------------------");
        foreach (var session in tableData)
        {
            AnsiConsole.MarkupLine($"{session.Id}.Start - {session.StartTime.ToString("dd MMMM yyyy HH:mm:ss")}" +
                $"  End - {session.EndTime.ToString("dd MMMM yyyy HH:mm:ss")}  Duration - {session.Duration.ToString()}");
        }
        AnsiConsole.MarkupLine("-----------------------------------------------------------------");
        Console.ReadKey();
    }

    internal void Delete()
    {

    }

    internal void Update()
    {

    }


    private static List<CodingSession> GetSessionList()
    {
        List<CodingSession> sessionList = new List<CodingSession>();
        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();
            string sql = "SELECT * FROM coding_sessions";
            sessionList = connection.Query<CodingSession>(sql).ToList();
            connection.Close();
        }
        return sessionList;
    }
}
