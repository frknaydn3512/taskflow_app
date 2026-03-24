using FluentValidation;

namespace TaskFlow.Application.Features.Boards.Commands.CreateBoard;

public class CreateBoardCommandValidator : AbstractValidator<CreateBoardCommand>
{
    public CreateBoardCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Board başlığı boş olamaz.")
            .MaximumLength(100).WithMessage("Board başlığı 100 karakterden uzun olamaz.");

        RuleFor(x => x.WorkspaceId)
            .NotEmpty().WithMessage("Workspace ID gereklidir.");
    }
}