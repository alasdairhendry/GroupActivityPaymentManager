using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class ReworkForLedgerTransactions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Dues_Activities_ActivityId",
                table: "Dues");

            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Dues_DueId",
                table: "Transactions");

            migrationBuilder.RenameColumn(
                name: "DueId",
                table: "Transactions",
                newName: "ActivityId");

            migrationBuilder.RenameColumn(
                name: "AmountPaid",
                table: "Transactions",
                newName: "Amount");

            migrationBuilder.RenameIndex(
                name: "IX_Transactions_DueId",
                table: "Transactions",
                newName: "IX_Transactions_ActivityId");

            migrationBuilder.AddColumn<DateTime>(
                name: "DateCreated",
                table: "Transactions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "MemberId",
                table: "Transactions",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "Transactions",
                type: "nvarchar(512)",
                maxLength: 512,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateCreated",
                table: "Dues",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Dues",
                type: "nvarchar(512)",
                maxLength: 512,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_MemberId",
                table: "Transactions",
                column: "MemberId");

            migrationBuilder.AddForeignKey(
                name: "FK_Dues_Activities_ActivityId",
                table: "Dues",
                column: "ActivityId",
                principalTable: "Activities",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Activities_ActivityId",
                table: "Transactions",
                column: "ActivityId",
                principalTable: "Activities",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Members_MemberId",
                table: "Transactions",
                column: "MemberId",
                principalTable: "Members",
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
                name: "FK_Transactions_Activities_ActivityId",
                table: "Transactions");

            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Members_MemberId",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Transactions_MemberId",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "DateCreated",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "MemberId",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "DateCreated",
                table: "Dues");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Dues");

            migrationBuilder.RenameColumn(
                name: "Amount",
                table: "Transactions",
                newName: "AmountPaid");

            migrationBuilder.RenameColumn(
                name: "ActivityId",
                table: "Transactions",
                newName: "DueId");

            migrationBuilder.RenameIndex(
                name: "IX_Transactions_ActivityId",
                table: "Transactions",
                newName: "IX_Transactions_DueId");

            migrationBuilder.AddForeignKey(
                name: "FK_Dues_Activities_ActivityId",
                table: "Dues",
                column: "ActivityId",
                principalTable: "Activities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Dues_DueId",
                table: "Transactions",
                column: "DueId",
                principalTable: "Dues",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
