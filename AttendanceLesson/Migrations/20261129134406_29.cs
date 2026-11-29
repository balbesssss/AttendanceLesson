using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AttendanceLesson.Migrations
{
    /// <inheritdoc />
    public partial class _29 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Schedules_GroupId",
                table: "Schedules");

            migrationBuilder.DropIndex(
                name: "IX_Logbooks_CreatedAt",
                table: "Logbooks");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Name_GroupId",
                table: "Users",
                columns: new[] { "Name", "GroupId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Schedules_GroupId_LessonId",
                table: "Schedules",
                columns: new[] { "GroupId", "LessonId" });

            migrationBuilder.CreateIndex(
                name: "IX_Lessons_Name",
                table: "Lessons",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Users_Name_GroupId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Schedules_GroupId_LessonId",
                table: "Schedules");

            migrationBuilder.DropIndex(
                name: "IX_Lessons_Name",
                table: "Lessons");

            migrationBuilder.CreateIndex(
                name: "IX_Schedules_GroupId",
                table: "Schedules",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_Logbooks_CreatedAt",
                table: "Logbooks",
                column: "CreatedAt");
        }
    }
}
