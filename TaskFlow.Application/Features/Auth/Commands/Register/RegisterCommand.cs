using MediatR;

namespace TaskFlow.Application.Features.Auth.Commands.Register;

public record RegisterCommand(string Email, string Password, string TenantId) : IRequest<Guid>;