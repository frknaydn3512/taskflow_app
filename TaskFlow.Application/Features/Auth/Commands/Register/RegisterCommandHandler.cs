using MediatR;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Features.Auth.Commands.Register;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Guid>
{
    private readonly IUserRepository _userRepository;
    private readonly IWorkspaceRepository _workspaceRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterCommandHandler(IUserRepository userRepository, IWorkspaceRepository workspaceRepository, IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _workspaceRepository = workspaceRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var existingUser = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
        if (existingUser != null)
        {
            throw new Exception("Bu e-posta adresi zaten kullanımda.");
        }

        var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
        var user = User.Create(request.Email, passwordHash, request.TenantId);

        // Her yeni kayıt olan kullanıcı/tenant için varsayılan bir çalışma alanı oluşturuyoruz.
        var workspace = Workspace.Create("Varsayılan Çalışma Alanı", request.TenantId);
        
        await _userRepository.AddAsync(user, cancellationToken);
        await _workspaceRepository.AddAsync(workspace, cancellationToken);
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return user.Id;
    }
}