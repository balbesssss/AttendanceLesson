using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AttendanceLesson.Migrations
{
    /// <inheritdoc />
    public partial class FixScheduleIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Schedules_GroupId_LessonId",
                table: "Schedules");

            migrationBuilder.CreateIndex(
                name: "IX_Schedules_GroupId_LessonId_Date_StartTime",
                table: "Schedules",
                columns: new[] { "GroupId", "LessonId", "Date", "StartTime" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Schedules_GroupId_LessonId_Date_StartTime",
                table: "Schedules");

            migrationBuilder.CreateIndex(
                name: "IX_Schedules_GroupId_LessonId",
                table: "Schedules",
                columns: new[] { "GroupId", "LessonId" },
                unique: true);
        }
    }
}
