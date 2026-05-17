using BankApp.Application.Interfaces;
using BankApp.Domain.Entities;

namespace BankApp.Application.Services;

public class AccountService
{
    private readonly IAccountRepository _repo;

    public AccountService(IAccountRepository repo)
    {
        _repo = repo;
    }

    public decimal GetBalance() => _repo.GetAccount().Balance;

    public void Deposit(decimal amount)
    {
        var acc = _repo.GetAccount();
        acc.Deposit(amount);
        _repo.Save(acc);
    }

    public void Withdraw(decimal amount)
    {
        var acc = _repo.GetAccount();
        acc.Withdraw(amount);
        _repo.Save(acc);
    }
}