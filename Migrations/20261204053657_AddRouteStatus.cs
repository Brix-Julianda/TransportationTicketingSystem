using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UserMaintenance.Migrations
{
    /// <inheritdoc />
    public partial class AddRouteStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RouteStatus",
                table: "Routes",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RouteStatus",
                table: "Routes");
        }
    }
}
