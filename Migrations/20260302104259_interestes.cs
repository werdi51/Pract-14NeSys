using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace pract12True.Migrations
{
    /// <inheritdoc />
    public partial class interestes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "interestgroups",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_interestgroups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserInterestGroups",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    InterestGroupId = table.Column<int>(type: "int", nullable: false),
                    JoinedAt = table.Column<DateOnly>(type: "date", nullable: false),
                    IsModerator = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserInterestGroups", x => new { x.UserId, x.InterestGroupId });
                    table.ForeignKey(
                        name: "FK_UserInterestGroups_interestgroups_InterestGroupId",
                        column: x => x.InterestGroupId,
                        principalTable: "interestgroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserInterestGroups_userss_UserId",
                        column: x => x.UserId,
                        principalTable: "userss",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserInterestGroups_InterestGroupId",
                table: "UserInterestGroups",
                column: "InterestGroupId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserInterestGroups");

            migrationBuilder.DropTable(
                name: "interestgroups");
        }
    }
}
