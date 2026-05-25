using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AnimalHelp.API.Migrations
{
    /// <inheritdoc />
    public partial class AddPhotoToAnimalRequest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PhotoUrl",
                table: "AnimalRequests",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PhotoUrl",
                table: "AnimalRequests");
        }
    }
}
