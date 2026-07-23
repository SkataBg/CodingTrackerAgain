using Dapper;
using Microsoft.Data.Sqlite;
using Spectre.Console;
using CodingTracker2.Model;
using static CodingTracker2.Enums;

namespace CodingTracker2;
internal class CRUD_Controller
{
    static string connectionString = DatabaseHelper.GetConnectionString();
    internal static void CreateTable()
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

    internal static void Insert()
    {
        string? startTime;
        string? endTime;
        string? duration;


        Enum? choice = UserInterface.StopwatchOrManualInsert();
        if (choice == null) return;

        if (choice is not InsertChoice.Stopwatch)
        {
            do
            {
                startTime = UserInterface.ManualInsertMenu("starting time");
                if (startTime == null) return;
                endTime = UserInterface.ManualInsertMenu("ending time");
                if (endTime == null) return;
                duration = InputValidation.GetDuration(startTime, endTime);
            }
            while (duration == null);
        }
        else
        {
            CodingSession session = UserInterface.StopwatchSession();
            startTime = session.StartTime.ToString("yyyy-MM-dd HH:mm:ss");
            endTime = session.EndTime.ToString("yyyy-MM-dd HH:mm:ss");
            duration = session.Duration;
        }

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

    internal static void ShowSessionList()
    {
        Console.Clear();
        List<CodingSession> sessionList = TableVisualisationEngine.GetSessionList();
        if (sessionList.Count == 0)
        {
            AnsiConsole.MarkupLine("[red]No rows found.[/]");
            Console.ReadKey();
            return;
        }
        while (true)
        {
            TableVisualisationEngine.DisplayTable(sessionList);
            var choice = AnsiConsole.Prompt(new SelectionPrompt<string>()
                .Title("Would you like to filter/sort the table?")
                .AddChoices("Filter Data", "Sort Data", "Return to Menu"));

            if (choice == "Return to Menu") return;
            if (choice == "Filter Data") sessionList = TableVisualisationEngine.FilterSessionList(sessionList);
            if (choice == "Sort Data") sessionList = TableVisualisationEngine.SortSessionList(sessionList);
            Console.Clear();
        }
    }

    internal static void Delete()
    {
        CodingSession? selectedSession = UserInterface.SessionSelectionPrompt();
        if (selectedSession == null) return;

        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();
            string sql = @"DELETE FROM coding_sessions WHERE Id = @id";
            connection.Execute(sql, new { id = selectedSession.Id });
            AnsiConsole.MarkupLine("[green]The session has successfuly been deleted.[/] \nPress any key to return to the menu.");
            Console.ReadKey();
        }
    }

    internal static void Update()
    {
        CodingSession? selectedSession = UserInterface.SessionSelectionPrompt();
        if (selectedSession == null) return;

        string? startTime;
        string? endTime;
        string? duration;

        do
        {
            startTime = UserInterface.ManualInsertMenu("starting time");
            if (startTime == null) return;
            endTime = UserInterface.ManualInsertMenu("ending time");
            if (endTime == null) return;
            duration = InputValidation.GetDuration(startTime, endTime);
        }
        while (duration == null);

        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();
            string sql = @"UPDATE coding_sessions SET StartTime = @StartTime, EndTime = @EndTime, Duration = @Duration WHERE Id=@id";
            var updatedSession = new { StartTime = startTime, EndTime = endTime, Duration = duration, id = selectedSession.Id };
            connection.Execute(sql, updatedSession);
            connection.Close();
        }
        AnsiConsole.MarkupLine("\n[green]The session has successfully been updated.[/]");
        Console.ReadKey();
    }
}
