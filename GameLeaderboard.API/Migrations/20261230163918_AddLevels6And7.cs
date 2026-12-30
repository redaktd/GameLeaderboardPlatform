using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GameLeaderboard.API.Migrations
{
    /// <inheritdoc />
    public partial class AddLevels6And7 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Levels",
                columns: new[] { "Id", "MinPlausibleTimeSeconds", "Name", "OrderIndex" },
                values: new object[,]
                {
                    { 6, 3f, "Level 6", 6 },
                    { 7, 3f, "Level 7", 7 }
                });

            // The game stopped sending scores before this API version went live, so runs
            // submitted in between were saved with a score of 0. Same formula as ScoreRules.
            migrationBuilder.Sql(@"
                UPDATE ""GameSessions""
                SET ""Score"" = GREATEST(0, 10000 - ROUND(""TimeSeconds""::numeric * 10)::int - ""Deaths"" * 500)
                WHERE ""Score"" = 0;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Levels",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Levels",
                keyColumn: "Id",
                keyValue: 7);
        }
    }
}
