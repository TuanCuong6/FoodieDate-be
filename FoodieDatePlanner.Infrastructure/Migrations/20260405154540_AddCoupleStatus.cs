using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodieDatePlanner.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCoupleStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "couples",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "couples");
        }
    }
}
