using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hackathon.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AlignCaseShapeWithFrontend : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "expected_hidden_cause",
                table: "patient_cases");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "expected_hidden_cause",
                table: "patient_cases",
                type: "text",
                nullable: true);
        }
    }
}
