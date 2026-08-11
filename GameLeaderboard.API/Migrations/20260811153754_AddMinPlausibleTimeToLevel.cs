using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GameLeaderboard.API.Migrations
{
    /// <inheritdoc />
    public partial class AddMinPlausibleTimeToLevel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<float>(
                name: "MinPlausibleTimeSeconds",
                table: "Levels",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.UpdateData(
                table: "Levels",
                keyColumn: "Id",
                keyValue: 1,
                column: "MinPlausibleTimeSeconds",
                value: 3f);

            migrationBuilder.UpdateData(
                table: "Levels",
                keyColumn: "Id",
                keyValue: 2,
                column: "MinPlausibleTimeSeconds",
                value: 3f);

            migrationBuilder.UpdateData(
                table: "Levels",
                keyColumn: "Id",
                keyValue: 3,
                column: "MinPlausibleTimeSeconds",
                value: 3f);

            migrationBuilder.UpdateData(
                table: "Levels",
                keyColumn: "Id",
                keyValue: 4,
                column: "MinPlausibleTimeSeconds",
                value: 3f);

            migrationBuilder.UpdateData(
                table: "Levels",
                keyColumn: "Id",
                keyValue: 5,
                column: "MinPlausibleTimeSeconds",
                value: 3f);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MinPlausibleTimeSeconds",
                table: "Levels");
        }
    }
}
