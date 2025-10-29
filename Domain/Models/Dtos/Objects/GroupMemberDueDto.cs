namespace Domain.Models.Dbos;

public class GroupMemberDueDto
{
    public Guid Id { get; set; }

    public Guid? GroupMemberId { get; set; }
    public Guid? ActivityId { get; set; }

    public decimal Amount { get; set; }
    // public bool Paid { get; set; }
    
    public static GroupMemberDueDto FromDbo(Due dbo)
    {
        return new GroupMemberDueDto()
        {
            Id = dbo.Id, 
            GroupMemberId = dbo.MemberId,
            ActivityId = dbo.ActivityId,
            Amount = dbo.Amount,
            // Paid = dbo.Paid
        };
    }
}