using Spectre.Console;
using System.Globalization;

namespace CodingTracker2
{
    public class InputValidation
    {

        public static bool CheckTimeInput(string timeInput)
        {
                if (DateTime.TryParseExact(timeInput, "yyyy-MM-dd HH:mm:ss", new CultureInfo("en-US"), DateTimeStyles.None, out _))
                {
                return true;
                }
            AnsiConsole.MarkupLine("[red]Invalid Date/Time. Please follow the formatting instructions.[/]"); 
            return false;
        }

        internal static string? GetDuration(string startTime, string endTime)
        {
            DateTime start = DateTime.ParseExact(startTime, "yyyy-MM-dd HH:mm:ss", new CultureInfo("en-US"));
            DateTime end = DateTime.ParseExact(endTime, "yyyy-MM-dd HH:mm:ss", new CultureInfo("en-US"));

            if (StartIsLaterThanEnd(start, end)) return null;

            TimeSpan duration = end - start;
            if (duration.TotalDays > 0)
            {
                return $"{duration.Days}d {duration.Hours}h {duration.Minutes:D2}m {duration.Seconds:D2}s";
            }
            return $"{duration.Hours}h {duration.Minutes:D2}m {duration.Seconds:D2}s";
        }

        public static bool StartIsLaterThanEnd(DateTime start, DateTime end)
        {
            if (start >= end) //start is later than end
            {
                AnsiConsole.MarkupLine("[red]Ending time is earlier than starting time. Please input proper data and try again.[/]");
                return true;
            }
            return false;
        }
    }
}
