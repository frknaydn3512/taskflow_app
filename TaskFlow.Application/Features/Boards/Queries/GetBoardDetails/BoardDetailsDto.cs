using TaskFlow.Application.Features.BoardLists.Queries.GetBoardLists;

namespace TaskFlow.Application.Features.Boards.Queries.GetBoardDetails;

public record BoardDetailsDto(
    Guid Id, 
    string Title, 
    List<BoardListWithCardsDto> Lists);

public record BoardListWithCardsDto(
    Guid Id, 
    string Title, 
    int Position, 
    List<CardDto> Cards);

public record CardDto(
    Guid Id, 
    string Title, 
    string Status, 
    int Position);
