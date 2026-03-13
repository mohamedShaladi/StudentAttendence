using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace StudentAttendence.Migrations
{
    /// <inheritdoc />
    public partial class MakeRoomNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TermGroupSchedules_TermTimeLines_TermTimeLineId",
                table: "TermGroupSchedules");

            migrationBuilder.DropTable(
                name: "TermTimeLines");

            migrationBuilder.DropIndex(
                name: "IX_TermGroupSchedules_TermTimeLineId",
                table: "TermGroupSchedules");

            migrationBuilder.DropColumn(
                name: "TermTimeLineId",
                table: "TermGroupSchedules");

            migrationBuilder.AlterColumn<int>(
                name: "RoomId",
                table: "TermGroupSchedules",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddColumn<TimeSpan>(
                name: "EndTime",
                table: "TermGroupSchedules",
                type: "interval",
                nullable: false,
                defaultValue: new TimeSpan(0, 0, 0, 0, 0));

            migrationBuilder.AddColumn<TimeSpan>(
                name: "StartTime",
                table: "TermGroupSchedules",
                type: "interval",
                nullable: false,
                defaultValue: new TimeSpan(0, 0, 0, 0, 0));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EndTime",
                table: "TermGroupSchedules");

            migrationBuilder.DropColumn(
                name: "StartTime",
                table: "TermGroupSchedules");

            migrationBuilder.AlterColumn<int>(
                name: "RoomId",
                table: "TermGroupSchedules",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TermTimeLineId",
                table: "TermGroupSchedules",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "TermTimeLines",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TermId = table.Column<int>(type: "integer", nullable: false),
                    EndTime = table.Column<TimeSpan>(type: "interval", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    StartTime = table.Column<TimeSpan>(type: "interval", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TermTimeLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TermTimeLines_Terms_TermId",
                        column: x => x.TermId,
                        principalTable: "Terms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TermGroupSchedules_TermTimeLineId",
                table: "TermGroupSchedules",
                column: "TermTimeLineId");

            migrationBuilder.CreateIndex(
                name: "IX_TermTimeLines_TermId",
                table: "TermTimeLines",
                column: "TermId");

            migrationBuilder.AddForeignKey(
                name: "FK_TermGroupSchedules_TermTimeLines_TermTimeLineId",
                table: "TermGroupSchedules",
                column: "TermTimeLineId",
                principalTable: "TermTimeLines",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
