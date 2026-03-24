using Microsoft.AspNetCore.SignalR;
using TaskFlow.Application.Interfaces;
using TaskFlow.API.Hubs;

namespace TaskFlow.API.Services;

public class BoardHubService : IBoardHubService
{
    private readonly IHubContext<BoardHub> _hubContext;

    public BoardHubService(IHubContext<BoardHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public async Task CardMoved(string boardId, Guid cardId, string newStatus)
    {
        await _hubContext.Clients
            .Group($"board-{boardId}")
            .SendAsync("CardMoved", new { cardId, newStatus });
    }
}
