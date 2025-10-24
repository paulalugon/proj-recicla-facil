using Microsoft.EntityFrameworkCore.Migrations;

namespace recicla_facil.Migrations
{
    public partial class AddUserIdToFeedback : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "GarbageCollectionFeedbacks",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserId",
                table: "GarbageCollectionFeedbacks");
        }
    }
}
