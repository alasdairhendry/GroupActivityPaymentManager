using Domain.Models.Dbos;
using Domain.Models.Dtos.Actions;
using Domain.Models.State;

namespace Domain.Interfaces;

public interface ITransactionRepository
{
    Task<ResultStateId> CreateTransactionAsync(TransactionCreateDto dto);
    Task<decimal> GetRefundAmountForDueAsync(Due due);
    Task<ResultStateBool> AddDueToTransaction(Guid? transactionId, Guid? dueId);
    Task<ResultState<Guid?>> GetDueIdForActivityMemberAsync(Guid? activityId, Guid? memberId);
    Task<decimal> GetAmountRemainingForDueAsync(Guid? dueId);
}