using Domain.Models.Dbos;

namespace Domain.Interfaces;

public interface IDueService
{
    public bool IsPaid(Due due, List<Transaction> existingTransactions);
    public decimal AmountRemaining(Due due, List<Transaction> existingTransactions);
}