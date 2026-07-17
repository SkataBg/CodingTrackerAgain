using Spectre.Console;
using System.Globalization;

namespace CodingTracker2
{
    internal class InputValidation
    {

        internal static string GetTimeInput(string startingOrEndingTime)
        {
            string timeInput;
            var choice = AnsiConsole.Prompt(new SelectionPrompt<string>()
                .Title($"\nPlease Select an option for the session's {startingOrEndingTime}")
                .AddChoices("Set Date and Time Manually", "Set Time Manually", "Set Current Date and Time", "Go Back To Menu"));

            do
            {
                switch (choice)
                {
                    case "Set Date and Time Manually":
                        AnsiConsole.MarkupLine("\nEntering date and time manually... Press 0 to quit.");
                        AnsiConsole.MarkupLine("[yellow]Please follow this format: yyyy-MM-dd HH:mm:ss[/]");
                        timeInput = Console.ReadLine();

                        if (timeInput == "0")
                        {
                            return null;
                        }
                        break;

                    case "Set Time Manually":
                        AnsiConsole.MarkupLine("\nEntering time manually... Press 0 to quit.");
                        AnsiConsole.MarkupLine("[yellow]Please follow this format: HH:mm:ss[/]");
                        timeInput = Console.ReadLine();

                        if (timeInput == "0")
                        {
                            return null;
                        }
                        timeInput = DateTime.Now.ToString("yyyy-MM-dd ") + timeInput;
                        break;

                    case "Set Current Date and Time":
                        AnsiConsole.MarkupLine("\nEntering current date and time...");
                        timeInput = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        break;

                    default:
                        return null;
                }

                if (DateTime.TryParseExact(timeInput, "yyyy-MM-dd HH:mm:ss", new CultureInfo("en-US"), DateTimeStyles.None, out _))
                {
                    AnsiConsole.MarkupLine($"[green]Successfully entered session's {startingOrEndingTime}[/]");
                    return timeInput;
                }
                AnsiConsole.MarkupLine("[red]Invalid Date/Time. Please follow the formatting instructions.[/]");
            } while (true);
        }

        internal static string GetDuration(string startTime, string endTime)
        {
            DateTime start = DateTime.ParseExact(startTime, "yyyy-MM-dd HH:mm:ss", new CultureInfo("en-US"));
            DateTime end = DateTime.ParseExact(endTime, "yyyy-MM-dd HH:mm:ss", new CultureInfo("en-US"));

            if (start >= end) //start is later than end
            {
                AnsiConsole.MarkupLine("[red]Ending time is earlier than starting time. Please input proper data and try again.[/]");
                return null;
            }

            TimeSpan duration = end - start;
            if (duration.TotalDays > 0)
            {
                return $"{duration.Days}d {duration.Hours}h {duration.Minutes:D2}m {duration.Seconds:D2}s";
            }
            return $"{duration.Hours}h {duration.Minutes:D2}m {duration.Seconds:D2}s";
        }
    }
}
