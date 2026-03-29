using KRT.AccountService.Application.UseCases;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace KRT.AccountService.API.Controllers;

/// <summary>
/// API controller for account management operations.
/// Provides endpoints for CRUD operations on accounts.
/// </summary>
[ApiController]
[Route("api/v1/accounts")]
public class AccountsController : ControllerBase
{
    private readonly CreateAccountHandler _createHandler;
    private readonly GetAccountByIdHandler _getByIdHandler;
    private readonly GetAllAccountsHandler _getAllHandler;
    private readonly UpdateAccountHandler _updateHandler;
    private readonly DeleteAccountHandler _deleteHandler;
    private readonly ILogger<AccountsController> _logger;

    public AccountsController(
        CreateAccountHandler createHandler,
        GetAccountByIdHandler getByIdHandler,
        GetAllAccountsHandler getAllHandler,
        UpdateAccountHandler updateHandler,
        DeleteAccountHandler deleteHandler,
        ILogger<AccountsController> logger)
    {
        _createHandler = createHandler;
        _getByIdHandler = getByIdHandler;
        _getAllHandler = getAllHandler;
        _updateHandler = updateHandler;
        _deleteHandler = deleteHandler;
        _logger = logger;
    }

    /// <summary>
    /// Creates a new account.
    /// </summary>
    /// <param name="command">Account creation data.</param>
    /// <returns>URI to the created account resource.</returns>
    /// <response code="201">Account created successfully.</response>
    /// <response code="400">Invalid request body.</response>
    /// <response code="500">Internal server error.</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create([FromBody] CreateAccountCommand command)
    {
        _logger.LogInformation("Creating account for CPF: {CpfHash}", command.Cpf.GetHashCode());

        try
        {
            var id = await _createHandler.HandleAsync(command);
            return CreatedAtAction(nameof(GetById), new { id }, null);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning("Account creation validation failed: {Message}", ex.Message);
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error creating account");
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    /// <summary>
    /// Retrieves an account by ID.
    /// </summary>
    /// <param name="id">Account ID.</param>
    /// <returns>Account details if found.</returns>
    /// <response code="200">Account found.</response>
    /// <response code="404">Account not found.</response>
    /// <response code="500">Internal server error.</response>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetById(Guid id)
    {
        _logger.LogInformation("Retrieving account: {AccountId}", id);

        try
        {
            var account = await _getByIdHandler.HandleAsync(new GetAccountByIdQuery { Id = id });

            if (account == null)
            {
                _logger.LogWarning("Account not found: {AccountId}", id);
                return NotFound(new { error = "Account not found" });
            }

            return Ok(account);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error retrieving account: {AccountId}", id);
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    /// <summary>
    /// Retrieves all accounts.
    /// </summary>
    /// <returns>List of all accounts.</returns>
    /// <response code="200">List retrieved successfully.</response>
    /// <response code="500">Internal server error.</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll()
    {
        _logger.LogInformation("Retrieving all accounts");

        try
        {
            var accounts = await _getAllHandler.HandleAsync(new GetAllAccountsQuery());
            return Ok(accounts);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error retrieving accounts");
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    /// <summary>
    /// Updates an existing account.
    /// </summary>
    /// <param name="id">Account ID.</param>
    /// <param name="command">Account update data.</param>
    /// <returns>No content.</returns>
    /// <response code="204">Account updated successfully.</response>
    /// <response code="400">Invalid request body.</response>
    /// <response code="404">Account not found.</response>
    /// <response code="500">Internal server error.</response>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateAccountCommand command)
    {
        _logger.LogInformation("Updating account: {AccountId}", id);

        try
        {
            command.Id = id;
            await _updateHandler.HandleAsync(command);
            return NoContent();
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning("Account update validation failed: {Message}", ex.Message);
            return BadRequest(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Account not found for update: {AccountId}", id);
            return NotFound(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error updating account: {AccountId}", id);
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    /// <summary>
    /// Deletes an account.
    /// </summary>
    /// <param name="id">Account ID.</param>
    /// <returns>No content.</returns>
    /// <response code="204">Account deleted successfully.</response>
    /// <response code="404">Account not found.</response>
    /// <response code="500">Internal server error.</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete(Guid id)
    {
        _logger.LogInformation("Deleting account: {AccountId}", id);

        try
        {
            await _deleteHandler.HandleAsync(new DeleteAccountCommand { Id = id });
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Account not found for deletion: {AccountId}", id);
            return NotFound(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error deleting account: {AccountId}", id);
            return StatusCode(500, new { error = "Internal server error" });
        }
    }
}
