using Asp.Versioning;
using Insert.CurrencyWallet.Application.Commands.Convert;
using Insert.CurrencyWallet.Application.Commands.CreateWallet;
using Insert.CurrencyWallet.Application.Commands.Deposit;
using Insert.CurrencyWallet.Application.Commands.Withdraw;
using Insert.CurrencyWallet.Application.Queries.GetWallet;
using Insert.CurrencyWallet.Application.Queries.ListWallets;
using Insert.CurrencyWallet.Requests;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Insert.CurrencyWallet.Controllers.V1;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/wallets")]
[ApiController]
public class WalletsController : ControllerBase
{
    private readonly IMediator _mediator;

    public WalletsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Creates a new wallet.
    /// </summary>
    /// <param name="request">Wallet creation request.</param>
    /// <param name="version">API version.</param>
    /// <returns>Returns Id and location header to get wallet details</returns>
    /// <response code="201">Wallet successfully created.</response>
    /// <response code="400">Invalid request payload, eg. validation failed</response>
    [HttpPost]
    public async Task<IActionResult> CreateWallet([FromBody] CreateWalletRequest request, ApiVersion version)
    {
        var response = await _mediator.Send(new CreateWalletCommand(request.Name));

        return CreatedAtAction(
            nameof(GetById), 
            new
            {
                id = response.WalletId, 
                version = version.ToString()
            },
            response);
    }

    /// <summary>
    /// Lists all wallets.
    /// </summary>
    /// <returns>Returns a list of wallets.</returns>
    /// <response code="200">Wallets successfully retrieved.</response>
    [HttpGet]
    public async Task<IActionResult> ListWallets()
    {
        var response = await _mediator.Send(new ListWalletsQuery());
        return Ok(response);
    }

    /// <summary>
    /// Gets a wallet by ID.
    /// </summary>
    /// <param name="id">Wallet identifier.</param>
    /// <returns>Returns the requested wallet.</returns>
    /// <response code="200">Wallet successfully retrieved.</response>
    /// <response code="404">Wallet not found.</response>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        var response = await _mediator.Send(new GetWalletQuery(id));
        return Ok(response.Wallet);
    }

    /// <summary>
    /// Deposits funds into a wallet.
    /// </summary>
    /// <param name="request">Deposit request details.</param>
    /// <param name="id">Wallet identifier.</param>
    /// <returns>Returns the updated wallet.</returns>
    /// <response code="200">Deposit successful.</response>
    /// <response code="400">Invalid request payload or validation failed</response>
    /// <response code="404">Wallet not found.</response>
    [HttpPost("{id}/deposit")]
    public async Task<IActionResult> Deposit([FromBody] DepositRequest request, [FromRoute] int id)
    {
        var response = await _mediator.Send(new DepositCommand(id, request.CurrencyCode, request.Amount));
        return Ok(response.Wallet);
    }

    /// <summary>
    /// Withdraws funds from a wallet.
    /// </summary>
    /// <param name="request">Withdrawal request details.</param>
    /// <param name="id">Wallet identifier.</param>
    /// <returns>Returns the updated wallet.</returns>
    /// <response code="200">Withdrawal successful.</response>
    /// <response code="400">Invalid request payload or validation failed</response>
    /// <response code="404">Wallet not found.</response>
    [HttpPost("{id}/withdraw")]
    public async Task<IActionResult> Withdraw([FromBody] WithdrawRequest request, [FromRoute] int id)
    {
        var response = await _mediator.Send(new WithdrawCommand(id, request.CurrencyCode, request.Amount));
        return Ok(response.Wallet);
    }

    /// <summary>
    /// Converts funds from one currency to another in a wallet.
    /// </summary>
    /// <param name="request">Conversion request details.</param>
    /// <param name="id">Wallet identifier.</param>
    /// <returns>Returns the updated wallet after conversion.</returns>
    /// <response code="200">Conversion successful.</response>
    /// <response code="400">Invalid request payload opr validation failed</response>
    /// <response code="404">Wallet not found.</response>
    [HttpPost("{id}/convert")]
    public async Task<IActionResult> Convert([FromBody] ConvertRequest request, [FromRoute] int id)
    {
        var response = await _mediator.Send(new ConvertCommand(id, request.CurrencyCodeFrom, request.CurrencyCodeTo, request.Amount));
        return Ok(response.Wallet);
    }
}