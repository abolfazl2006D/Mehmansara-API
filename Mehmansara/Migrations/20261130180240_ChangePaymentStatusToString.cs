
using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mehmansara.Migrations
{
    public partial class ChangePaymentStatusToString : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // حذف موقت رابطه پرداخت و رزرو
            migrationBuilder.DropForeignKey(
                name: "FK_Payments_Bookings_BookingId",
                table: "Payments");

            // تبدیل Status از int به string
            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Payments",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            // اصلاح طول Authority
            migrationBuilder.AlterColumn<string>(
                name: "Authority",
                table: "Payments",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            // اضافه کردن ستون RefId
            migrationBuilder.AddColumn<long>(
                name: "RefId",
                table: "Payments",
                type: "bigint",
                nullable: true);

            // ایجاد جدول سوابق پرداخت کمیسیون
            migrationBuilder.CreateTable(
                name: "CommissionPayments",
                columns: table => new
                {
                    Id = table.Column<int>(
                        type: "int",
                        nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),

                    Amount = table.Column<decimal>(
                        type: "decimal(18,2)",
                        nullable: false),

                    TrackingNumber = table.Column<string>(
                        type: "nvarchar(450)",
                        nullable: false),

                    PaymentDate = table.Column<DateTime>(
                        type: "datetime2",
                        nullable: false),

                    Description = table.Column<string>(
                        type: "nvarchar(max)",
                        nullable: true),

                    AdminUserId = table.Column<int>(
                        type: "int",
                        nullable: false),

                    Status = table.Column<string>(
                        type: "nvarchar(max)",
                        nullable: false),

                    ConfirmedAt = table.Column<DateTime>(
                        type: "datetime2",
                        nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey(
                        "PK_CommissionPayments",
                        x => x.Id);
                });

            // جلوگیری از Authority تکراری
            migrationBuilder.CreateIndex(
                name: "IX_Payments_Authority",
                table: "Payments",
                column: "Authority",
                unique: true,
                filter: "[Authority] IS NOT NULL");

            // جلوگیری از RefId تکراری
            migrationBuilder.CreateIndex(
                name: "IX_Payments_RefId",
                table: "Payments",
                column: "RefId",
                unique: true,
                filter: "[RefId] IS NOT NULL");

            // جلوگیری از شماره پیگیری تکراری کمیسیون
            migrationBuilder.CreateIndex(
                name: "IX_CommissionPayments_TrackingNumber",
                table: "CommissionPayments",
                column: "TrackingNumber",
                unique: true);

            // برقراری مجدد رابطه پرداخت و رزرو
            migrationBuilder.AddForeignKey(
                name: "FK_Payments_Bookings_BookingId",
                table: "Payments",
                column: "BookingId",
                principalTable: "Bookings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // حذف رابطه پرداخت و رزرو
            migrationBuilder.DropForeignKey(
                name: "FK_Payments_Bookings_BookingId",
                table: "Payments");

            // حذف جدول پرداخت کمیسیون
            migrationBuilder.DropTable(
                name: "CommissionPayments");

            // حذف ایندکس Authority
            migrationBuilder.DropIndex(
                name: "IX_Payments_Authority",
                table: "Payments");

            // حذف ایندکس RefId
            migrationBuilder.DropIndex(
                name: "IX_Payments_RefId",
                table: "Payments");

            // حذف ستون RefId
            migrationBuilder.DropColumn(
                name: "RefId",
                table: "Payments");

            // تبدیل وضعیت‌های متنی به عددی
            migrationBuilder.Sql(@"
                UPDATE Payments
                SET Status = CASE
                    WHEN Status = 'Pending' THEN '0'
                    WHEN Status = 'Success' THEN '1'
                    WHEN Status = 'Failed' THEN '2'
                    ELSE '0'
                END
            ");

            // بازگرداندن Status به int
            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "Payments",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            // بازگرداندن Authority به حالت قبلی
            migrationBuilder.AlterColumn<string>(
                name: "Authority",
                table: "Payments",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            // بازگرداندن رابطه قبلی
            migrationBuilder.AddForeignKey(
                name: "FK_Payments_Bookings_BookingId",
                table: "Payments",
                column: "BookingId",
                principalTable: "Bookings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
