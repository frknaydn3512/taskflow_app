namespace TaskFlow.Application.Interfaces;

public interface IBoardHubService
{
    Task CardMoved(string boardId, Guid cardId, string newStatus);
}