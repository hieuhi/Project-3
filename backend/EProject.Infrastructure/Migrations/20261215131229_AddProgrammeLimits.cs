using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EProject.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddProgrammeLimits : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsFree",
                table: "Programmes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "MaxParticipants",
                table: "Programmes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MinAge",
                table: "Programmes",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsFree",
                table: "Programmes");

            migrationBuilder.DropColumn(
                name: "MaxParticipants",
                table: "Programmes");

            migrationBuilder.DropColumn(
                name: "MinAge",
                table: "Programmes");
        }
    }
}
