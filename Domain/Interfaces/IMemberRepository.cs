using Domain.Models.Dbos;
using Domain.Models.State;

namespace Domain.Interfaces;

public interface IMemberRepository
{
    Task<ResultState<decimal>> GetTotalAmountDueForActivityAsync(Guid? memberId, Guid? activityId);
    Task<ResultState<decimal>> GetTotalAmountDueForGroupAsync(Guid? memberId, Guid? groupId);
    Task<ResultState<MemberDto>> GetMemberAsync(Guid? memberId);
    Task<ResultState<List<ActivityDto>>> GetActivitiesAsync(Guid? memberId, bool includeArchived = false);
    Task<decimal> GetBalanceAsync(Guid? memberId);
}