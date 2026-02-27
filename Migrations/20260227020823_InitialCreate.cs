using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pearlie.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "NetworkTiers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    NetworkTierName = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NetworkTiers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Plans",
                columns: table => new
                {
                    PlanId = table.Column<string>(type: "TEXT", nullable: false),
                    PlanIdType = table.Column<string>(type: "TEXT", nullable: false),
                    MarketingName = table.Column<string>(type: "TEXT", nullable: false),
                    SummaryUrl = table.Column<string>(type: "TEXT", nullable: false),
                    MarketingUrl = table.Column<string>(type: "TEXT", nullable: false),
                    PlanContact = table.Column<string>(type: "TEXT", nullable: false),
                    LastUpdatedOn = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Plans", x => x.PlanId);
                });

            migrationBuilder.CreateTable(
                name: "Formularies",
                columns: table => new
                {
                    PlanId = table.Column<string>(type: "TEXT", nullable: false),
                    DrugTier = table.Column<string>(type: "TEXT", nullable: false),
                    MailOrder = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Formularies", x => x.PlanId);
                    table.ForeignKey(
                        name: "FK_Formularies_Plans_PlanId",
                        column: x => x.PlanId,
                        principalTable: "Plans",
                        principalColumn: "PlanId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "NetworkTierPlan",
                columns: table => new
                {
                    NetworkTiersId = table.Column<int>(type: "INTEGER", nullable: false),
                    PlansPlanId = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NetworkTierPlan", x => new { x.NetworkTiersId, x.PlansPlanId });
                    table.ForeignKey(
                        name: "FK_NetworkTierPlan_NetworkTiers_NetworkTiersId",
                        column: x => x.NetworkTiersId,
                        principalTable: "NetworkTiers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_NetworkTierPlan_Plans_PlansPlanId",
                        column: x => x.PlansPlanId,
                        principalTable: "Plans",
                        principalColumn: "PlanId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PlanYears",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Year = table.Column<int>(type: "INTEGER", nullable: false),
                    PlanId = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlanYears", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlanYears_Plans_PlanId",
                        column: x => x.PlanId,
                        principalTable: "Plans",
                        principalColumn: "PlanId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_NetworkTierPlan_PlansPlanId",
                table: "NetworkTierPlan",
                column: "PlansPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_PlanYears_PlanId",
                table: "PlanYears",
                column: "PlanId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Formularies");

            migrationBuilder.DropTable(
                name: "NetworkTierPlan");

            migrationBuilder.DropTable(
                name: "PlanYears");

            migrationBuilder.DropTable(
                name: "NetworkTiers");

            migrationBuilder.DropTable(
                name: "Plans");
        }
    }
}
