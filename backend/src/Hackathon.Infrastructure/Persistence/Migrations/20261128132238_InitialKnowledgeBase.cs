using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Hackathon.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialKnowledgeBase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "drug_effects",
                columns: table => new
                {
                    drug_id = table.Column<string>(type: "text", nullable: false),
                    effect_cui = table.Column<string>(type: "text", nullable: false),
                    frequency = table.Column<double>(type: "double precision", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_drug_effects", x => new { x.drug_id, x.effect_cui });
                });

            migrationBuilder.CreateTable(
                name: "drug_indications",
                columns: table => new
                {
                    drug_id = table.Column<string>(type: "text", nullable: false),
                    effect_cui = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_drug_indications", x => new { x.drug_id, x.effect_cui });
                });

            migrationBuilder.CreateTable(
                name: "drug_interactions",
                columns: table => new
                {
                    drug_a = table.Column<string>(type: "text", nullable: false),
                    drug_b = table.Column<string>(type: "text", nullable: false),
                    level = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_drug_interactions", x => new { x.drug_a, x.drug_b });
                });

            migrationBuilder.CreateTable(
                name: "drugs",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    atc_codes = table.Column<string[]>(type: "text[]", nullable: false),
                    anticholinergic_burden = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_drugs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "effects",
                columns: table => new
                {
                    cui = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_effects", x => x.cui);
                });

            migrationBuilder.CreateTable(
                name: "patient_cases",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    title = table.Column<string>(type: "text", nullable: false),
                    age = table.Column<int>(type: "integer", nullable: false),
                    sex = table.Column<string>(type: "text", nullable: false),
                    chief_complaint = table.Column<string>(type: "text", nullable: false),
                    expected_hidden_cause = table.Column<string>(type: "text", nullable: true),
                    events = table.Column<string>(type: "jsonb", nullable: true),
                    labs = table.Column<string>(type: "jsonb", nullable: true),
                    medications = table.Column<string>(type: "jsonb", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_patient_cases", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "toxidromes",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    symptoms = table.Column<string[]>(type: "text[]", nullable: false),
                    min_matches = table.Column<int>(type: "integer", nullable: false),
                    reference = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_toxidromes", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "unreported_substances",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    substance_id = table.Column<string>(type: "text", nullable: false),
                    display_name = table.Column<string>(type: "text", nullable: false),
                    toxidrome_id = table.Column<string>(type: "text", nullable: false),
                    requires_drug_class = table.Column<string>(type: "text", nullable: true),
                    mechanism = table.Column<string>(type: "text", nullable: false),
                    question = table.Column<string>(type: "text", nullable: false),
                    reference = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_unreported_substances", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_drug_effects_effect_cui",
                table: "drug_effects",
                column: "effect_cui");

            migrationBuilder.CreateIndex(
                name: "IX_drug_interactions_drug_b",
                table: "drug_interactions",
                column: "drug_b");

            migrationBuilder.CreateIndex(
                name: "IX_effects_name",
                table: "effects",
                column: "name");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "drug_effects");

            migrationBuilder.DropTable(
                name: "drug_indications");

            migrationBuilder.DropTable(
                name: "drug_interactions");

            migrationBuilder.DropTable(
                name: "drugs");

            migrationBuilder.DropTable(
                name: "effects");

            migrationBuilder.DropTable(
                name: "patient_cases");

            migrationBuilder.DropTable(
                name: "toxidromes");

            migrationBuilder.DropTable(
                name: "unreported_substances");
        }
    }
}
