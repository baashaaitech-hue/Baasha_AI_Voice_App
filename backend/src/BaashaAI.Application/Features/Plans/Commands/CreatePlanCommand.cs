using BaashaAI.Application.Common.DTOs;
using BaashaAI.Application.Common.Interfaces;
using BaashaAI.Domain.Common;
using BaashaAI.Domain.Entities;
using FluentValidation;
using MediatR;

namespace BaashaAI.Application.Features.Plans.Commands;

public record CreatePlanCommand(CreatePlanRequest Request) : IRequest<Result<PlanDto>>;

public class CreatePlanCommandValidator : AbstractValidator<CreatePlanCommand>
{
    public CreatePlanCommandValidator()
    {
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Request.PricePerMonth).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Request.MaxConcurrentCalls).GreaterThan(0);
    }
}

public class CreatePlanCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreatePlanCommand, Result<PlanDto>>
{
    public async Task<Result<PlanDto>> Handle(CreatePlanCommand request, CancellationToken cancellationToken)
    {
        var r = request.Request;
        var plan = PricingPlan.Create(r.Name, r.Description, r.PricePerMonth,
            r.MaxConcurrentCalls, r.MaxLeadsPerMonth, r.MaxUsers, r.Features, r.SortOrder,
            r.IncludesRAG, r.MaxKBDocuments, r.MaxScriptVersions);

        context.PricingPlans.Add(plan);
        await context.SaveChangesAsync(cancellationToken);

        return new PlanDto(plan.Id, plan.Name, plan.Description, plan.PricePerMonth,
            plan.MaxConcurrentCalls, plan.MaxLeadsPerMonth, plan.MaxUsers,
            plan.GetFeatures(), plan.IsActive, plan.SortOrder,
            plan.IncludesRAG, plan.MaxKBDocuments, plan.MaxScriptVersions);
    }
}
