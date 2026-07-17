using Spectre.Console;
using System.Collections.Generic;

namespace CodingTracker2;

internal class UserInterface
{
    static CRUD_Controller controller = new CRUD_Controller();
    internal static void CreateMenu()
    {
        controller.CreateTable();
        Console.Clear();
        var userChoice = AnsiConsole.Prompt(new SelectionPrompt<string>()
            .Title("Welcome to CodingTracker. \n[yellow]What would you like to do?[/]")
            .AddChoices("Add Session", "Show Session List", "Delete a Session", "Update a Session", "Leave"));

        switch (userChoice)
        {
            case "Add Session":
                controller.Insert();
                break;
   
            case "Show Session List":
                controller.ShowSessionList(); 
                break;
/*
            case "Delete a Session":
            case "Update a Session":*/

            case "Leave":
                Environment.Exit(1);
                break;

            default:
                return;
        }
    }
}
