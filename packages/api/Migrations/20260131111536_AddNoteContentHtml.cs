using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NetNotes.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddNoteContentHtml : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ContentHtml",
                table: "Notes",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ContentHtml",
                table: "Notes");
        }
    }
}
