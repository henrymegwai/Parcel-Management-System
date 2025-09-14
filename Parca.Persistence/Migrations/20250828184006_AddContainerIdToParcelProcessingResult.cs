using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Parca.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddContainerIdToParcelProcessingResult : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ContainerId",
                table: "ParcelProcessingResults",
                type: "TEXT",
                maxLength: 50,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ContainerId",
                table: "ParcelProcessingResults");
        }
    }
}
