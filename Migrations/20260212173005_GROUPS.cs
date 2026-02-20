using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace pract12True.Migrations
{
    /// <inheritdoc />
    public partial class GROUPS : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GroupId",
                table: "userss",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.CreateTable(
                name: "groups",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_groups", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Group",
                columns: new[] { "id", "Role" },
                values: new object[] { 1, "Пользователь" }
                );

            migrationBuilder.CreateIndex(
                name: "IX_userss_GroupId",
                table: "userss",
                column: "GroupId");

            migrationBuilder.AddForeignKey(
                name: "FK_userss_groups_GroupId",
                table: "userss",
                column: "GroupId",
                principalTable: "groups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_userss_groups_GroupId",
                table: "userss");

            migrationBuilder.DropTable(
                name: "groups");

            migrationBuilder.DropIndex(
                name: "IX_userss_GroupId",
                table: "userss");

            migrationBuilder.DropColumn(
                name: "GroupId",
                table: "userss");
        }
    }
}
