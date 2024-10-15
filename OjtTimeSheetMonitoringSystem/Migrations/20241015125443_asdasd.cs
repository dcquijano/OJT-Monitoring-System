using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OjtTimeSheetMonitoringSystem.Migrations
{
    /// <inheritdoc />
    public partial class asdasd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EvaluationCriteriaId",
                table: "SubCriteria",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SubCriteria_EvaluationCriteriaId",
                table: "SubCriteria",
                column: "EvaluationCriteriaId");

            migrationBuilder.AddForeignKey(
                name: "FK_SubCriteria_EvaluationCriteria_EvaluationCriteriaId",
                table: "SubCriteria",
                column: "EvaluationCriteriaId",
                principalTable: "EvaluationCriteria",
                principalColumn: "EvaluationCriteriaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SubCriteria_EvaluationCriteria_EvaluationCriteriaId",
                table: "SubCriteria");

            migrationBuilder.DropIndex(
                name: "IX_SubCriteria_EvaluationCriteriaId",
                table: "SubCriteria");

            migrationBuilder.DropColumn(
                name: "EvaluationCriteriaId",
                table: "SubCriteria");
        }
    }
}
