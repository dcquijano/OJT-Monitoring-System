using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OjtTimeSheetMonitoringSystem.Migrations
{
    /// <inheritdoc />
    public partial class aika : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImagePath",
                table: "Assignment",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImagePath",
                table: "Assignment");
        }
    }
}
