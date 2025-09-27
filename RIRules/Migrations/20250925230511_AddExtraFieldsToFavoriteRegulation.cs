using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RIRules.Migrations
{
    /// <inheritdoc />
    public partial class AddExtraFieldsToFavoriteRegulation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Chapter",
                table: "Favorites",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ChapterName",
                table: "Favorites",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OrganizationName",
                table: "Favorites",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OrganizationWebsite",
                table: "Favorites",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Subchapter",
                table: "Favorites",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SubchapterName",
                table: "Favorites",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Chapter",
                table: "Favorites");

            migrationBuilder.DropColumn(
                name: "ChapterName",
                table: "Favorites");

            migrationBuilder.DropColumn(
                name: "OrganizationName",
                table: "Favorites");

            migrationBuilder.DropColumn(
                name: "OrganizationWebsite",
                table: "Favorites");

            migrationBuilder.DropColumn(
                name: "Subchapter",
                table: "Favorites");

            migrationBuilder.DropColumn(
                name: "SubchapterName",
                table: "Favorites");
        }
    }
}
