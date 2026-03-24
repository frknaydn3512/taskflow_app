using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.Features.BoardLists.Commands.CreateBoardList;
using TaskFlow.Application.Features.BoardLists.Commands.MoveBoardList;

namespace TaskFlow.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class BoardListsController : ControllerBase
{
    private readonly IMediator _mediator;

    public BoardListsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBoardListCommand command, CancellationToken cancellationToken)
    {
        var id = await _mediator.Send(command, cancellationToken);
        return Ok(new { id });
    }

    [HttpPut("{id}/move")]
    public async Task<IActionResult> Move(Guid id, [FromBody] MoveBoardListRequest request, CancellationToken cancellationToken)
    {
        await _mediator.Send(new MoveBoardListCommand(id, request.NewPosition), cancellationToken);
        return NoContent();
    }
}

public record MoveBoardListRequest(int NewPosition);
