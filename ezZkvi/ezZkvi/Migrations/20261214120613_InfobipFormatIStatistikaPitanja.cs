using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ezZkvi.Migrations
{
    /// <inheritdoc />
    public partial class InfobipFormatIStatistikaPitanja : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "InfobipFormat",
                table: "Predmet",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Objasnjenje",
                table: "Pitanje",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "JePuniTest",
                table: "KvizSesija",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "PoeniZaNetacan",
                table: "KvizSesija",
                type: "numeric(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PoeniZaTacan",
                table: "KvizSesija",
                type: "numeric(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "InfobipSeedVerzija",
                table: "ApplicationSettings",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "StudentPitanjeStatistika",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    KorisnikId = table.Column<string>(type: "text", nullable: false),
                    PitanjeId = table.Column<int>(type: "integer", nullable: false),
                    BrojPokusaja = table.Column<int>(type: "integer", nullable: false),
                    BrojTacnih = table.Column<int>(type: "integer", nullable: false),
                    BrojNetacnih = table.Column<int>(type: "integer", nullable: false),
                    BrojPreskocenih = table.Column<int>(type: "integer", nullable: false),
                    ZadnjiPokusajTacan = table.Column<bool>(type: "boolean", nullable: false),
                    ZadnjiPokusaj = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentPitanjeStatistika", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentPitanjeStatistika_AspNetUsers_KorisnikId",
                        column: x => x.KorisnikId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudentPitanjeStatistika_Pitanje_PitanjeId",
                        column: x => x.PitanjeId,
                        principalTable: "Pitanje",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "ApplicationSettings",
                keyColumn: "Id",
                keyValue: 1,
                column: "InfobipSeedVerzija",
                value: 0);

            migrationBuilder.CreateIndex(
                name: "IX_StudentPitanjeStatistika_KorisnikId_PitanjeId",
                table: "StudentPitanjeStatistika",
                columns: new[] { "KorisnikId", "PitanjeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudentPitanjeStatistika_PitanjeId",
                table: "StudentPitanjeStatistika",
                column: "PitanjeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StudentPitanjeStatistika");

            migrationBuilder.DropColumn(
                name: "InfobipFormat",
                table: "Predmet");

            migrationBuilder.DropColumn(
                name: "Objasnjenje",
                table: "Pitanje");

            migrationBuilder.DropColumn(
                name: "JePuniTest",
                table: "KvizSesija");

            migrationBuilder.DropColumn(
                name: "PoeniZaNetacan",
                table: "KvizSesija");

            migrationBuilder.DropColumn(
                name: "PoeniZaTacan",
                table: "KvizSesija");

            migrationBuilder.DropColumn(
                name: "InfobipSeedVerzija",
                table: "ApplicationSettings");
        }
    }
}
