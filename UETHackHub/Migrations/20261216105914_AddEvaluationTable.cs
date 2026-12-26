using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UETHackHub.Migrations
{
    /// <inheritdoc />
    public partial class AddEvaluationTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Evaluations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SubmissionId = table.Column<int>(type: "int", nullable: false),
                    JudgeId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Innovation = table.Column<int>(type: "int", nullable: false),
                    TechnicalExecution = table.Column<int>(type: "int", nullable: false),
                    Presentation = table.Column<int>(type: "int", nullable: false),
                    Feedback = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    EvaluatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Evaluations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Evaluations_AspNetUsers_JudgeId",
                        column: x => x.JudgeId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Evaluations_Submissions_SubmissionId",
                        column: x => x.SubmissionId,
                        principalTable: "Submissions",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Evaluations_JudgeId",
                table: "Evaluations",
                column: "JudgeId");

            migrationBuilder.CreateIndex(
                name: "IX_Evaluations_SubmissionId_JudgeId",
                table: "Evaluations",
                columns: new[] { "SubmissionId", "JudgeId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Evaluations");
        }
    }
}
