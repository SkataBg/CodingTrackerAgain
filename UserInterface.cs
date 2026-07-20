using Spectre.Console;
using CodingTracker2.Model;
using System.Diagnostics;

namespace CodingTracker2;

internal class UserInterface
{
    internal static void MainMenu()
    {
        CRUD_Controller.CreateTable();
        Console.Clear();
        var userChoice = AnsiConsole.Prompt(new SelectionPrompt<string>()
            .Title("Welcome to CodingTracker. \n[yellow]What would you like to do?[/]")
            .AddChoices("Add Session", "Show Session List", "Delete a Session", "Update a Session", "Leave"));

        switch (userChoice)
        {
            case "Add Session":
                CRUD_Controller.Insert();
                break;

            case "Show Session List":
                CRUD_Controller.ShowSessionList();
                break;

            case "Delete a Session":
                CRUD_Controller.Delete();
                break;
            case "Update a Session":
                CRUD_Controller.Update();
                break;

            case "Leave":
                Environment.Exit(1);
                break;

            default:
                return;
        }
    }

    internal static string StopwatchOrManualInsert()
    {
        string choice = AnsiConsole.Prompt(new SelectionPrompt<string>()
    .Title("How would you like to enter the session's date and time?")
    .AddChoices("Manually", "Stopwatch", "Go Back To Menu"));

        return choice == "Go Back To Menu" ? null : choice;
    }


    internal static string ManualInsertMenu(string startingOrEndingTime)
    {
        bool formatIsFollowed = false;
        string timeInput;
        do
        {
            string choice = AnsiConsole.Prompt(new SelectionPrompt<string>()
        .Title($"\nPlease Select an option for the session's {startingOrEndingTime}")
        .AddChoices("Set Date and Time Manually", "Set Time Manually", "Set Current Date and Time", "Go Back To Menu"));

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
            formatIsFollowed = InputValidation.CheckTimeInput(timeInput);
        }
        while (formatIsFollowed==false);

        AnsiConsole.MarkupLine($"[green]Successfully entered session's {startingOrEndingTime}[/].");
        return timeInput;
    }

    internal static CodingSession StopwatchSession()
    {
        CodingSession session = new CodingSession();
        session.StartTime = DateTime.Now;

        Stopwatch stopWatch = new Stopwatch();
        stopWatch.Start();
        string startTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        while (stopWatch.IsRunning)
        {
            Console.Clear();
            AnsiConsole.MarkupLine("[yellow]Session is currently being timed.[/]");
            AnsiConsole.MarkupLine($"The session has gone on for {stopWatch.Elapsed.ToString(@"hh\:mm\:ss")}.");
            AnsiConsole.MarkupLine("[dim]Press any key to stop the timer...[/]");

            if (Console.KeyAvailable)
            {
                Console.ReadKey(true);
                break;
            }
            Thread.Sleep(1000);
        }
        session.EndTime = DateTime.Now;
        var elapsed = stopWatch.Elapsed;
        session.Duration = $"{(int)elapsed.TotalHours}h {elapsed.Minutes:D2}m {elapsed.Seconds:D2}s";
        return session;
    }

    internal static CodingSession SessionSelectionPrompt()
    {
        List<CodingSession> sessionList = CRUD_Controller.GetSessionList();
        Dictionary<string, CodingSession> promptOptions = new Dictionary<string, CodingSession>();
        foreach (var session in sessionList)
        {
            promptOptions[$"#{session.Id}. {session.StartTime:dd MMM yyyy HH:mm:ss} (Duration: {session.Duration})"] = session;
        }
        promptOptions["Go Back"] = null;

        string userChoice = AnsiConsole.Prompt(new SelectionPrompt<string>()
            .Title("Select a session to delete.")
            .AddChoices(promptOptions.Keys));

        CodingSession selectedSession = promptOptions[userChoice];

        return selectedSession;
    }


}
