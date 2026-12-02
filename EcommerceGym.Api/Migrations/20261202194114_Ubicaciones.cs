using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EcommerceGym.Api.Migrations
{
    /// <inheritdoc />
    public partial class Ubicaciones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Los pedidos de prueba guardaban ciudad y provincia como texto: se eliminan
            // para poder exigir una localidad válida en todos los pedidos.
            migrationBuilder.Sql("DELETE FROM DetallesPedido; DELETE FROM Pedidos;");

            migrationBuilder.DropColumn(
                name: "Ciudad",
                table: "Pedidos");

            migrationBuilder.DropColumn(
                name: "Provincia",
                table: "Pedidos");

            migrationBuilder.AddColumn<int>(
                name: "IdLocalidad",
                table: "Pedidos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Provincias",
                columns: table => new
                {
                    IdProvincia = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CodigoGeoref = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Provincias", x => x.IdProvincia);
                });

            migrationBuilder.CreateTable(
                name: "Localidades",
                columns: table => new
                {
                    IdLocalidad = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CodigoGeoref = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false, collation: "Latin1_General_CI_AI"),
                    Departamento = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    IdProvincia = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Localidades", x => x.IdLocalidad);
                    table.ForeignKey(
                        name: "FK_Localidades_Provincias_IdProvincia",
                        column: x => x.IdProvincia,
                        principalTable: "Provincias",
                        principalColumn: "IdProvincia",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Pedidos_IdLocalidad",
                table: "Pedidos",
                column: "IdLocalidad");

            migrationBuilder.CreateIndex(
                name: "IX_Localidades_CodigoGeoref",
                table: "Localidades",
                column: "CodigoGeoref",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Localidades_IdProvincia_Nombre",
                table: "Localidades",
                columns: new[] { "IdProvincia", "Nombre" });

            migrationBuilder.CreateIndex(
                name: "IX_Provincias_CodigoGeoref",
                table: "Provincias",
                column: "CodigoGeoref",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Pedidos_Localidades_IdLocalidad",
                table: "Pedidos",
                column: "IdLocalidad",
                principalTable: "Localidades",
                principalColumn: "IdLocalidad",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pedidos_Localidades_IdLocalidad",
                table: "Pedidos");

            migrationBuilder.DropTable(
                name: "Localidades");

            migrationBuilder.DropTable(
                name: "Provincias");

            migrationBuilder.DropIndex(
                name: "IX_Pedidos_IdLocalidad",
                table: "Pedidos");

            migrationBuilder.DropColumn(
                name: "IdLocalidad",
                table: "Pedidos");

            migrationBuilder.AddColumn<string>(
                name: "Ciudad",
                table: "Pedidos",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Provincia",
                table: "Pedidos",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");
        }
    }
}
