using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentAttendence.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSubjectFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Department",
                table: "Subjects");

            migrationBuilder.RenameColumn(
                name: "Code",
                table: "Subjects",
                newName: "Symbol");

            migrationBuilder.RenameIndex(
                name: "IX_Subjects_Code",
                table: "Subjects",
                newName: "IX_Subjects_Symbol");

            migrationBuilder.AddColumn<int>(
                name: "Units",
                table: "Subjects",
                type: "integer",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "WeeklyHours",
                table: "Subjects",
                type: "integer",
                nullable: false,
                defaultValue: 1);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Units",
                table: "Subjects");

            migrationBuilder.DropColumn(
                name: "WeeklyHours",
                table: "Subjects");

            migrationBuilder.RenameColumn(
                name: "Symbol",
                table: "Subjects",
                newName: "Code");

            migrationBuilder.RenameIndex(
                name: "IX_Subjects_Symbol",
                table: "Subjects",
                newName: "IX_Subjects_Code");

            migrationBuilder.AddColumn<string>(
                name: "Department",
                table: "Subjects",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);
        }
    }
}
