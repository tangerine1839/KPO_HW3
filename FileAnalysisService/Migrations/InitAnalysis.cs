using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FileAnalysisService.Migrations;

public partial class InitAnalysis : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "AnalysisReports",
            columns: table => new
            {
                ReportId = table.Column<Guid>(type: "uuid", nullable: false),
                WorkId = table.Column<Guid>(type: "uuid", nullable: false),
                AssignmentId = table.Column<string>(type: "text", nullable: false),
                Status = table.Column<int>(type: "integer", nullable: false),
                IsPlagiarism = table.Column<bool>(type: "boolean", nullable: false),
                Message = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AnalysisReports", x => x.ReportId);
            });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AnalysisReports");
    }
}

