using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace P01_StudentSystem.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Courses",
                columns: table => new
                {
                    CrsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CrsName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    CrsDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CrsPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CrsStartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CrsEndDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Courses", x => x.CrsId);
                });

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    StdId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StdBirthDay = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StdName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    StdPhoneNumber = table.Column<string>(type: "char(10)", unicode: false, fixedLength: true, maxLength: 10, nullable: true),
                    StdRegisteredOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.StdId);
                });

            migrationBuilder.CreateTable(
                name: "Resources",
                columns: table => new
                {
                    ResId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CrsId = table.Column<int>(type: "int", nullable: false),
                    ResName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ResourceType = table.Column<int>(type: "int", nullable: false),
                    ResUrl = table.Column<string>(type: "varchar(max)", unicode: false, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Resources", x => x.ResId);
                    table.ForeignKey(
                        name: "FK_Resources_Courses_CrsId",
                        column: x => x.CrsId,
                        principalTable: "Courses",
                        principalColumn: "CrsId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HomeWorkSubmissions",
                columns: table => new
                {
                    HWSubmId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HWSubmContent = table.Column<string>(type: "varchar(max)", unicode: false, nullable: false),
                    ContentType = table.Column<int>(type: "int", nullable: false),
                    HWSubmSubmissionDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StdId = table.Column<int>(type: "int", nullable: false),
                    CrsId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HomeWorkSubmissions", x => x.HWSubmId);
                    table.ForeignKey(
                        name: "FK_HomeWorkSubmissions_Courses_CrsId",
                        column: x => x.CrsId,
                        principalTable: "Courses",
                        principalColumn: "CrsId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HomeWorkSubmissions_Students_StdId",
                        column: x => x.StdId,
                        principalTable: "Students",
                        principalColumn: "StdId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StudentCourses",
                columns: table => new
                {
                    StdId = table.Column<int>(type: "int", nullable: false),
                    CrsId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentCourses", x => new { x.StdId, x.CrsId });
                    table.ForeignKey(
                        name: "FK_StudentCourses_Courses_CrsId",
                        column: x => x.CrsId,
                        principalTable: "Courses",
                        principalColumn: "CrsId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudentCourses_Students_StdId",
                        column: x => x.StdId,
                        principalTable: "Students",
                        principalColumn: "StdId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HomeWorkSubmissions_CrsId",
                table: "HomeWorkSubmissions",
                column: "CrsId");

            migrationBuilder.CreateIndex(
                name: "IX_HomeWorkSubmissions_StdId",
                table: "HomeWorkSubmissions",
                column: "StdId");

            migrationBuilder.CreateIndex(
                name: "IX_Resources_CrsId",
                table: "Resources",
                column: "CrsId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentCourses_CrsId",
                table: "StudentCourses",
                column: "CrsId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HomeWorkSubmissions");

            migrationBuilder.DropTable(
                name: "Resources");

            migrationBuilder.DropTable(
                name: "StudentCourses");

            migrationBuilder.DropTable(
                name: "Courses");

            migrationBuilder.DropTable(
                name: "Students");
        }
    }
}
