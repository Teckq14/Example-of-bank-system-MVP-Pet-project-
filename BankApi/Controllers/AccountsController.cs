using BankApi.Data;
using BankApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BankApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountsController : ControllerBase
{
    private readonly BankDbContext _context;

    public AccountsController(BankDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Account>>> GetAccounts()
    {
        return await _context.Accounts.ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<Account>> CreateAccount(Account account)
    {
        _context.Accounts.Add(account);
        await _context.SaveChangesAsync(); 

        return CreatedAtAction(nameof(GetAccounts), new { id = account.Id }, account);
    }

[HttpGet("{id}")]
public async Task<ActionResult<Account>> GetAccount(int id)
{
    var account = await _context.Accounts
        .Include(a => a.Transactions)
        .FirstOrDefaultAsync(a => a.Id == id);

    if (account == null)
    {
        return NotFound("Счет не найден");
    }

    return account;
}

[HttpPost("{id}/deposit")]
public async Task<IActionResult> Deposit(int id, [FromBody] decimal amount)
{
    if (amount <= 0)
    {
        return BadRequest("Сумма пополнения должна быть больше нуля");
    }

    var account = await _context.Accounts.FindAsync(id);
    if (account == null)
    {
        return NotFound("Счет не найден");
    }

    account.Balance += amount;

    // Создаем запись о транзакции
    var transaction = new Transaction
    {
        AccountId = id,
        Amount = amount,
        Type = "Deposit"
    };

    _context.Transactions.Add(transaction);
    await _context.SaveChangesAsync(); 
    return Ok(account);
}

[HttpPost("{id}/withdraw")]
public async Task<IActionResult> Withdraw(int id, [FromBody] decimal amount)
{
    if (amount <= 0)
    {
        return BadRequest("Сумма снятия должна быть больше нуля");
    }

    var account = await _context.Accounts.FindAsync(id);
    if (account == null)
    {
        return NotFound("Счет не найден");
    }

    if (account.Balance < amount)
    {
        return BadRequest("Недостаточно средств на счете");
    }

    account.Balance -= amount;

    var transaction = new Transaction
    {
        AccountId = id,
        Amount = amount,
        Type = "Withdraw"
    };

    _context.Transactions.Add(transaction);
    await _context.SaveChangesAsync();
    return Ok(account);
}
}
