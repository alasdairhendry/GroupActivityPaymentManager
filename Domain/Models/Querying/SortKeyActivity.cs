using Domain.Interfaces;

namespace Domain.Models.Querying;

public class SortKeyActivity : ISortKey
{
    public const string StartDate = "Start Date";
    public const string DateCreated = "Date Created";
    public const string Name = "Name";

    public List<string> SortKeys =>
    [
        StartDate,
        DateCreated,
        Name
    ];
}