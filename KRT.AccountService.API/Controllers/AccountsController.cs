using KRT.AccountService.Application.UseCases;
using KRT.AccountService.Domain.Enums;
using KRT.AccountService.Domain.ValueObjects;
using Microsoft.AspNetCore.Mvc;

namespace KRT.AccountService.API.Controllers;

[ApiController]
[Route("accounts")]
public class AccountsController : ControllerBase
{
    private readonly CreateAccountHandler _createHandler;
    private readonly GetAccountByIdHandler _getByIdHandler;
    private readonly GetAllAccountsHandler _getAllHandler;
    private readonly UpdateAccountHandler _updateHandler;
    private readonly DeleteAccountHandler _deleteHandler;

    public AccountsController(
        CreateAccountHandler createHandler,
        GetAccountByIdHandler getByIdHandler,
        GetAllAccountsHandler getAllHandler,
        UpdateAccountHandler updateHandler,
        DeleteAccountHandler deleteHandler)
    {
        _createHandler = createHandler;
        _getByIdHandler = getByIdHandler;
        _getAllHandler = getAllHandler;
        _updateHandler = updateHandler;
        _deleteHandler = deleteHandler;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAccountCommand command)
    {
        var id = await _createHandler.HandleAsync(command);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var account = await _getByIdHandler.HandleAsync(new GetAccountByIdQuery { Id = id });
        if (account == null) return NotFound();
        return Ok(account);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var accounts = await _getAllHandler.HandleAsync(new GetAllAccountsQuery());
        return Ok(accounts);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateAccountCommand command)
    {
        command.Id = id;
        await _updateHandler.HandleAsync(command);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _deleteHandler.HandleAsync(new DeleteAccountCommand { Id = id });
        return NoContent();
    }
}
