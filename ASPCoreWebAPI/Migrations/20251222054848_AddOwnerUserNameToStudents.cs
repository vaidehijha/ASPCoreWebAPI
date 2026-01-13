using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ASPCoreWebAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddOwnerUserNameToStudents : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OwnerUserName",
                table: "Students",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OwnerUserName",
                table: "Students");
        }
    }
}
