using MedidaUnica.Api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedidaUnica.Api.Data.Configurations;

public class MedidaConfiguration : IEntityTypeConfiguration<Medida>
{
    public void Configure(EntityTypeBuilder<Medida> builder)
    {
        // Faixas da RN03 (também validadas na API; o banco é a última barreira).
        builder.ToTable("medida", t =>
        {
            t.HasCheckConstraint("ck_medida_busto", "busto >= 30 AND busto <= 200");
            t.HasCheckConstraint("ck_medida_torax", "torax >= 30 AND torax <= 200");
            t.HasCheckConstraint("ck_medida_cintura", "cintura >= 30 AND cintura <= 200");
            t.HasCheckConstraint("ck_medida_quadril", "quadril >= 30 AND quadril <= 200");
            t.HasCheckConstraint("ck_medida_coxa", "coxa >= 20 AND coxa <= 100");
            t.HasCheckConstraint("ck_medida_numero_calcado", "numero_calcado >= 20 AND numero_calcado <= 52");
        });

        builder.HasKey(m => m.Id).HasName("pk_medida");
        builder.Property(m => m.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(m => m.UsuarioId).HasColumnName("usuario_id").IsRequired();

        builder.Property(m => m.Busto).HasColumnName("busto").HasColumnType("numeric(4,1)").IsRequired();
        builder.Property(m => m.Torax).HasColumnName("torax").HasColumnType("numeric(4,1)").IsRequired();
        builder.Property(m => m.Cintura).HasColumnName("cintura").HasColumnType("numeric(4,1)").IsRequired();
        builder.Property(m => m.Quadril).HasColumnName("quadril").HasColumnType("numeric(4,1)").IsRequired();
        builder.Property(m => m.Coxa).HasColumnName("coxa").HasColumnType("numeric(4,1)").IsRequired();
        builder.Property(m => m.NumeroCalcado).HasColumnName("numero_calcado").HasColumnType("numeric(3,1)").IsRequired();

        builder.Property(m => m.CriadoEm).HasColumnName("criado_em").HasColumnType("timestamp with time zone").IsRequired();
        builder.Property(m => m.AtualizadoEm).HasColumnName("atualizado_em").HasColumnType("timestamp with time zone").IsRequired();

        builder.HasIndex(m => m.UsuarioId).IsUnique().HasDatabaseName(Restricoes.MedidaUsuarioId);

        builder.HasOne(m => m.Usuario)
            .WithOne(u => u.Medida)
            .HasForeignKey<Medida>(m => m.UsuarioId)
            .HasConstraintName("fk_medida_usuario")
            .OnDelete(DeleteBehavior.Cascade);
    }
}
