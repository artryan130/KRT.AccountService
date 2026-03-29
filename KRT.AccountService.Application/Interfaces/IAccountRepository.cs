using KRT.AccountService.Domain.Entities;
using System.Threading.Tasks;

namespace KRT.AccountService.Application.Interfaces;

public interface IAccountRepository
{
    Task<KRT.AccountService.Domain.Entities.Account?> GetByIdAsync(Guid id);
    Task<List<KRT.AccountService.Domain.Entities.Account>> GetAllAsync();
    Task AddAsync(KRT.AccountService.Domain.Entities.Account account);
    Task UpdateAsync(KRT.AccountService.Domain.Entities.Account account);
    Task DeleteAsync(Guid id);
}
