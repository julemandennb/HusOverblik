using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HusOverblik.Migrations
{
    /// <inheritdoc />
    public partial class HouseholdMemberUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdMembers_AspNetRoles_RoleID",
                table: "HouseholdMembers");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdMembers_RoleID",
                table: "HouseholdMembers");

            migrationBuilder.DropColumn(
                name: "RoleID",
                table: "HouseholdMembers");

            migrationBuilder.AddColumn<int>(
                name: "Role",
                table: "HouseholdMembers",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Households_Uuid",
                table: "Households",
                column: "Uuid",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Households_Uuid",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "Role",
                table: "HouseholdMembers");

            migrationBuilder.AddColumn<string>(
                name: "RoleID",
                table: "HouseholdMembers",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_RoleID",
                table: "HouseholdMembers",
                column: "RoleID");

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdMembers_AspNetRoles_RoleID",
                table: "HouseholdMembers",
                column: "RoleID",
                principalTable: "AspNetRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
