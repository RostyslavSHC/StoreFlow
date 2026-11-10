using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StoreFlow.API.Migrations
{
    /// <inheritdoc />
    public partial class AddCashPaymentDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "CashReceived",
                table: "Sales",
                type: "decimal(10,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ChangeDue",
                table: "Sales",
                type: "decimal(10,2)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CashReceived",
                table: "Sales");

            migrationBuilder.DropColumn(
                name: "ChangeDue",
                table: "Sales");
        }
    }
}
