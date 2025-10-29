namespace Domain.Models.Dbos;

public class MemberDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;

    public Guid GroupId { get; set; }
    
    public ICollection<Guid> ActivityIds { get; set; } = [];
    public ICollection<Guid> DueIds { get; set; } = [];
    
    public bool DuesExempt { get; set; }
    public bool IsArchived { get; set; }

    public static MemberDto FromDbo(Member dbo)
    {
        return new MemberDto()
        {
            Id = dbo.Id,
            Name = dbo.Name,
            GroupId = dbo.GroupId,
            ActivityIds = dbo.Activities.Select(x=>x.Id).ToList(),
            DueIds = dbo.Dues.Select(x=>x.Id).ToList(),
            DuesExempt = dbo.DuesExempt,
            IsArchived = dbo.IsArchived,
        };
    }
}