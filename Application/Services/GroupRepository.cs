using Domain.Enums;
using Domain.Extensions;
using Domain.Interfaces;
using Domain.Models.Dbos;
using Domain.Models.Dtos.Actions;
using Domain.Models.Dtos.Objects;
using Domain.Models.Querying;
using Domain.Models.State;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class GroupRepository : IGroupRepository
{
    private readonly ILogger<GroupRepository> _logger;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDueService _dueService;

    public GroupRepository(ILogger<GroupRepository> logger, IUnitOfWork unitOfWork, IDueService dueService)
    {
        _logger = logger;
        _unitOfWork = unitOfWork;
        _dueService = dueService;
    }

    public async Task<ResultStateId> CreateGroupAsync(GroupCreateDto dto)
    {
        try
        {
            var group = new Group()
            {
                Id = Guid.NewGuid(),
                GroupName = dto.GroupName,
                ApplicationUserId = dto.ApplicationUserId,
                Activities = [],
                Members = [],
            };

            await _unitOfWork.GetRepository<Group>().InsertAsync(group);
            await _unitOfWork.SaveAsync();

            return ResultStateId.Success(group.Id);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<ResultStateBool> CreateMemberAsync(Guid? groupId, GroupMemberCreateDto dto)
    {
        try
        {
            var group = await _unitOfWork.GetRepository<Group>().GetAsync(groupId);

            if (group is null)
                return ResultStateBool.Failed();

            Member memberEntity = new Member()
            {
                Name = dto.Name,
                GroupId = dto.GroupId,
                Dues = []
            };

            await _unitOfWork.GetRepository<Member>().InsertAsync(memberEntity);

            group.Members.Add(memberEntity);

            _unitOfWork.GetRepository<Group>().Update(group);
            await _unitOfWork.SaveAsync();

            return ResultStateBool.Success();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<ResultStateBool> ArchiveMemberAsync(Guid? memberId)
    {
        try
        {
            var member = await _unitOfWork.GetRepository<Member>().GetAsync(memberId);

            if (member is null)
                return ResultStateBool.Failed(ResultErrorType.NotFound, "Member not found");

            if (member.IsArchived)
                return ResultStateBool.Failed(ResultErrorType.Validation, "Member already archived");

            member.IsArchived = true;

            _unitOfWork.GetRepository<Member>().Update(member);
            await _unitOfWork.SaveAsync();

            return ResultStateBool.Success();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<ResultState<List<GroupDto>>> GetGroupsForUserAsync(Guid? userId)
    {
        try
        {
            var groups = await _unitOfWork.GetRepository<Group>().QueryAsync(x => x.ApplicationUserId == userId,
                includeProperties: "Members,Activities");

            return ResultState<List<GroupDto>>.Success(groups.Select(GroupDto.FromDbo).ToList());
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<ResultState<GroupDto?>> GetGroupAsync(Guid? groupid)
    {
        try
        {
            var group = await _unitOfWork.GetRepository<Group>().QueryAsSingleAsync(x => x.Id == groupid,
                includeProperties: "Members,Activities");

            if (group is null)
                return ResultState<GroupDto?>.Failed(ResultErrorType.NotFound, "Group not found");

            return ResultState<GroupDto?>.Success(GroupDto.FromDbo(group));
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<ResultState<List<MemberDto>>> GetMembers(Guid? groupId, MemberStatus status)
    {
        try
        {
            var dbos = await _unitOfWork.GetRepository<Member>().QueryAsync(x => x.GroupId == groupId,
                includeProperties: "Dues");

            if (status == MemberStatus.Active)
                dbos = dbos.Where(x => x.IsArchived == false);
            else if (status == MemberStatus.Archived)
                dbos = dbos.Where(x => x.IsArchived == true);

            var dtos = new List<MemberDto>();

            foreach (var member in dbos)
            {
                dtos.Add(MemberDto.FromDbo(member));
            }

            return ResultState<List<MemberDto>>.Success(dtos);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<ResultState<QueryFilterResponse<ActivityDto>>> GetActivitiesAsync(Guid? groupId, QueryFilter? queryFilter = null)
    {
        queryFilter ??= new QueryFilter();
        var response = new QueryFilterResponse<ActivityDto>(queryFilter);

        try
        {
            IOrderedQueryable<Activity>? OrderBy(IQueryable<Activity> queryable)
            {
                switch (queryFilter.SortOrder)
                {
                    case SortKeyActivity.StartDate:
                        return queryable.OrderByDirection(x => x.StartDate, queryFilter.Descending);

                    case SortKeyActivity.DateCreated:
                        return queryable.OrderByDirection(x => x.DateCreated, queryFilter.Descending);

                    case SortKeyActivity.Name:
                        return queryable.OrderByDirection(x => x.Name, queryFilter.Descending);

                    default:
                        _logger.LogWarning($"SortKey {queryFilter.SortOrder} does not exist in {nameof(SortKeyActivity)}");
                        break;
                }

                return null;
            }

            var dbos = await _unitOfWork.GetRepository<Activity>().SearchAsync(queryFilter,
                x => x.GroupId == groupId && x.IsArchived == false,
                includeProperties: "Dues",
                orderBy: OrderBy);

            var dtos = new List<ActivityDto>();

            foreach (var activity in dbos.Items)
            {
                dtos.Add(ActivityDto.FromDbo(activity));
            }

            response.Items = dtos;
            response.CloneValues(dbos);

            return ResultState<QueryFilterResponse<ActivityDto>>.Success(response);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<ResultState<int>> GetActivityCountAsync(Guid? groupId, bool includeArchived = false)
    {
        try
        {
            var result = 0;

            if (includeArchived)
                result = await _unitOfWork.GetRepository<Activity>().GetCountAsync(x =>
                    x.GroupId == groupId);
            else
                result = await _unitOfWork.GetRepository<Activity>().GetCountAsync(x =>
                    x.GroupId == groupId &&
                    x.IsArchived == false);

            return ResultState<int>.Success(result);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<ResultState<List<ActivityDto>>> GetUpcomingActivitiesAsync(Guid? groupId)
    {
        try
        {
            var dbos = await _unitOfWork.GetRepository<Activity>().QueryAsync(
                x => x.GroupId == groupId && x.IsArchived == false && x.StartDate >= DateTime.UtcNow,
                offset: 0,
                limit: 5,
                includeProperties: "Dues",
                orderBy: queryable => queryable.OrderBy(x => x.StartDate));

            var dtos = new List<ActivityDto>();

            foreach (var activity in dbos)
            {
                dtos.Add(ActivityDto.FromDbo(activity));
            }

            return ResultState<List<ActivityDto>>.Success(dtos);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<ResultState<decimal>> GetTotalAmountDueAsync(Guid groupId)
    {
        try
        {
            var dues = await _unitOfWork.GetRepository<Due>().QueryAsync(x =>
                x.IsArchived == false && 
                x.Member.GroupId == groupId &&
                x.Member.IsArchived == false);

            var transactions = await _unitOfWork.GetRepository<Transaction>().QueryAsync(x =>
                x.Member.GroupId == groupId &&
                x.Member.IsArchived == false);

            var amountRemaining = dues.Sum(x => x.Amount) - transactions.Sum(x => x.Amount);

            return ResultState<decimal>.Success(amountRemaining);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}