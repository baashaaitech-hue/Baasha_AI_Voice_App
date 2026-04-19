using BaashaAI.Application.Common.DTOs;
using BaashaAI.Application.Common.Interfaces;
using BaashaAI.Domain.Common;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BaashaAI.Application.Features.Plans.Commands;

public record UpdatePlanCommand(Guid PlanId, UpdatePlanRequest Request) : IRequest<Result<PlanDto>>;

public class UpdatePlanCommandValidator : AbstractValidator<UpdatePlanCommand>
{
    public UpdatePlanCommandValidator()
    {
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Request.PricePerMonth).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Request.MaxConcurrentCalls).GreaterThan(0);
        RuleFor(x => x.Request.MaxKBDocuments).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Request.MaxScriptVersions).GreaterThan(0);
    }
}

public class UpdatePlanCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdatePlanCommand, Result<PlanDto>>
{
    public async Task<Result<PlanDto>> Handle(UpdatePlanCommand request, CancellationToken cancellationToken)
    {
        var plan = await context.PricingPlans
            .FirstOrDefaultAsync(p => p.Id == request.PlanId, cancellationToken);

        if (plan is null)
            return Result.Failure<PlanDto>(new Error("Plan.NotFound", "Plan not found."));

        var r = request.Request;
        plan.Update(r.Name, r.Description, r.PricePerMonth,
            r.MaxConcurrentCalls, r.MaxLeadsPerMonth, r.MaxUsers, r.Features,
            r.IncludesRAG, r.MaxKBDocuments, r.MaxScriptVersions);

        await context.SaveChangesAsync(cancellationToken);

        return new PlanDto(plan.Id, plan.Name, plan.Description, plan.PricePerMonth,
            plan.MaxConcurrentCalls, plan.MaxLeadsPerMonth, plan.MaxUsers,
            plan.GetFeatures(), plan.IsActive, plan.SortOrder,
            plan.IncludesRAG, plan.MaxKBDocuments, plan.MaxScriptVersions);
    }
}
