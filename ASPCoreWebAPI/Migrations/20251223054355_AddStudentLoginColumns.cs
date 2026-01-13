using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ASPCoreWebAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddStudentLoginColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "LoginPassword",
                table: "Students",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LoginUserName",
                table: "Students",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LoginPassword",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "LoginUserName",
                table: "Students");
        }
    }
}
