using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UTB.Rusryl_Interaktivni_mapa_kasina.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class mysql_121_minor_final_fix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CreatorId",
                table: "UserLocations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "UserLocations",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatorId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "UserLocations",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatorId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "UserLocations",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatorId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "UserLocations",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatorId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "UserLocations",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatorId",
                value: 1);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatorId",
                table: "UserLocations");
        }
    }
}
