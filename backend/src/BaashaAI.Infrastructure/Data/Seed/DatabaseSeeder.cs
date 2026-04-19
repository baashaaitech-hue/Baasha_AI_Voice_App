using BaashaAI.Application.Common.Interfaces;
using BaashaAI.Domain.Entities;
using BaashaAI.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BaashaAI.Infrastructure.Data.Seed;

public class DatabaseSeeder(
    ApplicationDbContext context,
    IPasswordService passwordService,
    ILogger<DatabaseSeeder> logger)
{
    public async Task SeedAsync()
    {
        await context.Database.MigrateAsync();

        await SeedPlansAsync();
        await SeedSuperAdminAsync();

        logger.LogInformation("Database seeding completed.");
    }

    private async Task SeedPlansAsync()
    {
        if (await context.PricingPlans.AnyAsync()) return;

        var plans = new[]
        {
            PricingPlan.Create("Starter", "Perfect for small teams getting started",
                2999m, 3, 1000, 3,
                ["Outbound Calls", "2 Languages", "Basic Analytics", "Email Support"], 1),

            PricingPlan.Create("Professional", "For growing businesses with higher volumes",
                7999m, 5, 5000, 10,
                ["Outbound Calls", "5 Languages", "Advanced Analytics", "RAG Knowledge Base",
                 "Custom Call Scripts", "Priority Support"], 2),

            PricingPlan.Create("Enterprise", "Unlimited scale for large operations",
                19999m, 10, -1, -1,
                ["Outbound Calls", "All 5 Languages", "Full Analytics Suite", "RAG Knowledge Base",
                 "Custom Call Scripts", "API Access", "Dedicated Support", "SLA Guarantee"], 3),
        };

        context.PricingPlans.AddRange(plans);
        await context.SaveChangesAsync();
        logger.LogInformation("Seeded 3 pricing plans.");
    }

    private async Task SeedSuperAdminAsync()
    {
        if (await context.Users.AnyAsync(u => u.Role == UserRole.SuperAdmin)) return;

        var superAdmin = User.Create(
            "superadmin@baasha.ai",
            passwordService.Hash("BaashaAdmin@2024!"),
            "Super",
            "Admin",
            UserRole.SuperAdmin,
            tenantId: null);

        context.Users.Add(superAdmin);
        await context.SaveChangesAsync();
        logger.LogInformation("Seeded SuperAdmin: superadmin@baasha.ai / BaashaAdmin@2024!");
    }
}
