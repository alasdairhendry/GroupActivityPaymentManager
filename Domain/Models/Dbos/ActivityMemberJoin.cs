namespace Domain.Models.Dbos;

public class ActivityMemberJoin
{
    // public Guid Id { get; set; }
    
    // FK many-to-many
    public Guid ActivityId { get; set; }
    // FK many-to-many navigation
    public Activity Activity { get; set; }
    
    // FK many-to-many
    public Guid MemberId { get; set; }
    // FK many-to-many navigation
    public Member Member { get; set; }
}