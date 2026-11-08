using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedidaUnica.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "usuario",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    nome = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    email = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    senha_hash = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    criado_em = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_usuario", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "codigo_acesso",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    codigo = table.Column<string>(type: "character varying(14)", maxLength: 14, nullable: false),
                    criado_em = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_codigo_acesso", x => x.id);
                    table.ForeignKey(
                        name: "fk_codigo_acesso_usuario",
                        column: x => x.usuario_id,
                        principalTable: "usuario",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "medida",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    busto = table.Column<decimal>(type: "numeric(4,1)", nullable: false),
                    torax = table.Column<decimal>(type: "numeric(4,1)", nullable: false),
                    cintura = table.Column<decimal>(type: "numeric(4,1)", nullable: false),
                    quadril = table.Column<decimal>(type: "numeric(4,1)", nullable: false),
                    coxa = table.Column<decimal>(type: "numeric(4,1)", nullable: false),
                    numero_calcado = table.Column<decimal>(type: "numeric(3,1)", nullable: false),
                    criado_em = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    atualizado_em = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_medida", x => x.id);
                    table.CheckConstraint("ck_medida_busto", "busto >= 30 AND busto <= 200");
                    table.CheckConstraint("ck_medida_cintura", "cintura >= 30 AND cintura <= 200");
                    table.CheckConstraint("ck_medida_coxa", "coxa >= 20 AND coxa <= 100");
                    table.CheckConstraint("ck_medida_numero_calcado", "numero_calcado >= 20 AND numero_calcado <= 52");
                    table.CheckConstraint("ck_medida_quadril", "quadril >= 30 AND quadril <= 200");
                    table.CheckConstraint("ck_medida_torax", "torax >= 30 AND torax <= 200");
                    table.ForeignKey(
                        name: "fk_medida_usuario",
                        column: x => x.usuario_id,
                        principalTable: "usuario",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_codigo_acesso_codigo",
                table: "codigo_acesso",
                column: "codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_codigo_acesso_usuario_id",
                table: "codigo_acesso",
                column: "usuario_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_medida_usuario_id",
                table: "medida",
                column: "usuario_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_usuario_email",
                table: "usuario",
                column: "email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "codigo_acesso");

            migrationBuilder.DropTable(
                name: "medida");

            migrationBuilder.DropTable(
                name: "usuario");
        }
    }
}
