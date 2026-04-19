using BaashaAI.Application.Common.DTOs;
using BaashaAI.Application.Common.Interfaces;
using BaashaAI.Domain.Common;
using BaashaAI.Domain.Entities;
using BaashaAI.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BaashaAI.Application.Features.Users.Commands;

public record CreateUserCommand(CreateUserRequest Request) : IRequest<Result<CreateUserResponse>>;

public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        RuleFor(x => x.Request.Email).NotEmpty().EmailAddress().MaximumLength(200);
        RuleFor(x => x.Request.FirstName).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Request.LastName).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Request.TenantId).NotEmpty();
        RuleFor(x => x.Request.Role)
            .NotEmpty()
            .Must(r => r is "ClientAdmin" or "User")
            .WithMessage("Role must be ClientAdmin or User.");
    }
}

public class CreateUserCommandHandler(
    IApplicationDbContext context,
    IPasswordService passwordService) : IRequestHandler<CreateUserCommand, Result<CreateUserResponse>>
{
    public async Task<Result<CreateUserResponse>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var r = request.Request;

        if (!r.TenantId.HasValue)
            return Result.Failure<CreateUserResponse>(new Error("User.TenantRequired", "TenantId is required."));

        var tenantExists = await context.Tenants
            .AnyAsync(t => t.Id == r.TenantId.Value && t.IsActive, cancellationToken);
        if (!tenantExists)
            return Result.Failure<CreateUserResponse>(new Error("User.TenantNotFound", "Tenant not found or inactive."));

        var emailTaken = await context.Users
            .AnyAsync(u => u.Email == r.Email.ToLowerInvariant(), cancellationToken);
        if (emailTaken)
            return Result.Failure<CreateUserResponse>(new Error("User.EmailTaken", "A user with this email already exists."));

        if (!Enum.TryParse<UserRole>(r.Role, out var role))
            return Result.Failure<CreateUserResponse>(new Error("User.InvalidRole", "Invalid role specified."));

        var tempPassword = GenerateTemporaryPassword();
        var user = User.Create(r.Email, passwordService.Hash(tempPassword), r.FirstName, r.LastName, role, r.TenantId);

        context.Users.Add(user);
        await context.SaveChangesAsync(cancellationToken);

        return new CreateUserResponse(
            new TenantUserDto(user.Id, user.Email, user.FirstName, user.LastName,
                user.FullName, user.Role.ToString(), user.IsActive, user.LastLoginAt, user.CreatedAt),
            tempPassword);
    }

    private static string GenerateTemporaryPassword()
    {
        const string chars = "ABCDEFGHJKMNPQRSTUVWXYZabcdefghjkmnpqrstuvwxyz23456789!@#";
        var random = new Random();
        return new string(Enumerable.Repeat(chars, 12).Select(s => s[random.Next(s.Length)]).ToArray());
    }
}
