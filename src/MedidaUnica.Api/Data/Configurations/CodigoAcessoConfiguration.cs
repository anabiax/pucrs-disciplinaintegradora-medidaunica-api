using MedidaUnica.Api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedidaUnica.Api.Data.Configurations;

public class CodigoAcessoConfiguration : IEntityTypeConfiguration<CodigoAcesso>
{
    public void Configure(EntityTypeBuilder<CodigoAcesso> builder)
    {
        builder.ToTable("codigo_acesso");

        builder.HasKey(c => c.Id).HasName("pk_codigo_acesso");
        builder.Property(c => c.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(c => c.UsuarioId).HasColumnName("usuario_id").IsRequired();
        builder.Property(c => c.Codigo).HasColumnName("codigo").HasMaxLength(14).IsRequired();
        builder.Property(c => c.CriadoEm).HasColumnName("criado_em").HasColumnType("timestamp with time zone").IsRequired();

        builder.HasIndex(c => c.UsuarioId).IsUnique().HasDatabaseName(Restricoes.CodigoAcessoUsuarioId);
        builder.HasIndex(c => c.Codigo).IsUnique().HasDatabaseName(Restricoes.CodigoAcessoCodigo);

        builder.HasOne(c => c.Usuario)
            .WithOne(u => u.CodigoAcesso)
            .HasForeignKey<CodigoAcesso>(c => c.UsuarioId)
            .HasConstraintName("fk_codigo_acesso_usuario")
            .OnDelete(DeleteBehavior.Cascade);
    }
}
