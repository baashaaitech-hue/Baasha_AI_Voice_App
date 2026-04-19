using BaashaAI.Application.Common.DTOs;
using BaashaAI.Application.Common.Interfaces;
using BaashaAI.Domain.Common;
using BaashaAI.Domain.Entities;
using BaashaAI.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BaashaAI.Application.Features.Tenants.Commands;

public record CreateTenantCommand(CreateTenantRequest Request) : IRequest<Result<CreateTenantResponse>>;

public class CreateTenantCommandValidator : AbstractValidator<CreateTenantCommand>
{
    public CreateTenantCommandValidator()
    {
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Request.ContactEmail).NotEmpty().EmailAddress();
        RuleFor(x => x.Request.ContactPhone).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Request.PlanId).NotEmpty();
        RuleFor(x => x.Request.DefaultLanguage).NotEmpty();
        RuleFor(x => x.Request.ConcurrencyLimit).InclusiveBetween(1, 10);
        RuleFor(x => x.Request.AdminFirstName).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Request.AdminLastName).NotEmpty().MaximumLength(50);
    }
}

public class CreateTenantCommandHandler(
    IApplicationDbContext context,
    IPasswordService passwordService) : IRequestHandler<CreateTenantCommand, Result<CreateTenantResponse>>
{
    public async Task<Result<CreateTenantResponse>> Handle(CreateTenantCommand request, CancellationToken cancellationToken)
    {
        var r = request.Request;

        var planExists = await context.PricingPlans
            .AnyAsync(p => p.Id == r.PlanId && p.IsActive, cancellationToken);
        if (!planExists)
            return Result.Failure<CreateTenantResponse>(new Error("Tenant.PlanNotFound", "Selected plan not found."));

        var emailTaken = await context.Users
            .AnyAsync(u => u.Email == r.ContactEmail.ToLowerInvariant(), cancellationToken);
        if (emailTaken)
            return Result.Failure<CreateTenantResponse>(new Error("Tenant.EmailTaken", "A user with this email already exists."));

        var tenant = Tenant.Create(
            r.Name, r.ContactEmail, r.ContactPhone, r.PlanId,
            r.DefaultLanguage, r.SupportedLanguages, r.ConcurrencyLimit, r.TrialEndsAt);

        if (!string.IsNullOrWhiteSpace(r.LogoUrl))
            tenant.Update(r.Name, r.ContactEmail, r.ContactPhone, r.PlanId,
                r.DefaultLanguage, r.SupportedLanguages, r.ConcurrencyLimit, r.LogoUrl);

        var tempPassword = GenerateTemporaryPassword();
        var adminUser = User.Create(
            r.ContactEmail,
            passwordService.Hash(tempPassword),
            r.AdminFirstName,
            r.AdminLastName,
            UserRole.ClientAdmin,
            tenant.Id);

        context.Tenants.Add(tenant);
        context.Users.Add(adminUser);
        await context.SaveChangesAsync(cancellationToken);

        var plan = await context.PricingPlans.FindAsync([r.PlanId], cancellationToken);

        return new CreateTenantResponse(
            new TenantDto(tenant.Id, tenant.Name, tenant.Slug,
                tenant.ContactEmail, tenant.ContactPhone, tenant.LogoUrl,
                tenant.PlanId, plan!.Name, plan.PricePerMonth,
                tenant.DefaultLanguage, tenant.GetSupportedLanguages(),
                tenant.ConcurrencyLimit, tenant.IsActive, tenant.TrialEndsAt, 1, tenant.CreatedAt),
            adminUser.Email,
            tempPassword);
    }

    private static string GenerateTemporaryPassword()
    {
        const string chars = "ABCDEFGHJKMNPQRSTUVWXYZabcdefghjkmnpqrstuvwxyz23456789!@#";
        var random = new Random();
        return new string(Enumerable.Repeat(chars, 12).Select(s => s[random.Next(s.Length)]).ToArray());
    }
}
