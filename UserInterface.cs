using CodingTracker2.Model;
using Spectre.Console;
using System.Diagnostics;
using static CodingTracker2.Enums;

namespace CodingTracker2;

internal class UserInterface
{
    internal static void MainMenu()
    {
        CRUD_Controller.CreateTable();
        Console.Clear();
        Enum choice = PromptCreator<MainMenuOptions>("Welcome to CodingTracker. \n[yellow]What would you like to do?[/]");
        switch (choice)
        {
            case MainMenuOptions.AddSession:
                CRUD_Controller.Insert();
                break;

            case MainMenuOptions.ShowSessionList:
                CRUD_Controller.ShowSessionList();
                break;

            case MainMenuOptions.DeleteASession:
                CRUD_Controller.Delete();
                break;
            case MainMenuOptions.UpdateASession:
                CRUD_Controller.Update();
                break;

            case MainMenuOptions.Leave:
                Environment.Exit(1);
                break;
        }
    }

    internal static Enum? StopwatchOrManualInsert()
    {
        Enum choice = PromptCreator<InsertChoice>("How would you like to enter the session's date and time?");

        return choice is InsertChoice.GoBack ? null : choice;
    }


    internal static string? ManualInsertMenu(string startingOrEndingTime)
    {
        bool formatIsFollowed = false;
        string timeInput;
        do
        {
            Enum choice = PromptCreator<ManualInsertChoice>($"\nPlease Select an option for the session's {startingOrEndingTime}");

            switch (choice)
            {
                case ManualInsertChoice.SetDateAndTime:
                    timeInput = AnsiConsole.Ask<string>("\nEntering date and time manually... Press 0 to quit."+
                        "\n[yellow]Please follow this format: yyyy-MM-dd HH:mm:ss[/]");
                    if (timeInput == "0")
                    {
                        return null;
                    }
                    break;

                case ManualInsertChoice.SetTime:
                    timeInput = AnsiConsole.Ask<string>("\nEntering time manually... Press 0 to quit."+
                        "\n[yellow]Please follow this format: HH:mm:ss[/]");
                    if (timeInput == "0")
                    {
                        return null;
                    }
                    timeInput = DateTime.Now.ToString("yyyy-MM-dd ") + timeInput;
                    break;

                case ManualInsertChoice.SetCurrentDate:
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


        while (stopWatch.IsRunning)
        {
            Console.Clear();
            AnsiConsole.MarkupLine("[yellow]Session is currently being timed.[/]");
            AnsiConsole.MarkupLine($"The session has gone on for {stopWatch.Elapsed.ToString(@"hh\:mm\:ss")}.");
            AnsiConsole.MarkupLine("[dim]Press any key to end the session and save it to the database...[/]");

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

    internal static CodingSession? SessionSelectionPrompt()
    {
        List<CodingSession> sessionList = TableVisualisationEngine.GetSessionList();
        Dictionary<string, CodingSession?> promptOptions = new Dictionary<string, CodingSession?>();
        foreach (var session in sessionList)
        {
            promptOptions[$"#{session.Id}. {session.StartTime:dd MMM yyyy HH:mm:ss} (Duration: {session.Duration})"] = session;
        }
        promptOptions["Go Back"] = null;

        string userChoice = AnsiConsole.Prompt(new SelectionPrompt<string>()
            .Title("Select a session to delete.")
            .AddChoices(promptOptions.Keys));

        CodingSession? selectedSession = promptOptions[userChoice];

        return selectedSession;
    }

    internal static T PromptCreator<T>(string message) where T : struct,Enum
    {
        var choices = Enum.GetValues<T>()
        .Select(e => e.GetDisplayName())
        .ToList();

        var menuChoice = AnsiConsole.Prompt(new SelectionPrompt<string>()
            .Title(message)
            .AddChoices(choices));

        return Enum.GetValues<T>()
            .First(e => e.GetDisplayName() == menuChoice);
    } 
}
