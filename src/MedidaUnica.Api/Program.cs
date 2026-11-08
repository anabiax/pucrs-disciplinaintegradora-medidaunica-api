using MedidaUnica.Api.Configuration;
using MedidaUnica.Api.Data;
using MedidaUnica.Api.Errors;
using MedidaUnica.Api.Repositories;
using MedidaUnica.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

const string PoliticaCors = "Front";

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;
var services = builder.Services;

// ---------- Banco de dados (PostgreSQL via EF Core + Npgsql) ----------
var connectionString = configuration.GetConnectionString("Default");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Configure ConnectionStrings:Default (user-secrets ou variável de ambiente ConnectionStrings__Default). Veja o README.");
}

services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));

// ---------- Opções, autenticação JWT e CORS ----------
services.AddOptions<JwtOptions>()
    .Bind(configuration.GetSection(JwtOptions.Secao))
    .ValidateDataAnnotations()
    .ValidateOnStart();

services.AddSingleton<IConfigureOptions<JwtBearerOptions>, ConfigureJwtBearerOptions>();
services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
services.AddAuthorization();

var origensPermitidas = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
services.AddCors(options => options.AddPolicy(PoliticaCors, policy =>
{
    if (origensPermitidas.Length > 0)
        policy.WithOrigins(origensPermitidas).AllowAnyHeader().AllowAnyMethod();
}));

// ---------- Injeção de dependência ----------
services.AddSingleton(TimeProvider.System);
services.AddSingleton<ITokenDenylist, InMemoryTokenDenylist>();
services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
services.AddSingleton<ICodigoAcessoGenerator, CodigoAcessoGenerator>();
services.AddSingleton<ITokenService, JwtTokenService>();

services.AddScoped<IUsuarioRepository, UsuarioRepository>();
services.AddScoped<IMedidaRepository, MedidaRepository>();
services.AddScoped<ICodigoAcessoRepository, CodigoAcessoRepository>();
services.AddScoped<IUnitOfWork, UnitOfWork>();
services.AddScoped<IAuthService, AuthService>();
services.AddScoped<IMedidaService, MedidaService>();

// ---------- MVC, erros em ProblemDetails e Swagger ----------
services
    .AddControllers(options => options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true)
    .ConfigureApiBehaviorOptions(options => options.InvalidModelStateResponseFactory = ModelStateProblemFactory.Criar);

services.AddExceptionHandler<GlobalExceptionHandler>();
services.AddProblemDetails();
services.AddSwaggerDocumentation();

if (configuration.GetValue<bool>("Database:ApplyMigrationsOnStartup") && builder.Environment.IsDevelopment())
{
    services.AddHostedService<MigrationHostedService>();
}

var app = builder.Build();

// ---------- Pipeline ----------
app.UseExceptionHandler();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStatusCodePages(); // 404/405 etc. sem corpo também saem como ProblemDetails

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/swagger/v1/swagger.json", "MedidaUnica API v1"));
}

app.UseCors(PoliticaCors);
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

// Necessário para testes de integração com WebApplicationFactory<Program>.
public partial class Program;
