using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Heroes.Database.Migrations
{
    /// <inheritdoc />
    public partial class RenameHeroeIdToHeroId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_hero_power_heroes_heroe_id",
                table: "hero_power");

            migrationBuilder.RenameColumn(
                name: "heroe_id",
                table: "hero_power",
                newName: "hero_id");

            migrationBuilder.AddForeignKey(
                name: "FK_hero_power_heroes_hero_id",
                table: "hero_power",
                column: "hero_id",
                principalTable: "heroes",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_hero_power_heroes_hero_id",
                table: "hero_power");

            migrationBuilder.RenameColumn(
                name: "hero_id",
                table: "hero_power",
                newName: "heroe_id");

            migrationBuilder.AddForeignKey(
                name: "FK_hero_power_heroes_heroe_id",
                table: "hero_power",
                column: "heroe_id",
                principalTable: "heroes",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
