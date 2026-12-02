using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OttoOdder.ContentService.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddInfoPageQuizButton : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ButtonText",
                table: "InfoPages",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "QuizId",
                table: "InfoPages",
                type: "uniqueidentifier",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ButtonText",
                table: "InfoPages");

            migrationBuilder.DropColumn(
                name: "QuizId",
                table: "InfoPages");
        }
    }
}
