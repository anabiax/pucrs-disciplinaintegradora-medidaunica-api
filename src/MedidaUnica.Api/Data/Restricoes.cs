namespace MedidaUnica.Api.Data;

/// <summary>Nomes dos índices únicos, usados para identificar qual restrição foi violada.</summary>
public static class Restricoes
{
    public const string UsuarioEmail = "ix_usuario_email";
    public const string MedidaUsuarioId = "ix_medida_usuario_id";
    public const string CodigoAcessoUsuarioId = "ix_codigo_acesso_usuario_id";
    public const string CodigoAcessoCodigo = "ix_codigo_acesso_codigo";
}
