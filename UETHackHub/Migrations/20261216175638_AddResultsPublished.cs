using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UETHackHub.Migrations
{
    /// <inheritdoc />
    public partial class AddResultsPublished : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "ResultsPublished",
                table: "Hackathons",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ResultsPublished",
                table: "Hackathons");
        }
    }
}
