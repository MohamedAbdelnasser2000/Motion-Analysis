using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SportMotionAnalysis.Migrations
{
    /// <inheritdoc />
    public partial class Add_MotionData_Complete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CenterOfMassData",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SessionId = table.Column<int>(type: "int", nullable: false),
                    X = table.Column<float>(type: "real", nullable: false),
                    Y = table.Column<float>(type: "real", nullable: false),
                    Z = table.Column<float>(type: "real", nullable: false),
                    BodyMassKg = table.Column<float>(type: "real", nullable: false),
                    Timestamp = table.Column<float>(type: "real", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CenterOfMassData", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CenterOfMassData_Sessions_SessionId",
                        column: x => x.SessionId,
                        principalTable: "Sessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MovementPhases",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SessionId = table.Column<int>(type: "int", nullable: false),
                    PhaseName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PhaseNameAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    StartTime = table.Column<float>(type: "real", nullable: false),
                    EndTime = table.Column<float>(type: "real", nullable: false),
                    Duration = table.Column<float>(type: "real", nullable: false),
                    MaxAngle = table.Column<float>(type: "real", nullable: true),
                    MinAngle = table.Column<float>(type: "real", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovementPhases", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MovementPhases_Sessions_SessionId",
                        column: x => x.SessionId,
                        principalTable: "Sessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SymmetryResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SessionId = table.Column<int>(type: "int", nullable: false),
                    OverallScore = table.Column<float>(type: "real", nullable: false),
                    Rating = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    JointScoresJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DifferencesJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AlertsJson = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SymmetryResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SymmetryResults_Sessions_SessionId",
                        column: x => x.SessionId,
                        principalTable: "Sessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TrajectoryPoints",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SessionId = table.Column<int>(type: "int", nullable: false),
                    LandmarkId = table.Column<int>(type: "int", nullable: false),
                    X = table.Column<float>(type: "real", nullable: false),
                    Y = table.Column<float>(type: "real", nullable: false),
                    Z = table.Column<float>(type: "real", nullable: false),
                    Timestamp = table.Column<float>(type: "real", nullable: false),
                    Velocity = table.Column<float>(type: "real", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrajectoryPoints", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TrajectoryPoints_Sessions_SessionId",
                        column: x => x.SessionId,
                        principalTable: "Sessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CenterOfMassData_SessionId_Timestamp",
                table: "CenterOfMassData",
                columns: new[] { "SessionId", "Timestamp" });

            migrationBuilder.CreateIndex(
                name: "IX_MovementPhases_SessionId",
                table: "MovementPhases",
                column: "SessionId");

            migrationBuilder.CreateIndex(
                name: "IX_SymmetryResults_SessionId",
                table: "SymmetryResults",
                column: "SessionId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Trajectory_Session_Landmark_Time",
                table: "TrajectoryPoints",
                columns: new[] { "SessionId", "LandmarkId", "Timestamp" });

            migrationBuilder.CreateIndex(
                name: "IX_TrajectoryPoints_SessionId",
                table: "TrajectoryPoints",
                column: "SessionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CenterOfMassData");

            migrationBuilder.DropTable(
                name: "MovementPhases");

            migrationBuilder.DropTable(
                name: "SymmetryResults");

            migrationBuilder.DropTable(
                name: "TrajectoryPoints");
        }
    }
}
