using KRT.AccountService.Domain.Entities;
using KRT.AccountService.Application.Interfaces;

namespace KRT.AccountService.Application.UseCases;

public class GetAllAccountsQuery { }

public class GetAllAccountsHandler
{
    private readonly IAccountRepository _repository;
    public GetAllAccountsHandler(IAccountRepository repository)
    {
        _repository = repository;
    }
    public async Task<List<KRT.AccountService.Domain.Entities.Account>> HandleAsync(GetAllAccountsQuery query)
    {
        return await _repository.GetAllAsync();
    }
}
