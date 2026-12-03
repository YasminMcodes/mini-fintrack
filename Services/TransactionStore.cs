using MiniFinTrack.Api.Models;
namespace MiniFinTrack.Api.Services;
public class TransactionStore
{
    private readonly List<Transaction> _transactions = new()
    {
        new Transaction
        {
            Id = 1,
            Description = "Salary",
            Amount = 2500m,
            Category = "Income"
        },
        new Transaction
        {
            Id = 2,
            Description = "Rent",
            Amount = 750m,
            Category = "Expense"
        }
    };
    private int _nextId = 3;
    private readonly object _lock = new();


    public List<Transaction> GetAll()
    { 
        lock(_lock)
        {
        return _transactions.ToList();
        }
    }

    public Transaction? GetById(int id)
    {
        lock(_lock)
        {
        return _transactions.FirstOrDefault(t => t.Id == id);
        }
    }
    public Transaction AddTransaction(Transaction transaction)
    {
        lock (_lock)
        {
            transaction.Id = _nextId;
            _nextId++;

            _transactions.Add(transaction);

            return transaction;
        }
    }
    public bool UpdateTransaction(int id, Transaction updatedTransaction)
    {
        lock(_lock)
        {
          Transaction? existingTransaction  =  _transactions.FirstOrDefault(t => t.Id == id);
          if(existingTransaction == null)
            {
                return false;

            } else
            {
                existingTransaction.Amount = updatedTransaction.Amount;
                existingTransaction.Category = updatedTransaction.Category;
                existingTransaction.Description = updatedTransaction.Description;
                return true;
            }
        }
    }
    public bool DeleteTransaction(int id)
    {
        lock(_lock)
        {
            Transaction? existingTransaction  =  _transactions.FirstOrDefault(t => t.Id == id);
            if(existingTransaction == null)
            {
                return false;
            } else
            {
               return _transactions.Remove(existingTransaction);
                
            }
        }
    }
}
