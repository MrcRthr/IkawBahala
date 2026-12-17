using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IkawBahala.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddVenueWebpage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Webpage",
                table: "Venues",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Webpage",
                table: "Venues");
        }
    }
}
