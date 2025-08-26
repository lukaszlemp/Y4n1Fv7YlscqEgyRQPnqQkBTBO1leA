using Insert.CurrencyWallet.Application.Commands.CreateNewWallet;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Insert.CurrencyWallet.Controllers.V1;


[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
public class CurrencyWalletController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<CurrencyWalletController> _logger;

    public CurrencyWalletController(ILoggerFactory loggerFactory, IMediator mediator)
    {
        _mediator = mediator;
        _logger = loggerFactory.CreateLogger<CurrencyWalletController>();
    }

    [HttpGet()]
    public async Task<IActionResult> CreateWallet()
    {
        var result = _mediator.Send(new CreateNewWalletCommand("TEST"));

        return Ok(result.Result);
    }
}