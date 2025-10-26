using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InvestiWise.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddInvestorProfileFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "LiquidityNeed",
                table: "InvestorProfiles",
                type: "int",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AddColumn<decimal>(
                name: "Amount",
                table: "InvestorProfiles",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Amount",
                table: "InvestorProfiles");

            migrationBuilder.AlterColumn<bool>(
                name: "LiquidityNeed",
                table: "InvestorProfiles",
                type: "bit",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");
        }
    }
}
