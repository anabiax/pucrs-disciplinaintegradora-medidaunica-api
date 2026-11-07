namespace MedidaUnica.Api.Domain;

public class Usuario
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string SenhaHash { get; set; } = string.Empty;
    public DateTimeOffset CriadoEm { get; set; }

    public Medida? Medida { get; set; }
    public CodigoAcesso? CodigoAcesso { get; set; }
}
