using MediatR;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.Features.Cards.Commands.MoveCard;

public record MoveCardCommand(Guid CardId, CardStatus NewStatus, Guid? NewListId = null) : IRequest;