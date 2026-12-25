using DataAccess.Context;
using EntityLayer.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace DataAccess.Identity;

public static class RoleSeeder
{
    public static async Task SeedRolesAsync(this IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var manager = scope.ServiceProvider.GetRequiredService<RoleManager<AppRole>>();
        var context = scope.ServiceProvider.GetRequiredService<AheyaheyContext>();
        await using var transaction = await context.Database.BeginTransactionAsync();

        var names = Enum.GetNames<SubscriptionLevel>().Concat(Enum.GetNames<AdminRole>());
        foreach (var name in names)
        {
            if (await manager.RoleExistsAsync(name))
                continue;

            var result = await manager.CreateAsync(new AppRole { Name = name });
            if (!result.Succeeded)
            {
                var codes = string.Join(", ", result.Errors.Select(error => error.Code));
                throw new InvalidOperationException($"Rol oluşturulamadı ({name}): {codes}");
            }
        }

        await transaction.CommitAsync();
    }
}
