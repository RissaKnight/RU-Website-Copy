using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RU_ASP_Semester_Project.Migrations
{
    /// <inheritdoc />
    public partial class FixProfileForeignKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "nameof(StudentId)",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "nameof(EmployeeId)",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "nameof(AdminId)",
                table: "Admins");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "nameof(StudentId)",
                table: "Students",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "nameof(EmployeeId)",
                table: "Employees",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "nameof(AdminId)",
                table: "Admins",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
