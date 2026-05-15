using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace StudentAttendence.Migrations
{
    /// <inheritdoc />
    public partial class AddScheduledLecturesAndSchedulePosted : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "SchedulePosted",
                table: "Terms",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "ScheduledLectures",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TermId = table.Column<int>(type: "integer", nullable: false),
                    TermGroupScheduleId = table.Column<int>(type: "integer", nullable: false),
                    OccurrenceDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Status = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScheduledLectures", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ScheduledLectures_Terms_TermId",
                        column: x => x.TermId,
                        principalTable: "Terms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ScheduledLectures_TermGroupSchedules_TermGroupScheduleId",
                        column: x => x.TermGroupScheduleId,
                        principalTable: "TermGroupSchedules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ScheduledLectures_TermId",
                table: "ScheduledLectures",
                column: "TermId");

            migrationBuilder.CreateIndex(
                name: "IX_ScheduledLectures_TermGroupScheduleId_OccurrenceDate",
                table: "ScheduledLectures",
                columns: new[] { "TermGroupScheduleId", "OccurrenceDate" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ScheduledLectures");

            migrationBuilder.DropColumn(
                name: "SchedulePosted",
                table: "Terms");
        }
    }
}
