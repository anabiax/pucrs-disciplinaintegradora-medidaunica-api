using MedidaUnica.Api.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace MedidaUnica.Tests.Integration;

/// <summary>
/// Sobe a API inteira em memória (TestServer) usando o EF Core InMemory no lugar do PostgreSQL.
/// Cada instância usa um banco isolado, então as classes de teste não interferem entre si.
/// </summary>
public sealed class MedidaUnicaFactory : WebApplicationFactory<Program>
{
    public const string SenhaPadrao = "senhaSegura123";

    private static readonly InMemoryDatabaseRoot Raiz = new();
    private readonly string _nomeDoBanco = $"medidaunica-testes-{Guid.NewGuid():N}";

    static MedidaUnicaFactory()
    {
        // O Program.cs lê estas configurações logo na inicialização, então elas precisam existir
        // como variáveis de ambiente (a connection string nunca é usada: o banco é o InMemory).
        Environment.SetEnvironmentVariable("ConnectionStrings__Default", "Host=nao-usado;Database=nao-usado;Username=teste;Password=teste");
        Environment.SetEnvironmentVariable("Jwt__Key", "chave-somente-para-testes-com-mais-de-32-caracteres");
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // "Testing" (e não "Development"): evita aplicar migrations do PostgreSQL no startup.
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            // Troca o AppDbContext (Npgsql) por um com banco em memória.
            services.RemoveAll<AppDbContext>();
            services.AddScoped(_ => new AppDbContext(
                new DbContextOptionsBuilder<AppDbContext>()
                    .UseInMemoryDatabase(_nomeDoBanco, Raiz)
                    .Options));
        });
    }
}
