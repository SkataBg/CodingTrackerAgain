using Dapper;
using Microsoft.Data.Sqlite;
using Spectre.Console;
using CodingTracker2.Model;
using System.Xml.Serialization;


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
        string startTime;
        string endTime;
        string duration;


            string choice = UserInterface.StopwatchOrManualInsert();
            if (choice == null) return;

            if (choice != "Stopwatch")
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
        List<CodingSession> sessionList = GetSessionList();
        if (sessionList.Count == 0)
        {
            AnsiConsole.MarkupLine("[red]No rows found.[/]");
            Console.ReadKey();
            return;
        }

        var table = new Table()
            .Border(TableBorder.AsciiDoubleHead)
            .Title("Coding Sessions", Color.Yellow);
        table.AddColumn("ID");
        table.AddColumn("Start Time");
        table.AddColumn("End Time");
        table.AddColumn("Duration");


        while (true)
        {
            foreach (var session in sessionList)
            {
                table.AddRow($"#{session.Id}", $"{session.StartTime}", $"{session.EndTime}", $"{session.Duration}");
            }

            var centered = Align.Center(table);
            AnsiConsole.Write(centered);
            var choice = AnsiConsole.Prompt(new SelectionPrompt<string>()
                .Title("Would you like to filter/sort the table?")
                .AddChoices("Return to Menu", "Filter Data", "Sort Data"));

            if (choice == "Return to Menu") return;
            if (choice == "Filter Data") sessionList = FilterData();
            if (choice == "Sort Data") sessionList = SortData();
            table.Rows.Clear();
        }
    }

    internal static void Delete()
    {
        CodingSession selectedSession = UserInterface.SessionSelectionPrompt();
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
        CodingSession selectedSession = UserInterface.SessionSelectionPrompt();
        if (selectedSession == null) return;

        string startTime;
        string endTime;
        string duration;
        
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
            var updatedSession = new {StartTime = startTime, EndTime = endTime, Duration = duration, id = selectedSession.Id};
            connection.Execute(sql, updatedSession);
            connection.Close();
        }
        AnsiConsole.MarkupLine("\n[green]The session has successfully been updated.[/]");
        Console.ReadKey();
    }


    internal static List<CodingSession> GetSessionList()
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

    internal static List<CodingSession> FilterData()
    {
        List<CodingSession> sessionList = new List<CodingSession> ();
        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();
            string sql = "SELECT * FROM coding_sessions WHERE"
        }
    }
    internal static List<CodingSession> SortData()
    {

    }
}