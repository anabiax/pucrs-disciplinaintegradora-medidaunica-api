using MedidaUnica.Api.Domain;

namespace MedidaUnica.Api.Dtos;

public static class MedidasMapping
{
    public const string UnidadeCm = "cm";

    public static MedidasResponse ToResponse(this Medida m) => new(
        m.Busto, m.Torax, m.Cintura, m.Quadril, m.Coxa, m.NumeroCalcado, UnidadeCm, m.CriadoEm, m.AtualizadoEm);

    public static MedidasPublicasResponse ToPublicResponse(this Medida m) => new(
        m.Busto, m.Torax, m.Cintura, m.Quadril, m.Coxa, m.NumeroCalcado, UnidadeCm, m.AtualizadoEm);
}
