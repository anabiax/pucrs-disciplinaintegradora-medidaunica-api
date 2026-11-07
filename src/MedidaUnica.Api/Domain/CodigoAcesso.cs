namespace MedidaUnica.Api.Domain;

public class CodigoAcesso
{
    public Guid Id { get; set; }
    public Guid UsuarioId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public DateTimeOffset CriadoEm { get; set; }

    public Usuario? Usuario { get; set; }
}
