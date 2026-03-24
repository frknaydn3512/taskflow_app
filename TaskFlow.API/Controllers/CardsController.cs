using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.Features.Cards.Commands.CreateCard;
using TaskFlow.Application.Features.Cards.Commands.MoveCard;
using TaskFlow.Domain.Enums;

namespace TaskFlow.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class CardsController : ControllerBase
{
    private readonly IMediator _mediator;

    public CardsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCardCommand command, CancellationToken cancellationToken)
    {
        var id = await _mediator.Send(command, cancellationToken);
        return Ok(id);
    }

    [HttpPut("{id}/move")]
    public async Task<IActionResult> Move(Guid id, [FromBody] MoveCardRequest request, CancellationToken cancellationToken)
    {
        await _mediator.Send(new MoveCardCommand(id, request.NewStatus, request.NewListId), cancellationToken);
        return NoContent();
    }
}

public record MoveCardRequest(CardStatus NewStatus, Guid? NewListId = null);