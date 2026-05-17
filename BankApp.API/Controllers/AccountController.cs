using Microsoft.AspNetCore.Mvc;
using BankApp.Application.Services;

namespace BankApp.API.Controllers;

[ApiController]
[Route("api/account")]
public class AccountController : ControllerBase
{
    private readonly AccountService _service;

    public AccountController(AccountService service)
    {
        _service = service;
    }

    [HttpGet("balance")]
    public IActionResult GetBalance()
    {
        var balance = _service.GetBalance();
        return Ok(new { balance });
    }

    [HttpPost("deposit")]
    public IActionResult Deposit([FromQuery] decimal amount)
    {
        if (amount <= 0)
            return BadRequest("Amount must be positive.");

        _service.Deposit(amount);
        return Ok(new { message = "Deposit successful", amount });
    }

    [HttpPost("withdraw")]
    public IActionResult Withdraw([FromQuery] decimal amount)
    {
        if (amount <= 0)
            return BadRequest("Amount must be positive.");

        try
        {
            _service.Withdraw(amount);
            return Ok(new { message = "Withdraw successful", amount });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}