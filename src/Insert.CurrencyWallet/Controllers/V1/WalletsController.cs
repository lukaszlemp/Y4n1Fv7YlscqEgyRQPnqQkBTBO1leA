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
[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
public class WalletsController : ControllerBase
{
    private readonly IMediator _mediator;

    public WalletsController(IMediator mediator)
    {
        _mediator = mediator;
    }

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

    [HttpGet]
    public async Task<IActionResult> ListWallets()
    {
        var response = await _mediator.Send(new ListWalletsQuery());
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        var response = await _mediator.Send(new GetWalletQuery(id));
        return Ok(response.Wallet);
    }

    [HttpPost("{id}/deposit")]
    public async Task<IActionResult> Deposit([FromBody] DepositRequest request, [FromRoute] int id)
    {
        var response = await _mediator.Send(new DepositCommand(id, request.CurrencyCode, request.Amount));
        return Ok(response.Wallet);
    }

    [HttpPost("{id}/withdraw")]
    public async Task<IActionResult> Withdraw([FromBody] DepositRequest request, [FromRoute] int id)
    {
        var response = await _mediator.Send(new WithdrawCommand(id, request.CurrencyCode, request.Amount));
        return Ok(response.Wallet);
    }

    [HttpPost("{id}/convert")]
    public async Task<IActionResult> Convert([FromBody] ConvertRequest request, [FromRoute] int id)
    {
        var response = await _mediator.Send(new ConvertCommand(id, request.CurrencyCodeFrom, request.CurrencyCodeTo, request.Amount));
        return Ok(response.Wallet);
    }
}