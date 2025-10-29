using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class RemoveAddTransactionDueJoin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TransactionDueJoin");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TransactionDueJoin",
                columns: table => new
                {
                    DueId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TransactionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransactionDueJoin", x => new { x.DueId, x.TransactionId });
                    table.ForeignKey(
                        name: "FK_TransactionDueJoin_Dues_DueId",
                        column: x => x.DueId,
                        principalTable: "Dues",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TransactionDueJoin_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalTable: "Transactions",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_TransactionDueJoin_TransactionId",
                table: "TransactionDueJoin",
                column: "TransactionId");
        }
    }
}
