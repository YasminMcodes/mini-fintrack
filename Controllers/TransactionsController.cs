using Microsoft.AspNetCore.Mvc;
using MiniFinTrack.Api.Models;
using MiniFinTrack.Api.Services;
using MiniFinTrack.Api.Dtos;

namespace MiniFinTrack.Api.Controllers;

[ApiController]
[Route("api/transactions")]
public class TransactionsController : ControllerBase
{
    private readonly TransactionStore _store;

    public TransactionsController(TransactionStore store)
    {
        _store = store;
    }

    [HttpGet]
    public IActionResult GetAllTransactions()
    {
        return Ok(_store.GetAll());
    }

    [HttpGet("{id:int}")]
    public IActionResult GetTransactionById(int id)
    {
        Transaction? transaction = _store.GetById(id);
        if(transaction == null)
        {
            return NotFound();
        } 
        return Ok(transaction);
    }

    [HttpPost]
    public IActionResult CreateTransaction([FromBody] CreateTransactionDto dto)
    {
        Transaction transaction = new Transaction
        {
        Description = dto.Description,
        Amount = dto.Amount,
        Category = dto.Category
        };
        Transaction createdTransaction = _store.AddTransaction(transaction);

        return CreatedAtAction(
            nameof(GetTransactionById),
            new { id = createdTransaction.Id},
            createdTransaction
        );
    }

    [HttpPut("{id:int}")]
    public IActionResult UpdateTransaction(int id,[FromBody] UpdateTransactionDto dto)
    {
        Transaction transaction = new Transaction
        {
        Description = dto.Description,
        Amount = dto.Amount,
        Category = dto.Category
        };
        bool updated = _store.UpdateTransaction(id, transaction);
        if(updated)
        {
            return NoContent();
        } else
        {
            return NotFound();
        }
    }

    [HttpDelete("{id:int}")]
    public IActionResult DeleteTransaction(int id)
    {
        if(_store.DeleteTransaction(id))
        {
            return NoContent();
        } else
        {
           return NotFound();
        }
    }
    
}