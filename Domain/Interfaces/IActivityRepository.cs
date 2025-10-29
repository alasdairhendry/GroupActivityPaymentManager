using Domain.Models.Dbos;
using Domain.Models.Dtos.Actions;
using Domain.Models.State;

namespace Domain.Interfaces;

public interface  IActivityRepository
{
    Task<ResultStateId> CreateActivityAsync(ActivityCreateDto dto);
    Task<ResultState<decimal>> GetTotalAmountDueAsync(Guid activityId);
    Task<ResultState<ActivityDto>> GetActivityAsync(Guid? activityId);
    Task<ResultState<List<MemberDto>>> GetMembersAsync(Guid? activityId);
    Task<ResultState<List<MemberDto>>> GetNonMembersAsync(Guid? activityId);
    Task<ResultStateBool> AddMemberAsync(Guid? activityId, Guid? memberId);
    Task<ResultStateBool> RemoveMemberAsync(Guid? activityId, Guid? memberId);
    Task<ResultStateBool> ArchiveActivity(Guid? activityId, bool refund);
}