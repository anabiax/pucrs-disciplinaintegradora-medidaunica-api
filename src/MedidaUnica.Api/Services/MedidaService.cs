using MedidaUnica.Api.Data;
using MedidaUnica.Api.Domain;
using MedidaUnica.Api.Dtos;
using MedidaUnica.Api.Errors;
using MedidaUnica.Api.Repositories;

namespace MedidaUnica.Api.Services;

public interface IMedidaService
{
    Task<CriarMedidasResponse> CriarAsync(Guid usuarioId, MedidasRequest request, CancellationToken ct);
    Task<MedidasResponse> ObterAsync(Guid usuarioId, CancellationToken ct);
    Task ExcluirAsync(Guid usuarioId, CancellationToken ct);
    Task<CodigoResponse> ObterCodigoAsync(Guid usuarioId, CancellationToken ct);
    Task<MedidasPublicasResponse> ConsultarPorCodigoAsync(string codigo, CancellationToken ct);
}

public sealed class MedidaService(
    IMedidaRepository medidas,
    ICodigoAcessoRepository codigos,
    IUnitOfWork unitOfWork,
    ICodigoAcessoGenerator gerador,
    TimeProvider time,
    ILogger<MedidaService> logger) : IMedidaService
{
    private const int MaxTentativasCodigo = 5;

    public async Task<CriarMedidasResponse> CriarAsync(Guid usuarioId, MedidasRequest request, CancellationToken ct)
    {
        // RN01: um único conjunto de medidas por usuário.
        if (await medidas.ExistePorUsuarioAsync(usuarioId, ct))
            throw new ConflictException("Você já possui medidas cadastradas. Exclua as atuais para cadastrar novas.");

        for (var tentativa = 1; tentativa <= MaxTentativasCodigo; tentativa++)
        {
            var codigo = gerador.Gerar();
            if (await codigos.CodigoExisteAsync(codigo, ct)) continue; // colisão: gera outro

            var agora = time.GetUtcNow();
            var medida = new Medida
            {
                Id = Guid.CreateVersion7(),
                UsuarioId = usuarioId,
                Busto = request.Busto!.Value,
                Torax = request.Torax!.Value,
                Cintura = request.Cintura!.Value,
                Quadril = request.Quadril!.Value,
                Coxa = request.Coxa!.Value,
                NumeroCalcado = request.NumeroCalcado!.Value,
                CriadoEm = agora,
                AtualizadoEm = agora
            };
            var codigoAcesso = new CodigoAcesso
            {
                Id = Guid.CreateVersion7(),
                UsuarioId = usuarioId,
                Codigo = codigo,
                CriadoEm = agora
            };

            medidas.Adicionar(medida);
            codigos.Adicionar(codigoAcesso);

            try
            {
                // RN04: medidas e código são gravados na mesma transação.
                await unitOfWork.SaveChangesAsync(ct);
                logger.LogInformation("Medidas e código de acesso criados para o usuário {UsuarioId}", usuarioId);
                return new CriarMedidasResponse(medida.ToResponse(), codigo);
            }
            catch (UniqueConstraintViolationException ex) when (ex.Restricao == Restricoes.CodigoAcessoCodigo)
            {
                // Colisão de código entre a checagem e a gravação (concorrência): tenta de novo com outro código.
                unitOfWork.DescartarAlteracoes();
                logger.LogWarning("Colisão de código de acesso na gravação (tentativa {Tentativa})", tentativa);
            }
            catch (UniqueConstraintViolationException)
            {
                // Outra requisição do mesmo usuário gravou as medidas antes.
                throw new ConflictException("Você já possui medidas cadastradas. Exclua as atuais para cadastrar novas.");
            }
        }

        throw new InvalidOperationException($"Não foi possível gerar um código de acesso único após {MaxTentativasCodigo} tentativas.");
    }

    public async Task<MedidasResponse> ObterAsync(Guid usuarioId, CancellationToken ct)
    {
        var medida = await medidas.ObterPorUsuarioAsync(usuarioId, ct)
            ?? throw new NotFoundException("Você ainda não cadastrou suas medidas.");
        return medida.ToResponse();
    }

    public async Task ExcluirAsync(Guid usuarioId, CancellationToken ct)
    {
        var medida = await medidas.ObterPorUsuarioAsync(usuarioId, ct)
            ?? throw new NotFoundException("Você ainda não cadastrou suas medidas.");
        var codigo = await codigos.ObterPorUsuarioAsync(usuarioId, ct);

        // RN04 e RN05: medidas e código saem na mesma transação, de forma definitiva.
        medidas.Remover(medida);
        if (codigo is not null) codigos.Remover(codigo);

        await unitOfWork.SaveChangesAsync(ct);
        logger.LogInformation("Medidas e código de acesso excluídos do usuário {UsuarioId}", usuarioId);
    }

    public async Task<CodigoResponse> ObterCodigoAsync(Guid usuarioId, CancellationToken ct)
    {
        var codigo = await codigos.ObterPorUsuarioAsync(usuarioId, ct)
            ?? throw new NotFoundException("Você ainda não possui um código de acesso. Cadastre suas medidas para recebê-lo.");
        return new CodigoResponse(codigo.Codigo, codigo.CriadoEm);
    }

    public async Task<MedidasPublicasResponse> ConsultarPorCodigoAsync(string codigo, CancellationToken ct)
    {
        var normalizado = (codigo ?? string.Empty).Trim().ToUpperInvariant();

        // Valida o formato antes de consultar o banco.
        if (!CodigoAcessoGenerator.FormatoValido(normalizado))
            throw new ValidacaoException("codigo", "O código deve ter o formato MU-XXXX-XXXX.");

        var medida = await medidas.ObterPorCodigoAsync(normalizado, ct)
            ?? throw new NotFoundException("Código de acesso não encontrado.");
        return medida.ToPublicResponse();
    }
}
