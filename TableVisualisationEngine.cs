using CodingTracker2.Model;
using Microsoft.Data.Sqlite;
using Spectre.Console;
using Dapper;
using static CodingTracker2.Enums;

namespace CodingTracker2
{
    internal class TableVisualisationEngine
    {
        static string connectionString = DatabaseHelper.GetConnectionString();

        internal static void DisplayTable(List<CodingSession> sessionList)
        {
            var table = new Table()
                .Border(TableBorder.AsciiDoubleHead)
                .Title("Coding Sessions", Color.Yellow);
            table.AddColumn("ID");
            table.AddColumn("Start Time");
            table.AddColumn("End Time");
            table.AddColumn("Duration");
            foreach (var session in sessionList)
            {
                table.AddRow($"#{session.Id}", $"{session.StartTime}", $"{session.EndTime}", $"{session.Duration}");
            }
                var centered = Align.Center(table);
                AnsiConsole.Write(centered);
        }


        internal static List<CodingSession> GetSessionList()
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                string sql = "SELECT * FROM coding_sessions";
                return connection.Query<CodingSession>(sql).ToList();
            }
        }


        internal static List<CodingSession> FilterSessionList(List<CodingSession> sessionList)
        {

            DateTime startTime;
            DateTime endTime;
            Enum choice = UserInterface.PromptCreator<FilterChoice>("How would you like to filter the sessions?");

            switch (choice)
            {
                case FilterChoice.Today:
                    startTime = DateTime.Today;
                    endTime = DateTime.Today.AddDays(1).AddSeconds(-1);
                    break;

                case FilterChoice.ThisWeek:
                    startTime = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek + (int)DayOfWeek.Monday);
                    endTime = startTime.AddDays(7).AddSeconds(-1);
                    break;

                case FilterChoice.ThisMonth:
                    startTime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    endTime = startTime.AddMonths(1).AddSeconds(-1);
                    break;

                case FilterChoice.ThisYear:
                    startTime = new DateTime(DateTime.Now.Year, 1, 1);
                    endTime = startTime.AddYears(1).AddSeconds(-1);
                    break;

                case FilterChoice.CustomRange:
                    while (true)
                    {
                        startTime = AnsiConsole.Ask<DateTime>("[yellow]Start date (yyyy-MM-dd):[/]");
                        endTime = AnsiConsole.Ask<DateTime>("[yellow]End date (yyyy-MM-dd):[/]");
                        endTime = endTime.Date.AddDays(1).AddSeconds(-1);
                        if (!InputValidation.StartIsLaterThanEnd(startTime, endTime)) break;
                    }
                    break;

                case FilterChoice.GetAllSessions: return GetSessionList();

                default: return sessionList;
            }

            string startDate = startTime.ToString("yyyy-MM-dd HH:mm:ss");
            string endDate = endTime.ToString("yyyy-MM-dd HH:mm:ss");

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                string sql = @"SELECT * FROM coding_sessions 
                WHERE StartTime BETWEEN @StartDate AND @EndDate
                ORDER BY StartTime DESC";

                var timeFrame = new { StartDate = startDate, EndDate = endDate };
                sessionList = connection.Query<CodingSession>(sql, timeFrame).ToList();
                connection.Close();
            }
            return sessionList;

        }
        internal static List<CodingSession> SortSessionList(List<CodingSession> sessionList)
        {
            Enum choice = UserInterface.PromptCreator<SortChoice>("How would you like to sort the sessions?");

            if (choice is SortChoice.GoBack) return sessionList;

            sessionList = choice is SortChoice.Ascending
                ? sessionList.OrderBy(s=>s.StartTime).ToList() : 
                sessionList.OrderByDescending(s=>s.StartTime).ToList();

            return sessionList;
        }
    }
}
