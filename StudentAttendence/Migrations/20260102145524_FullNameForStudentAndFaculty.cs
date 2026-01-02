using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentAttendence.Migrations
{
    /// <inheritdoc />
    public partial class FullNameForStudentAndFaculty : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FullName",
                table: "Students",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FullName",
                table: "FacultyMembers",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            // Backfill FullName from the existing FirstName/LastName columns (avoid data loss)
            migrationBuilder.Sql("""
UPDATE "Students"
SET "FullName" = btrim(concat_ws(' ', "FirstName", "LastName"))
WHERE "FullName" IS NULL OR "FullName" = '';
""");

            migrationBuilder.Sql("""
UPDATE "FacultyMembers"
SET "FullName" = btrim(concat_ws(' ', "FirstName", "LastName"))
WHERE "FullName" IS NULL OR "FullName" = '';
""");

            // Make FullName required (NOT NULL) after backfill
            migrationBuilder.AlterColumn<string>(
                name: "FullName",
                table: "Students",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FullName",
                table: "FacultyMembers",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldNullable: true);

            // Drop old columns last
            migrationBuilder.DropColumn(
                name: "FirstName",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "LastName",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "FirstName",
                table: "FacultyMembers");

            migrationBuilder.DropColumn(
                name: "LastName",
                table: "FacultyMembers");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FirstName",
                table: "Students",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                table: "Students",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FirstName",
                table: "FacultyMembers",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                table: "FacultyMembers",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            // Best-effort rollback: put FullName into FirstName and leave LastName empty
            migrationBuilder.Sql("""
UPDATE "Students"
SET "FirstName" = COALESCE("FullName", '')
WHERE "FirstName" = '';
""");

            migrationBuilder.Sql("""
UPDATE "FacultyMembers"
SET "FirstName" = COALESCE("FullName", '')
WHERE "FirstName" = '';
""");

            migrationBuilder.DropColumn(
                name: "FullName",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "FullName",
                table: "FacultyMembers");
        }
    }
}
