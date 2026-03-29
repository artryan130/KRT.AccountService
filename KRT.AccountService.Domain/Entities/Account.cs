using KRT.AccountService.Domain.Enums;
using KRT.AccountService.Domain.ValueObjects;

namespace KRT.AccountService.Domain.Entities;

public class Account
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public Cpf Cpf { get; private set; }
    public AccountStatus Status { get; private set; }

    private Account() { }

    public Account(Guid id, string name, Cpf cpf, AccountStatus status)
    {
        Id = id == Guid.Empty ? Guid.NewGuid() : id;
        Name = !string.IsNullOrWhiteSpace(name) ? name : throw new ArgumentException("Name is required.");
        Cpf = cpf ?? throw new ArgumentNullException(nameof(cpf));
        Status = status;
    }

    public void Activate() => Status = AccountStatus.Active;
    public void Inactivate() => Status = AccountStatus.Inactive;
    public void Update(string name, Cpf cpf)
    {
        Name = !string.IsNullOrWhiteSpace(name) ? name : throw new ArgumentException("Name is required.");
        Cpf = cpf ?? throw new ArgumentNullException(nameof(cpf));
    }
}
