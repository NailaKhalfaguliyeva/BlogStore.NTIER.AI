using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlogStore_NTIER_AI_DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class mig3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ToxicScore",
                table: "Comments");

            migrationBuilder.RenameColumn(
                name: "ToxicCategories",
                table: "Comments",
                newName: "ToxicLabel");

            migrationBuilder.AddColumn<float>(
                name: "ToxicityScore",
                table: "Comments",
                type: "real",
                nullable: false,
                defaultValue: 0f);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ToxicityScore",
                table: "Comments");

            migrationBuilder.RenameColumn(
                name: "ToxicLabel",
                table: "Comments",
                newName: "ToxicCategories");

            migrationBuilder.AddColumn<double>(
                name: "ToxicScore",
                table: "Comments",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }
    }
}
