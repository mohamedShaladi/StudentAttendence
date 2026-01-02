using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace StudentAttendence.Migrations
{
    /// <inheritdoc />
    public partial class SubjectTermGroups : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SubjectTerms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SubjectId = table.Column<int>(type: "integer", nullable: false),
                    TermId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubjectTerms", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SubjectTerms_Subjects_SubjectId",
                        column: x => x.SubjectId,
                        principalTable: "Subjects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SubjectTerms_Terms_TermId",
                        column: x => x.TermId,
                        principalTable: "Terms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TermGroups",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SubjectTermId = table.Column<int>(type: "integer", nullable: false),
                    GroupName = table.Column<string>(type: "text", nullable: false),
                    FacultyMemberId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TermGroups", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TermGroups_FacultyMembers_FacultyMemberId",
                        column: x => x.FacultyMemberId,
                        principalTable: "FacultyMembers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TermGroups_SubjectTerms_SubjectTermId",
                        column: x => x.SubjectTermId,
                        principalTable: "SubjectTerms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SubjectTerms_SubjectId",
                table: "SubjectTerms",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_SubjectTerms_TermId_SubjectId",
                table: "SubjectTerms",
                columns: new[] { "TermId", "SubjectId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TermGroups_FacultyMemberId",
                table: "TermGroups",
                column: "FacultyMemberId");

            migrationBuilder.CreateIndex(
                name: "IX_TermGroups_SubjectTermId_GroupName",
                table: "TermGroups",
                columns: new[] { "SubjectTermId", "GroupName" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TermGroups");

            migrationBuilder.DropTable(
                name: "SubjectTerms");
        }
    }
}
