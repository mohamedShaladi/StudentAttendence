using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentAttendence.Migrations
{
    /// <inheritdoc />
    public partial class AddScheduledLectureQr : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "Qr",
                table: "ScheduledLectures",
                type: "uuid",
                nullable: false,
                defaultValueSql: "gen_random_uuid()");

            migrationBuilder.CreateIndex(
                name: "IX_ScheduledLectures_Qr",
                table: "ScheduledLectures",
                column: "Qr",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ScheduledLectures_Qr",
                table: "ScheduledLectures");

            migrationBuilder.DropColumn(
                name: "Qr",
                table: "ScheduledLectures");
        }
    }
}
