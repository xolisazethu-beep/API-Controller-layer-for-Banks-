using BankApp.Application.Interfaces;
using BankApp.Domain.Entities;

namespace BankApp.Infrastructure.Repositories;

public class AccountRepository : IAccountRepository
{
    private static Account _account = new Account();

    public Account GetAccount() => _account;

    public void Save(Account account) => _account = account;
}