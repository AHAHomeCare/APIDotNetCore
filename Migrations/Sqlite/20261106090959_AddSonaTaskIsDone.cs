using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ESAPAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddSonaTaskIsDone : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsDone",
                table: "SonaTasks",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDone",
                table: "SonaTasks");
        }
    }
}
