using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParcareCompanie.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TipVehicul",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Denumire = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Descriere = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipVehicul", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "LocParcare",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Numar = table.Column<int>(type: "int", nullable: false),
                    EsteActiv = table.Column<bool>(type: "bit", nullable: false),
                    TipVehiculID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocParcare", x => x.ID);
                    table.ForeignKey(
                        name: "FK_LocParcare_TipVehicul_TipVehiculID",
                        column: x => x.TipVehiculID,
                        principalTable: "TipVehicul",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "Rezervare",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UtilizatorID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LocParcareID = table.Column<int>(type: "int", nullable: true),
                    DataRezervare = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rezervare", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Rezervare_LocParcare_LocParcareID",
                        column: x => x.LocParcareID,
                        principalTable: "LocParcare",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_LocParcare_TipVehiculID",
                table: "LocParcare",
                column: "TipVehiculID");

            migrationBuilder.CreateIndex(
                name: "IX_Rezervare_LocParcareID",
                table: "Rezervare",
                column: "LocParcareID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Rezervare");

            migrationBuilder.DropTable(
                name: "LocParcare");

            migrationBuilder.DropTable(
                name: "TipVehicul");
        }
    }
}
