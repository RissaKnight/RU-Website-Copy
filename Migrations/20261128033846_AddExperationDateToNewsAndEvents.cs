using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RU_ASP_Semester_Project.Migrations
{
    /// <inheritdoc />
    public partial class AddExperationDateToNewsAndEvents : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ExpirationDate",
                table: "News",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ExpirationDate",
                table: "Events",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExpirationDate",
                table: "News");

            migrationBuilder.DropColumn(
                name: "ExpirationDate",
                table: "Events");
        }
    }
}
