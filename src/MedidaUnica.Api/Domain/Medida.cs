namespace MedidaUnica.Api.Domain;

/// <summary>Medidas corporais em centímetros; o número do calçado usa a numeração brasileira.</summary>
public class Medida
{
    public Guid Id { get; set; }
    public Guid UsuarioId { get; set; }
    public decimal Busto { get; set; }
    public decimal Torax { get; set; }
    public decimal Cintura { get; set; }
    public decimal Quadril { get; set; }
    public decimal Coxa { get; set; }
    public decimal NumeroCalcado { get; set; }
    public DateTimeOffset CriadoEm { get; set; }
    public DateTimeOffset AtualizadoEm { get; set; }

    public Usuario? Usuario { get; set; }
}
