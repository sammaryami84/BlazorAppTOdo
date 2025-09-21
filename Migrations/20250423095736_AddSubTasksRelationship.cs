using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlazorAppTOdo.Migrations
{
    public partial class AddSubTasksRelationship : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ParentId",
                table: "ToDoItems",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ToDoItems_ParentId",
                table: "ToDoItems",
                column: "ParentId");

            migrationBuilder.AddForeignKey(
                name: "FK_ToDoItems_ToDoItems_ParentId",
                table: "ToDoItems",
                column: "ParentId",
                principalTable: "ToDoItems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(name: "FK_ToDoItems_ToDoItems_ParentId", table: "ToDoItems");
            migrationBuilder.DropIndex(name: "IX_ToDoItems_ParentId", table: "ToDoItems");
            migrationBuilder.DropColumn(name: "ParentId", table: "ToDoItems");
        }
    }
}