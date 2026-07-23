using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace CodingTracker2;

internal class Enums
{
internal enum MainMenuOptions
    {
        [Display(Name = "Add Session" )]
        AddSession,
        [Display(Name = "Show Session History")]
        ShowSessionList,
        [Display(Name = "Delete a Session")]
        DeleteASession,
        [Display(Name = "Update a Session")]
        UpdateASession,
        [Display(Name = "Leave")]
        Leave
    }
internal enum InsertChoice
    {
        [Display(Name = "Manually")]
        Manually,
        [Display(Name = "Stopwatch")]
        Stopwatch,
        [Display(Name = "Go Back")]
        GoBack
    }
    internal enum ManualInsertChoice
    {
        [Display(Name = "Set Date and Time")]
        SetDateAndTime,
        [Display(Name = "Set Time")]
        SetTime,
        [Display(Name = "Set Current Date and Time")]
        SetCurrentDate,
        [Display(Name = "Go Back To Menu")]
        GoBack
    }

    internal enum FilterChoice
    {
        [Display(Name = "Today")]
        Today,
        [Display(Name = "This Week")]
        ThisWeek,
        [Display(Name = "This Month")]
        ThisMonth,
        [Display(Name = "This Year")]
        ThisYear,
        [Display(Name = "Custom Range")]
        CustomRange,
        [Display(Name = "Get All Sessions")]
        GetAllSessions,
        [Display(Name = "Go Back To Menu")]
        GoBack,
    }

    internal enum SortChoice
    {
        [Display(Name = "Ascending")]
        Ascending,
        [Display(Name = "Descending")]
        Descending,
        [Display(Name = "Go Back To Menu")]
        GoBack
     }
}

public static class EnumExtensions
{
    public static string GetDisplayName(this Enum enumValue)
    {
        var displayAttribute = enumValue.GetType()
            .GetMember(enumValue.ToString())
            .First()
            .GetCustomAttribute<DisplayAttribute>();

        return displayAttribute?.Name ?? enumValue.ToString();
    }
}