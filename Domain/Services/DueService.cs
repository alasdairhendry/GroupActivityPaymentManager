using Domain.Interfaces;
using Domain.Models.Dbos;

namespace Domain.Services;

public class DueService : IDueService
{
    public bool IsPaid(Due due, List<Transaction> existingTransactions)
    {
        var totalPaid = existingTransactions.Sum(x => x.Amount);

        if (totalPaid >= due.Amount)
            return true;

        return false;
    }

    public decimal AmountRemaining(Due due, List<Transaction> existingTransactions)
    {
        var totalPaid = existingTransactions.Sum(x => x.Amount);

        if (totalPaid >= due.Amount)
            return 0.0m;

        if (totalPaid < 0)
            return due.Amount;

        return due.Amount - totalPaid;
    }
}