using Domain.Enums;
using Domain.Models.Dbos;
using Domain.Models.Dtos.Actions;
using Domain.Models.Dtos.Objects;
using Domain.Models.State;

namespace Domain.Interfaces;

public interface IGroupRepository
{
    Task<ResultStateId> CreateGroupAsync(GroupCreateDto dto);
    Task<ResultStateBool> CreateMemberAsync(Guid? groupId, GroupMemberCreateDto dto);
    Task<ResultStateBool> ArchiveMemberAsync(Guid? memberId);
    Task<ResultState<List<GroupDto>>> GetGroupsForUserAsync(Guid? userId);

    Task<ResultState<GroupDto?>> GetGroupAsync(Guid? groupid);

    // Task<ResultState<List<ActivityDto>>> GetActivities(Guid? groupId);
    Task<ResultState<QueryFilterResponse<ActivityDto>>> GetActivitiesAsync(Guid? groupId, QueryFilter? filter = null);
    
    
    Task<ResultState<List<MemberDto>>> GetMembers(Guid? groupId, MemberStatus status);
    Task<ResultState<List<ActivityDto>>> GetUpcomingActivitiesAsync(Guid? groupId);
    Task<ResultState<decimal>> GetTotalAmountDueAsync(Guid groupId);
    Task<ResultState<int>> GetActivityCountAsync(Guid? groupId, bool includeArchived = false);
}