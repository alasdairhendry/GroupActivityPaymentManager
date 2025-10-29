using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class ChangeActivityMemberrelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Dues_Activities_ActivityId",
                table: "Dues");

            migrationBuilder.DropForeignKey(
                name: "FK_Dues_GroupMembers_GroupMemberId",
                table: "Dues");

            migrationBuilder.RenameColumn(
                name: "GroupMemberId",
                table: "Dues",
                newName: "MemberId");

            migrationBuilder.RenameIndex(
                name: "IX_Dues_GroupMemberId",
                table: "Dues",
                newName: "IX_Dues_MemberId");

            migrationBuilder.AddColumn<bool>(
                name: "DuesExempt",
                table: "GroupMembers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<Guid>(
                name: "ActivityId",
                table: "Dues",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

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
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Dues_Activities_ActivityId",
                table: "Dues");

            migrationBuilder.DropForeignKey(
                name: "FK_Dues_GroupMembers_MemberId",
                table: "Dues");

            migrationBuilder.DropColumn(
                name: "DuesExempt",
                table: "GroupMembers");

            migrationBuilder.RenameColumn(
                name: "MemberId",
                table: "Dues",
                newName: "GroupMemberId");

            migrationBuilder.RenameIndex(
                name: "IX_Dues_MemberId",
                table: "Dues",
                newName: "IX_Dues_GroupMemberId");

            migrationBuilder.AlterColumn<Guid>(
                name: "ActivityId",
                table: "Dues",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Dues_Activities_ActivityId",
                table: "Dues",
                column: "ActivityId",
                principalTable: "Activities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Dues_GroupMembers_GroupMemberId",
                table: "Dues",
                column: "GroupMemberId",
                principalTable: "GroupMembers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
