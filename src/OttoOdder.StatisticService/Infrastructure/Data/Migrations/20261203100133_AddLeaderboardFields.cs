using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OttoOdder.StatisticService.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddLeaderboardFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Nickname",
                table: "QuizResults",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SessionId",
                table: "QuizResults",
                type: "uniqueidentifier",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Nickname",
                table: "QuizResults");

            migrationBuilder.DropColumn(
                name: "SessionId",
                table: "QuizResults");
        }
    }
}
