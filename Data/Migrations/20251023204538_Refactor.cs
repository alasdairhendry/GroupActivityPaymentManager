using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class Refactor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ActivityMemberJoin_GroupMembers_MemberId",
                table: "ActivityMemberJoin");

            migrationBuilder.DropForeignKey(
                name: "FK_Dues_Activities_ActivityId",
                table: "Dues");

            migrationBuilder.DropForeignKey(
                name: "FK_Dues_GroupMembers_MemberId",
                table: "Dues");

            migrationBuilder.DropForeignKey(
                name: "FK_GroupMembers_Groups_GroupId",
                table: "GroupMembers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_GroupMembers",
                table: "GroupMembers");

            migrationBuilder.RenameTable(
                name: "GroupMembers",
                newName: "Members");

            migrationBuilder.RenameIndex(
                name: "IX_GroupMembers_GroupId",
                table: "Members",
                newName: "IX_Members_GroupId");

            migrationBuilder.AddColumn<bool>(
                name: "IsArchived",
                table: "Activities",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Members",
                table: "Members",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ActivityMemberJoin_Members_MemberId",
                table: "ActivityMemberJoin",
                column: "MemberId",
                principalTable: "Members",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Dues_Activities_ActivityId",
                table: "Dues",
                column: "ActivityId",
                principalTable: "Activities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Dues_Members_MemberId",
                table: "Dues",
                column: "MemberId",
                principalTable: "Members",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Members_Groups_GroupId",
                table: "Members",
                column: "GroupId",
                principalTable: "Groups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ActivityMemberJoin_Members_MemberId",
                table: "ActivityMemberJoin");

            migrationBuilder.DropForeignKey(
                name: "FK_Dues_Activities_ActivityId",
                table: "Dues");

            migrationBuilder.DropForeignKey(
                name: "FK_Dues_Members_MemberId",
                table: "Dues");

            migrationBuilder.DropForeignKey(
                name: "FK_Members_Groups_GroupId",
                table: "Members");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Members",
                table: "Members");

            migrationBuilder.DropColumn(
                name: "IsArchived",
                table: "Activities");

            migrationBuilder.RenameTable(
                name: "Members",
                newName: "GroupMembers");

            migrationBuilder.RenameIndex(
                name: "IX_Members_GroupId",
                table: "GroupMembers",
                newName: "IX_GroupMembers_GroupId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_GroupMembers",
                table: "GroupMembers",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ActivityMemberJoin_GroupMembers_MemberId",
                table: "ActivityMemberJoin",
                column: "MemberId",
                principalTable: "GroupMembers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Dues_Activities_ActivityId",
                table: "Dues",
                column: "ActivityId",
                principalTable: "Activities",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Dues_GroupMembers_MemberId",
                table: "Dues",
                column: "MemberId",
                principalTable: "GroupMembers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GroupMembers_Groups_GroupId",
                table: "GroupMembers",
                column: "GroupId",
                principalTable: "Groups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
