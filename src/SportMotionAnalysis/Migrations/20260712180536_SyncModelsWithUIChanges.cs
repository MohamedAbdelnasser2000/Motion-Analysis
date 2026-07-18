using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SportMotionAnalysis.Migrations
{
    /// <inheritdoc />
    public partial class SyncModelsWithUIChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SessionId1",
                table: "SymmetryResults",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SessionId1",
                table: "MovementPhases",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SessionId1",
                table: "CenterOfMassData",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SymmetryResults_SessionId1",
                table: "SymmetryResults",
                column: "SessionId1",
                unique: true,
                filter: "[SessionId1] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_MovementPhases_SessionId1",
                table: "MovementPhases",
                column: "SessionId1");

            migrationBuilder.CreateIndex(
                name: "IX_CenterOfMassData_SessionId1",
                table: "CenterOfMassData",
                column: "SessionId1");

            migrationBuilder.AddForeignKey(
                name: "FK_CenterOfMassData_Sessions_SessionId1",
                table: "CenterOfMassData",
                column: "SessionId1",
                principalTable: "Sessions",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MovementPhases_Sessions_SessionId1",
                table: "MovementPhases",
                column: "SessionId1",
                principalTable: "Sessions",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SymmetryResults_Sessions_SessionId1",
                table: "SymmetryResults",
                column: "SessionId1",
                principalTable: "Sessions",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CenterOfMassData_Sessions_SessionId1",
                table: "CenterOfMassData");

            migrationBuilder.DropForeignKey(
                name: "FK_MovementPhases_Sessions_SessionId1",
                table: "MovementPhases");

            migrationBuilder.DropForeignKey(
                name: "FK_SymmetryResults_Sessions_SessionId1",
                table: "SymmetryResults");

            migrationBuilder.DropIndex(
                name: "IX_SymmetryResults_SessionId1",
                table: "SymmetryResults");

            migrationBuilder.DropIndex(
                name: "IX_MovementPhases_SessionId1",
                table: "MovementPhases");

            migrationBuilder.DropIndex(
                name: "IX_CenterOfMassData_SessionId1",
                table: "CenterOfMassData");

            migrationBuilder.DropColumn(
                name: "SessionId1",
                table: "SymmetryResults");

            migrationBuilder.DropColumn(
                name: "SessionId1",
                table: "MovementPhases");

            migrationBuilder.DropColumn(
                name: "SessionId1",
                table: "CenterOfMassData");
        }
    }
}
