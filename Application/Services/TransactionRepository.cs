using Domain.Enums;
using Domain.Interfaces;
using Domain.Models.Dbos;
using Domain.Models.Dtos.Actions;
using Domain.Models.State;

namespace Application.Services;

public class TransactionRepository : ITransactionRepository
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDueService _dueService;

    public TransactionRepository(IUnitOfWork unitOfWork, IDueService dueService)
    {
        _unitOfWork = unitOfWork;
        _dueService = dueService;
    }

    public async Task<ResultStateId> CreateTransactionAsync(TransactionCreateDto dto)
    {
        try
        {
            // If there is a target Due, link it
            var targetDue = await _unitOfWork.GetRepository<Due>().GetAsync(dto.DueId);

            if (targetDue is null && dto.DueId is not null)
                return ResultStateId.Failed(ResultErrorType.NotFound, "Target Due not found");

            DueTransaction? dueTransaction = null;
            var dateTime = DateTime.UtcNow;

            if (targetDue is not null)
            {
                // Calculate how much of the transaction amount should be placed into the dueTransaction
                var amountToPay = Math.Min(targetDue.Amount, dto.Amount);

                dueTransaction = new DueTransaction()
                {
                    DueId = targetDue.Id,
                    AmountPaidFromTransaction = amountToPay,
                    DatePaid = dateTime
                };
            }

            var transaction = new Transaction()
            {
                Amount = dto.Amount,
                MemberId = dto.MemberId,
                ActivityId = dto.ActivityId,
                Notes = dto.Notes,
                DateCreated = dateTime
            };

            if (dueTransaction is not null)
            {
                transaction.DueTransactions.Add(dueTransaction);
            }

            await _unitOfWork.GetRepository<Transaction>().InsertAsync(transaction);
            await _unitOfWork.SaveAsync();

            return ResultStateId.Success(transaction.Id);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<ResultStateBool> AddDueToTransaction(Guid? transactionId, Guid? dueId)
    {
        try
        {
            // If there is a target Due, link it
            var targetDue = await _unitOfWork.GetRepository<Due>().GetAsync(dueId);
            var targetTransaction = await _unitOfWork.GetRepository<Transaction>().GetAsync(transactionId);

            if (targetDue is null)
                return ResultStateBool.Failed(ResultErrorType.Validation, "Due not found");

            if (targetTransaction is null)
                return ResultStateBool.Failed(ResultErrorType.Validation, "Transaction not found");

            // targetTransaction.Dues.Add(targetDue);

            _unitOfWork.GetRepository<Transaction>().Update(targetTransaction);
            await _unitOfWork.SaveAsync();

            return ResultStateBool.Success();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<ResultState<Guid?>> GetDueIdForActivityMemberAsync(Guid? activityId, Guid? memberId)
    {
        try
        {
            var targetDue = await _unitOfWork.GetRepository<Due>().QueryAsSingleAsync(x => x.ActivityId == activityId && x.MemberId == memberId);
            
            if(targetDue is null)
                return ResultState<Guid?>.Failed(ResultErrorType.NotFound, "Due not found");
            
            return ResultState<Guid?>.Success(targetDue.Id);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<decimal> GetAmountRemainingForDueAsync(Guid? dueId)
    {
        try
        {
            var due = await _unitOfWork.GetRepository<Due>().GetAsync(dueId);

            if (due is null)
                return 0.0m;
            
            var dueTransactions = await _unitOfWork.GetRepository<DueTransaction>().QueryAsync(x=>
                x.DueId == dueId);

            var result = due.Amount - dueTransactions.Sum(x => x.AmountPaidFromTransaction);
            return result;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
    
    public async Task<decimal> GetRefundAmountForDueAsync(Due due)
    {
        try
        {
            var dueTransactions = await _unitOfWork.GetRepository<DueTransaction>().QueryAsync(x => x.DueId == due.Id);
            
            var sum = dueTransactions.Sum(x => x.AmountPaidFromTransaction);
            
            // var transaction = await _unitOfWork.GetRepository<Transaction>().QueryAsSingleAsync(x =>
                // x.ActivityId == activity.Id &&
                // x.MemberId == due.MemberId);

            // if (transaction is null)
                // return 0.0m;

            if (sum < due.Amount)
                return sum;

            return due.Amount;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<ResultState<decimal>> GetAmountRemainingAsync(Guid? dueId)
    {
        try
        {
            // TODO
            var due = await _unitOfWork.GetRepository<Due>().QueryAsSingleAsync(x => x.Id == dueId);
            // var existingTransactions = (await _unitOfWork.GetRepository<Transaction>().QueryAsync(x => x.DueId == dueId)).ToList();

            if (due is null)
                return ResultState<decimal>.Failed(ResultErrorType.NotFound, "Due not found");

            // var amountRemaining = _dueService.AmountRemaining(due, existingTransactions);
            // return ResultState<decimal>.Success(amountRemaining);
            return ResultState<decimal>.Success(0);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}