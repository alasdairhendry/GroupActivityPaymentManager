using Domain.Enums;

namespace Domain.Models.Dbos;

public class ActivityDto
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public decimal Amount { get; private set; }
    public Guid GroupId { get; private set; }
    public List<Guid> GroupMemberIds { get; private set; } = [];
    public ActivityType ActivityType { get; private set; }
    public DateTime StartDate { get; set; }
    public DateTime DateCreated { get; set; }
    public bool IsArchived { get; set; }

    public static ActivityDto FromDbo(Activity dbo)
    {
        return new ActivityDto()
        {
            Id = dbo.Id,
            Name = dbo.Name,
            Amount = dbo.Amount,
            GroupId = dbo.GroupId,
            GroupMemberIds = dbo.Members?.Select(x => x.Id).ToList() ?? [],
            ActivityType = dbo.ActivityType,
            StartDate = dbo.StartDate,
            DateCreated = dbo.DateCreated,
            IsArchived = dbo.IsArchived
        };
    }
}