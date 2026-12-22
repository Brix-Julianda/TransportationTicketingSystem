using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UserMaintenance.Migrations
{
    /// <inheritdoc />
    public partial class AddRouteDate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "RouteDate",
                table: "Routes",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            // migrationBuilder.CreateTable(
            //     name: "RouteList",
            //     columns: table => new
            //     {
            //         Id = table.Column<int>(type: "int", nullable: false)
            //             .Annotation("SqlServer:Identity", "1, 1"),
            //         Route_Cd = table.Column<int>(type: "int", nullable: false),
            //         Route_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //         Island = table.Column<string>(type: "nvarchar(max)", nullable: false)
            //     },
            //     constraints: table =>
            //     {
            //         table.PrimaryKey("PK_RouteList", x => x.Id);
            //     });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // migrationBuilder.DropTable(
            //     name: "RouteList");

            migrationBuilder.DropColumn(
                name: "RouteDate",
                table: "Routes");
        }
    }
}
