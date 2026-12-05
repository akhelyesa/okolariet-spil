using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OttoOdder.ContentService.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddWasteHierarchy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "WasteHierarchies",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IntroText = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WasteHierarchies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WasteHierarchyLevels",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WasteHierarchyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StepNumber = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SubTitleText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Example = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WasteHierarchyLevels", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WasteHierarchyLevels_WasteHierarchies_WasteHierarchyId",
                        column: x => x.WasteHierarchyId,
                        principalTable: "WasteHierarchies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_WasteHierarchyLevels_WasteHierarchyId",
                table: "WasteHierarchyLevels",
                column: "WasteHierarchyId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WasteHierarchyLevels");

            migrationBuilder.DropTable(
                name: "WasteHierarchies");
        }
    }
}
