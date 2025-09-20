using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PF_LAB3_BSIT31A2_Ronan_Justine_Ga.Migrations.GreedDb
{
    /// <inheritdoc />
    public partial class GreedDbInitial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Cards",
                keyColumn: "Id",
                keyValue: 1,
                column: "DateCreated",
                value: new DateTime(2025, 9, 20, 16, 22, 1, 524, DateTimeKind.Local).AddTicks(3954));

            migrationBuilder.UpdateData(
                table: "Cards",
                keyColumn: "Id",
                keyValue: 2,
                column: "DateCreated",
                value: new DateTime(2025, 9, 20, 16, 22, 1, 524, DateTimeKind.Local).AddTicks(3957));

            migrationBuilder.UpdateData(
                table: "Cards",
                keyColumn: "Id",
                keyValue: 3,
                column: "DateCreated",
                value: new DateTime(2025, 9, 20, 16, 22, 1, 524, DateTimeKind.Local).AddTicks(3960));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Cards",
                keyColumn: "Id",
                keyValue: 1,
                column: "DateCreated",
                value: new DateTime(2025, 9, 16, 21, 22, 20, 767, DateTimeKind.Local).AddTicks(4162));

            migrationBuilder.UpdateData(
                table: "Cards",
                keyColumn: "Id",
                keyValue: 2,
                column: "DateCreated",
                value: new DateTime(2025, 9, 16, 21, 22, 20, 767, DateTimeKind.Local).AddTicks(4166));

            migrationBuilder.UpdateData(
                table: "Cards",
                keyColumn: "Id",
                keyValue: 3,
                column: "DateCreated",
                value: new DateTime(2025, 9, 16, 21, 22, 20, 767, DateTimeKind.Local).AddTicks(4169));
        }
    }
}
