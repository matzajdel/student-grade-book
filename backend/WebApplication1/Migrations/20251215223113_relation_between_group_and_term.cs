using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplication1.Migrations
{
    /// <inheritdoc />
    public partial class relation_between_group_and_term : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Groups_Terms_TermId",
                table: "Groups");

            migrationBuilder.DropIndex(
                name: "IX_Groups_TermId",
                table: "Groups");

            migrationBuilder.DropColumn(
                name: "TermId",
                table: "Groups");

            migrationBuilder.AddColumn<int>(
                name: "GroupId",
                table: "Terms",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Terms_GroupId",
                table: "Terms",
                column: "GroupId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Terms_Groups_GroupId",
                table: "Terms",
                column: "GroupId",
                principalTable: "Groups",
                principalColumn: "GroupId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Terms_Groups_GroupId",
                table: "Terms");

            migrationBuilder.DropIndex(
                name: "IX_Terms_GroupId",
                table: "Terms");

            migrationBuilder.DropColumn(
                name: "GroupId",
                table: "Terms");

            migrationBuilder.AddColumn<int>(
                name: "TermId",
                table: "Groups",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Groups_TermId",
                table: "Groups",
                column: "TermId");

            migrationBuilder.AddForeignKey(
                name: "FK_Groups_Terms_TermId",
                table: "Groups",
                column: "TermId",
                principalTable: "Terms",
                principalColumn: "TermId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
