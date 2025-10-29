using System.Linq.Expressions;
using Domain.Enums;
using Domain.Interfaces;
using Domain.Models.Dbos;
using Domain.Models.State;

namespace Application.Services;

public class MemberRepository : IMemberRepository
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDueService _dueService;

    public MemberRepository(IUnitOfWork unitOfWork, IDueService dueService)
    {
        _unitOfWork = unitOfWork;
        _dueService = dueService;
    }

    public async Task<ResultState<decimal>> GetTotalAmountDueForActivityAsync(Guid? memberId, Guid? activityId)
    {
        try
        {
            var dues = await _unitOfWork.GetRepository<Due>().QueryAsync(x =>
                // x.IsArchived == false &&
                x.ActivityId == activityId &&
                x.MemberId == memberId);

            var transactions = await _unitOfWork.GetRepository<Transaction>().QueryAsync(x =>
                x.ActivityId == activityId &&
                x.MemberId == memberId);

            var amountRemaining = dues.Sum(x => x.Amount) - transactions.Sum(x => x.Amount);

            return ResultState<decimal>.Success(amountRemaining);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<ResultState<decimal>> GetTotalAmountDueForGroupAsync(Guid? memberId, Guid? groupId)
    {
        try
        {
            var dues = await _unitOfWork.GetRepository<Due>().QueryAsync(x =>
                x.IsArchived == false &&
                x.Member.GroupId == groupId &&
                x.MemberId == memberId);

            var transactions = await _unitOfWork.GetRepository<Transaction>().QueryAsync(x =>
                x.Member.GroupId == groupId &&
                x.MemberId == memberId);

            var amountRemaining = dues.Sum(x => x.Amount) - transactions.Sum(x => x.Amount);

            return ResultState<decimal>.Success(amountRemaining);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<ResultState<MemberDto>> GetMemberAsync(Guid? memberId)
    {
        try
        {
            var member = await _unitOfWork.GetRepository<Member>().QueryAsSingleAsync(x => x.Id == memberId,
                includeProperties: "Group,Dues");

            if (member is null)
                return ResultState<MemberDto>.Failed(ResultErrorType.NotFound, "Member not found");

            return ResultState<MemberDto>.Success(MemberDto.FromDbo(member));
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<decimal> GetBalanceAsync(Guid? memberId)
    {
        try
        {
            var dues = await _unitOfWork.GetRepository<Due>().QueryAsync(x =>
                x.IsArchived == false && 
                x.MemberId == memberId);

            var transactions = await _unitOfWork.GetRepository<Transaction>().QueryAsync(x =>
                x.MemberId == memberId);

            var amountRemaining = dues.Sum(x => x.Amount) - transactions.Sum(x => x.Amount);

            return amountRemaining;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<ResultState<List<ActivityDto>>> GetActivitiesAsync(Guid? memberId, bool includeArchived = false)
    {
        try
        {
            var member = await _unitOfWork.GetRepository<Member>().QueryAsSingleAsync(
                includeProperties: "Activities");

            if (member is null)
                return ResultState<List<ActivityDto>>.Failed(ResultErrorType.NotFound, "Member not found");

            var activities = member.Activities.Where(x => x.IsArchived == false);

            if (includeArchived)
                activities = member.Activities;

            var dtos = activities.Select(ActivityDto.FromDbo).ToList();

            return ResultState<List<ActivityDto>>.Success(dtos);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}