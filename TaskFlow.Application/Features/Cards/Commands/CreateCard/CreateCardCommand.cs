using MediatR;

namespace TaskFlow.Application.Features.Cards.Commands.CreateCard;

public record CreateCardCommand(string Title, Guid BoardListId) : IRequest<Guid>;