using Domain.Models.Dbos;
using Domain.Models.Dtos.Actions;

namespace Domain.Models.Dtos.Objects;

public class GroupDto
{
    public Guid Id { get; set; }
    public string GroupName { get; set; } = null!;

    public Guid ApplicationUserId { get; set; }
    public List<Guid> Activities { get; set; } = [];
    public List<Guid> Members { get; set; } = [];

    public static GroupDto FromDbo(Group dbo)
    {
        return new GroupDto()
        {
            Id = dbo.Id,
            GroupName = dbo.GroupName,
            ApplicationUserId = dbo.ApplicationUserId,
            Members = dbo.Members.Select(x => x.Id).ToList(),
            Activities = dbo.Activities.Select(x => x.Id).ToList()
        };
    }
}