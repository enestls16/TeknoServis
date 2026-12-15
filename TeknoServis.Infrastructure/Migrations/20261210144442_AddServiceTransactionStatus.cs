
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TeknoServis.Infrastructure.Migrations
{
    public partial class AddServiceTransactionStatus : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NewStatus",
                table: "ServiceTransactions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PreviousStatus",
                table: "ServiceTransactions",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NewStatus",
                table: "ServiceTransactions");

            migrationBuilder.DropColumn(
                name: "PreviousStatus",
                table: "ServiceTransactions");
        }
    }
}
