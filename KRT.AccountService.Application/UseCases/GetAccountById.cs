using KRT.AccountService.Domain.Entities;
using KRT.AccountService.Application.Interfaces;

namespace KRT.AccountService.Application.UseCases;

public class GetAccountByIdQuery
{
    public Guid Id { get; set; }
}

public class GetAccountByIdHandler
{
    private readonly IAccountRepository _repository;
    private readonly ICacheService _cacheService;
    private const string CachePrefix = "account:";
    private static readonly TimeSpan CacheTtl = TimeSpan.FromDays(1);

    public GetAccountByIdHandler(IAccountRepository repository, ICacheService cacheService)
    {
        _repository = repository;
        _cacheService = cacheService;
    }

    public async Task<KRT.AccountService.Domain.Entities.Account?> HandleAsync(GetAccountByIdQuery query)
    {
        var cacheKey = CachePrefix + query.Id;
        var account = await _cacheService.GetAsync<KRT.AccountService.Domain.Entities.Account>(cacheKey);
        if (account != null)
            return account;
        account = await _repository.GetByIdAsync(query.Id);
        if (account != null)
            await _cacheService.SetAsync(cacheKey, account, CacheTtl);
        return account;
    }
}
