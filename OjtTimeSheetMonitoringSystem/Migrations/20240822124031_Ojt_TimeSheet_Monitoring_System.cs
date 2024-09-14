using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OjtTimeSheetMonitoringSystem.Migrations
{
    /// <inheritdoc />
    public partial class Ojt_TimeSheet_Monitoring_System : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "School",
                columns: table => new
                {
                    SchoolId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SchoolName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactPerson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailAddress = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_School", x => x.SchoolId);
                });

            migrationBuilder.CreateTable(
                name: "Ojt",
                columns: table => new
                {
                    OjtId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "20240001, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    TimeInAM = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TimeOutAM = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TimeInPM = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TimeOutPM = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TotalHours = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalAccumulatedHours = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ojt", x => x.OjtId);
                    table.ForeignKey(
                        name: "FK_Ojt_School_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "School",
                        principalColumn: "SchoolId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Attendance",
                columns: table => new
                {
                    AttendanceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OjtId = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TimeInAM = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TimeOutAM = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TimeInPM = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TimeOutPM = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TotalHours = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalAccumulatedHours = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attendance", x => x.AttendanceId);
                    table.ForeignKey(
                        name: "FK_Attendance_Ojt_OjtId",
                        column: x => x.OjtId,
                        principalTable: "Ojt",
                        principalColumn: "OjtId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Attendance_OjtId",
                table: "Attendance",
                column: "OjtId");

            migrationBuilder.CreateIndex(
                name: "IX_Ojt_SchoolId",
                table: "Ojt",
                column: "SchoolId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Attendance");

            migrationBuilder.DropTable(
                name: "Ojt");

            migrationBuilder.DropTable(
                name: "School");
        }
    }
}
