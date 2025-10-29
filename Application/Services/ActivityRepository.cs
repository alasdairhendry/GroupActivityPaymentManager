using Domain.Enums;
using Domain.Interfaces;
using Domain.Models.Dbos;
using Domain.Models.Dtos.Actions;
using Domain.Models.State;

namespace Application.Services;

public class ActivityRepository : IActivityRepository
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDueService _dueService;
    private readonly ITransactionRepository _transactionRepository;

    public ActivityRepository(IUnitOfWork unitOfWork, IDueService dueService, ITransactionRepository transactionRepository)
    {
        _unitOfWork = unitOfWork;
        _dueService = dueService;
        _transactionRepository = transactionRepository;
    }

    public async Task<ResultStateId> CreateActivityAsync(ActivityCreateDto dto)
    {
        try
        {
            // Run a .Contains search as SelectedMemberIds shouldn't ever exceed 10-20
            // Re-work if required
            var members = (await _unitOfWork.GetRepository<Member>().QueryAsync(x => dto.SelectedMemberIds.Contains(x.Id))).ToList();

            var activity = new Activity()
            {
                Name = dto.Name,
                GroupId = dto.GroupId,
                Amount = dto.Amount,
                Members = members,
                ActivityType = dto.ActivityType,
                StartDate = dto.StartDate.ToUniversalTime(),
                DateCreated = DateTime.UtcNow
            };

            foreach (var member in members)
            {
                if (member.IsArchived)
                    return ResultStateId.Failed(ResultErrorType.Validation, $"Cannot add archived member {member.Name} to activity");

                // Only add due if member is eligible for one
                var due = new Due()
                {
                    Amount = dto.Amount,
                    MemberId = member.Id,
                    Activity = activity,
                    Description = $"Fee for {dto.Name}",
                    DateCreated = DateTime.UtcNow
                };

                if (member.DuesExempt)
                {
                    due.Amount = 0.0m;
                    due.Description += $" (Exempt)";
                    due.Exempt = true;
                }

                await _unitOfWork.GetRepository<Due>().InsertAsync(due);
            }

            await _unitOfWork.GetRepository<Activity>().InsertAsync(activity);
            await _unitOfWork.SaveAsync();
            return ResultStateId.Success(activity.Id);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<ResultStateBool> ArchiveActivity(Guid? activityId, bool refund)
    {
        try
        {
            var activity = await _unitOfWork.GetRepository<Activity>().QueryAsSingleAsync(
                x => x.Id == activityId,
                includeProperties: "Dues");

            if (activity == null)
                return ResultStateBool.Failed(ResultErrorType.Validation, "Activity not found");

            if (refund)
            {
                foreach (var due in activity.Dues)
                {
                    // TODO - If has been paid already??
                    var refundAmount = await _transactionRepository.GetRefundAmountForDueAsync(due);

                    if (refundAmount > 0)
                    {
                        await _transactionRepository.CreateTransactionAsync(new TransactionCreateDto()
                        {
                            Amount = refundAmount * -1.0m,
                            ActivityId = due.ActivityId,
                            MemberId = due.MemberId,
                            Notes = $"Refund for {activity.Name}"
                        });
                    }

                    due.IsArchived = true;

                    _unitOfWork.GetRepository<Due>().Update(due);
                }
            }

            activity.IsArchived = true;

            _unitOfWork.GetRepository<Activity>().Update(activity);
            await _unitOfWork.SaveAsync();

            return ResultStateBool.Success();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<ResultState<ActivityDto>> GetActivityAsync(Guid? activityId)
    {
        try
        {
            var dbo = await _unitOfWork.GetRepository<Activity>().QueryAsSingleAsync(x => x.Id == activityId,
                includeProperties: "Dues");

            if (dbo is null)
                return ResultState<ActivityDto>.Failed(ResultErrorType.Validation, "Activity not found");

            var dto = ActivityDto.FromDbo(dbo);

            return ResultState<ActivityDto>.Success(dto);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<ResultState<List<MemberDto>>> GetMembersAsync(Guid? activityId)
    {
        try
        {
            var dbo = await _unitOfWork.GetRepository<Activity>().QueryAsSingleAsync(x => x.Id == activityId,
                includeProperties: "Members");

            if (dbo is null)
                return ResultState<List<MemberDto>>.Failed(ResultErrorType.NotFound, "Activity not found");

            var dtos = new List<MemberDto>();

            foreach (var member in dbo.Members ?? [])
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

    public async Task<ResultState<List<MemberDto>>> GetNonMembersAsync(Guid? activityId)
    {
        try
        {
            var dbo = await _unitOfWork.GetRepository<Activity>().QueryAsSingleAsync(x => x.Id == activityId,
                includeProperties: "Members,Group.Members");

            if (dbo is null)
                return ResultState<List<MemberDto>>.Failed(ResultErrorType.NotFound, "Activity not found");

            var group = dbo.Group;
            var activityMembers = new List<Guid>();
            var dtos = new List<MemberDto>();

            foreach (var member in dbo.Members ?? [])
            {
                activityMembers.Add(member.Id);
            }

            foreach (var member in group.Members)
            {
                if (activityMembers.Contains(member.Id))
                    continue;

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

    public async Task<ResultStateBool> AddMemberAsync(Guid? activityId, Guid? memberId)
    {
        try
        {
            // TODO - If activity is finished, reject

            if (activityId is null || memberId is null)
                throw new ArgumentNullException();

            var activity = await _unitOfWork.GetRepository<Activity>().QueryAsSingleAsync(x => x.Id == activityId,
                includeProperties: "Members");

            if (activity is null)
                return ResultStateBool.Failed(ResultErrorType.Validation, "Activity not found");

            var member = await _unitOfWork.GetRepository<Member>().QueryAsSingleAsync(x => x.Id == memberId);

            if (member is null)
                return ResultStateBool.Failed(ResultErrorType.Validation, "Member not found");


            // Only add due if member is eligible for one
            if (member.IsArchived)
                return ResultStateBool.Failed(ResultErrorType.Validation, "Member is archived");

            var due = new Due()
            {
                Amount = activity.Amount,
                MemberId = memberId.Value,
                ActivityId = activityId,
                Description = $"Fee for {activity.Name}",
                DateCreated = DateTime.UtcNow,
            };

            if (member.DuesExempt)
            {
                due.Amount = 0.0m;
                due.Description += $" (Exempt)";
                due.Exempt = true;
            }

            await _unitOfWork.GetRepository<Due>().InsertAsync(due);

            activity.Members.Add(member);

            _unitOfWork.GetRepository<Activity>().Update(activity);
            await _unitOfWork.SaveAsync();

            return ResultStateBool.Success();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<ResultStateBool> RemoveMemberAsync(Guid? activityId, Guid? memberId)
    {
        try
        {
            // TODO - If activity is finished, reject

            if (activityId is null || memberId is null)
                throw new ArgumentNullException();

            var activity = await _unitOfWork.GetRepository<Activity>().QueryAsSingleAsync(x => x.Id == activityId,
                includeProperties: "Dues,ActivityMemberJoins");

            if (activity is null)
                return ResultStateBool.Failed(ResultErrorType.Validation, "Activity not found");

            var member = await _unitOfWork.GetRepository<Member>().QueryAsSingleAsync(x => x.Id == memberId);

            if (member is null)
                return ResultStateBool.Failed(ResultErrorType.Validation, "Member not found");

            // I guess find ALL existing dues in case we ever end up with dupes!?!?
            var existingDues = await _unitOfWork.GetRepository<Due>().QueryAsync(x => x.ActivityId == activityId && x.MemberId == memberId);

            // TODO - If transaction exists with memberId && activityId, add refund
            // TODO - If due has been paid, add credit to member

            foreach (var due in activity.Dues)
            {
                var refundAmount = await _transactionRepository.GetRefundAmountForDueAsync(due);

                if (refundAmount > 0)
                {
                    await _transactionRepository.CreateTransactionAsync(new TransactionCreateDto()
                    {
                        Amount = refundAmount * -1.0m,
                        ActivityId = due.ActivityId,
                        MemberId = due.MemberId,
                        Notes = $"Refund for {activity.Name}"
                    });
                }

                due.IsArchived = true;

                _unitOfWork.GetRepository<Due>().Update(due);
            }

            // Ensure we delete many-to-many join row 
            var memberJoin = activity.ActivityMemberJoins.FirstOrDefault(x => x.ActivityId == activityId && x.MemberId == memberId);

            if (memberJoin is not null)
                activity.ActivityMemberJoins.Remove(memberJoin);

            activity.Members.Remove(member);
            member.Activities.Remove(activity);

            _unitOfWork.GetRepository<Activity>().Update(activity);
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

    public async Task<ResultState<decimal>> GetTotalAmountDueAsync(Guid activityId)
    {
        try
        {
            var dues = await _unitOfWork.GetRepository<Due>().QueryAsync(x =>
                x.IsArchived == false &&
                x.ActivityId == activityId &&
                x.Member.IsArchived == false);

            var dueTransactions = await _unitOfWork.GetRepository<DueTransaction>().QueryAsync(x =>
                x.Due.ActivityId == activityId &&
                x.Due.Member.IsArchived == false);

            var amountRemaining = dues.Sum(x => x.Amount) - dueTransactions.Sum(x => x.AmountPaidFromTransaction);

            return ResultState<decimal>.Success(amountRemaining);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}