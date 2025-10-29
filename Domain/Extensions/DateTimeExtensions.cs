namespace Domain.Extensions;

public static class DateTimeExtensions
{
    public static string ToActivityNameFormat(this DateTime dateTime)
    {
        //ddd dd MMM - HH:mm
        string suffix = dateTime.Day.ToOccurrenceSuffix();

        var result = dateTime.ToString($"ddd, ddnn MMM - HH:mm").Replace("nn", suffix);

        if (dateTime.Date == DateTime.Today)
            result = $"Today - {dateTime:HH:mm}";
        else if (dateTime.Date == DateTime.Today.AddDays(1))
            result = $"Tomorrow - {dateTime:HH:mm}";
        else if (dateTime - DateTime.Now < TimeSpan.FromDays(7))
            result = dateTime.ToString($"dddd - HH:mm").Replace("nn", suffix);

        return result;
    }

    public static string ToOccurrenceSuffix(this int integer)
    {
        switch (integer % 100)
        {
            case 11:
            case 12:
            case 13:
                return "th";
        }

        switch (integer % 10)
        {
            case 1:
                return "st";
            case 2:
                return "nd";
            case 3:
                return "rd";
            default:
                return "th";
        }
    }
}