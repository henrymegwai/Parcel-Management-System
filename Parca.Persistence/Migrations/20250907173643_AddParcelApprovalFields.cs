using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Parca.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddParcelApprovalFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ApprovalNotes",
                table: "ParcelProcessingResults",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedAt",
                table: "ParcelProcessingResults",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "ParcelProcessingResults",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ApprovalNotes",
                table: "ParcelProcessingResults");

            migrationBuilder.DropColumn(
                name: "ApprovedAt",
                table: "ParcelProcessingResults");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "ParcelProcessingResults");
        }
    }
}
