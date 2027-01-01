using Microsoft.AspNetCore.Mvc;
using MiniFinTrack.Api.Models;
using MiniFinTrack.Api.Dtos;
using MiniFinTrack.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace MiniFinTrack.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/transactions")]
public class TransactionsController : ControllerBase
{

    private readonly FinTrackDbContext _context;
    private readonly ILogger<TransactionsController> _logger;

    public TransactionsController(FinTrackDbContext context, ILogger<TransactionsController> logger )
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllTransactions([FromQuery] TransactionQueryParameters query)
    {
        int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        IQueryable<Transaction> transactions = _context.Transactions
                              .AsNoTracking()
                              .Where(t=>t.UserId == userId);
        
        if(!string.IsNullOrWhiteSpace(query.Type))
        {
            transactions = transactions.Where(t => t.Type == query.Type);
        }
        if (!string.IsNullOrWhiteSpace(query.Category))
        {
            transactions = transactions.Where(t => t.Category == query.Category);
        }
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            transactions = transactions.Where(t =>   EF.Functions.ILike(t.Description, $"%{query.Search}%"));
        }
        bool desc = string.Equals(query.SortDir, "desc", StringComparison.OrdinalIgnoreCase);

       transactions = query.SortBy?.ToLower() switch
        {
            "amount" => desc
                ? transactions.OrderByDescending(t => t.Amount).ThenBy(t => t.Id)
                : transactions.OrderBy(t => t.Amount).ThenBy(t => t.Id),
            "description" => desc
                ? transactions.OrderByDescending(t => t.Description).ThenBy(t => t.Id)
                : transactions.OrderBy(t => t.Description).ThenBy(t => t.Id),
            "date" => desc
                ? transactions.OrderByDescending(t => t.Date).ThenBy(t => t.Id)
                : transactions.OrderBy(t => t.Date).ThenBy(t=>t.Id),
                _ => transactions.OrderByDescending(t=> t.Date).ThenBy(t => t.Id),
        };
        int page = Math.Max(query.Page,1);
        int pageSize = Math.Clamp(query.PageSize,1,20);
        int totalCount = await transactions.CountAsync();
        List<Transaction> result = await transactions
                                                    .Skip((page-1)*pageSize)
                                                    .Take(pageSize)
                                                    .ToListAsync();
        return Ok(new PagedResult<Transaction>
        {
            Items = result,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetTransactionById(int id)
    {
        int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        Transaction? transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.Id ==id && t.UserId == userId);
        if(transaction == null)
        {
            return NotFound();
        } 
        return Ok(transaction);
    }

    [HttpPost]
    public async Task<IActionResult> CreateTransaction([FromBody] CreateTransactionDto dto)
    {
        int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        Transaction transaction = new Transaction
        {
        Description = dto.Description,
        Amount = dto.Amount,
        Type = dto.Type,
        Category = dto.Category,
        Date = dto.Date!.Value,
        UserId = userId
        };
        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Transaction {Id} was created",transaction.Id);

        return CreatedAtAction(
            nameof(GetTransactionById),
            new { id = transaction.Id},
            transaction
        );
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateTransaction(int id,[FromBody] UpdateTransactionDto dto)
    {
        int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        Transaction? transaction = await _context.Transactions.FirstOrDefaultAsync(t=> t.Id == id && t.UserId == userId);
        if(transaction == null)
        {
            return NotFound();
        } 
        transaction.Description = dto.Description;
        transaction.Amount = dto.Amount;
        transaction.Type = dto.Type;
        transaction.Category = dto.Category;
        transaction.Date = dto.Date!.Value;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteTransaction(int id)
    {
        int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        Transaction? transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
        if(transaction == null)
        {
        _logger.LogWarning("Transaction {Id} was not found",id);
            return NotFound();
        } 
         _context.Transactions.Remove(transaction);
         await _context.SaveChangesAsync();
         _logger.LogInformation("Transaction {Id} was deleted", transaction.Id);
          return NoContent();
    }
    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary()
    {  
        int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        decimal income =await _context.Transactions
                        .Where(t => t.UserId == userId)
                        .Where(t => t.Type == "Income")
                        .SumAsync(t => t.Amount)
                        ;
        decimal expenses = await _context.Transactions
                        .Where(t => t.UserId == userId)
                        .Where(t => t.Type == "Expense") 
                        .SumAsync(t => t.Amount);

        return Ok(new TransactionSummaryDto
        {
            TotalIncome = income,
            TotalExpenses = expenses
        });
    }
    
}