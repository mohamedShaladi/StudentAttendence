using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace StudentAttendence.Migrations
{
    /// <inheritdoc />
    public partial class AddLectureAttendance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LectureAttendances",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ScheduledLectureId = table.Column<int>(type: "integer", nullable: false),
                    TermStudentSubjectGroupId = table.Column<int>(type: "integer", nullable: false),
                    Attended = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LectureAttendances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LectureAttendances_ScheduledLectures_ScheduledLectureId",
                        column: x => x.ScheduledLectureId,
                        principalTable: "ScheduledLectures",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LectureAttendances_TermStudentSubjectGroups_TermStudentSubjectGroupId",
                        column: x => x.TermStudentSubjectGroupId,
                        principalTable: "TermStudentSubjectGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LectureAttendances_ScheduledLectureId_TermStudentSubjectGroupId",
                table: "LectureAttendances",
                columns: new[] { "ScheduledLectureId", "TermStudentSubjectGroupId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LectureAttendances_TermStudentSubjectGroupId",
                table: "LectureAttendances",
                column: "TermStudentSubjectGroupId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LectureAttendances");
        }
    }
}
