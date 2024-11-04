using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OjtTimeSheetMonitoringSystem.Migrations
{
    /// <inheritdoc />
    public partial class new1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EmailVerifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VerificationCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AdminId = table.Column<int>(type: "int", nullable: true),
                    OjtId = table.Column<int>(type: "int", nullable: true),
                    DateGenerated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmailVerifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmailVerifications_Admin_AdminId",
                        column: x => x.AdminId,
                        principalTable: "Admin",
                        principalColumn: "AdminId");
                    table.ForeignKey(
                        name: "FK_EmailVerifications_Ojt_OjtId",
                        column: x => x.OjtId,
                        principalTable: "Ojt",
                        principalColumn: "OjtId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmailVerifications_AdminId",
                table: "EmailVerifications",
                column: "AdminId");

            migrationBuilder.CreateIndex(
                name: "IX_EmailVerifications_OjtId",
                table: "EmailVerifications",
                column: "OjtId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmailVerifications");
        }
    }
}
