using MedidaUnica.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace MedidaUnica.Api.Configuration;

/// <summary>
/// Aplica as migrations ao iniciar a API (somente em Development, via Database:ApplyMigrationsOnStartup).
/// Roda como serviço hospedado para não ser executado pelas ferramentas do EF (dotnet ef).
/// </summary>
public sealed class MigrationHostedService(IServiceScopeFactory scopeFactory, ILogger<MigrationHostedService> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        logger.LogInformation("Aplicando migrations pendentes...");
        await db.Database.MigrateAsync(cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
