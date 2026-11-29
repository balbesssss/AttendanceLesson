using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AttendanceLesson.Migrations
{
    /// <inheritdoc />
    public partial class _30 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Schedules_GroupId_LessonId",
                table: "Schedules");

            migrationBuilder.CreateIndex(
                name: "IX_Schedules_GroupId_LessonId",
                table: "Schedules",
                columns: new[] { "GroupId", "LessonId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Schedules_GroupId_LessonId",
                table: "Schedules");

            migrationBuilder.CreateIndex(
                name: "IX_Schedules_GroupId_LessonId",
                table: "Schedules",
                columns: new[] { "GroupId", "LessonId" });
        }
    }
}
