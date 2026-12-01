using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mehmansara.Migrations
{
    /// <inheritdoc />
    public partial class AddComissionTableFixed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "FristName",
                table: "Users",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Rooms",
                newName: "Info");

            migrationBuilder.AddColumn<bool>(
                name: "IsConfirmed",
                table: "RoomComments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "Commissions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TotalCommission = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    lastPaidDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Commissions", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Commissions",
                columns: new[] { "Id", "TotalCommission", "UpdatedAt", "lastPaidDate" },
                values: new object[] { 1, 0m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Commissions");

            migrationBuilder.DropColumn(
                name: "IsConfirmed",
                table: "RoomComments");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Users",
                newName: "FristName");

            migrationBuilder.RenameColumn(
                name: "Info",
                table: "Rooms",
                newName: "Description");
        }
    }
}
