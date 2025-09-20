using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PF_LAB3_BSIT31A2_Ronan_Justine_Ga.Migrations.GreedDb
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cards",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Rarity = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Character = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CardNumber = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Effect = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cards", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Cards",
                columns: new[] { "Id", "CardNumber", "Character", "DateCreated", "Description", "Effect", "ImageUrl", "Name", "Rarity", "Type", "UserId" },
                values: new object[,]
                {
                    { 1, 1, "Gon Freecss", new DateTime(2025, 9, 16, 21, 22, 20, 767, DateTimeKind.Local).AddTicks(4162), "A healing spell that can cure any injury or illness.", "Completely restores HP and removes all status ailments", "/images/cards/angels-breath.jpg", "Angel's Breath", "SS", "Spell", null },
                    { 2, 2, "Killua Zoldyck", new DateTime(2025, 9, 16, 21, 22, 20, 767, DateTimeKind.Local).AddTicks(4166), "A legendary sword that can cut through any material.", "Ignores defense and deals true damage", "/images/cards/sword-of-truth.jpg", "Sword of Truth", "S", "Item", null },
                    { 3, 3, "Kurapika", new DateTime(2025, 9, 16, 21, 22, 20, 767, DateTimeKind.Local).AddTicks(4169), "Manipulates magnetic fields to attract or repel objects.", "Can move metal objects within a 10-meter radius", "/images/cards/magnetic-force.jpg", "Magnetic Force", "A", "Spell", null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Cards_CardNumber",
                table: "Cards",
                column: "CardNumber",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Cards");
        }
    }
}
