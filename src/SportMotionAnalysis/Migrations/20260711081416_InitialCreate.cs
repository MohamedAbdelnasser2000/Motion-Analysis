using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SportMotionAnalysis.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AppSettings",
                columns: table => new
                {
                    Key = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppSettings", x => x.Key);
                });

            migrationBuilder.CreateTable(
                name: "Calibrations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PixelsPerCm = table.Column<float>(type: "real", nullable: false),
                    ReferenceObjectCm = table.Column<float>(type: "real", nullable: false),
                    CameraIndex = table.Column<int>(type: "int", nullable: false),
                    LensDistortionCoeffs = table.Column<string>(type: "TEXT", nullable: true),
                    CameraMatrixJson = table.Column<string>(type: "TEXT", nullable: true),
                    HomographyMatrixJson = table.Column<string>(type: "TEXT", nullable: true),
                    IsPerspective = table.Column<bool>(type: "bit", nullable: false),
                    HasLensDistortion = table.Column<bool>(type: "bit", nullable: false),
                    ResolutionJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Calibrations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Role = table.Column<int>(type: "int", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ActivityLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Action = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Details = table.Column<string>(type: "TEXT", nullable: true),
                    IsSuccess = table.Column<bool>(type: "bit", nullable: false),
                    ErrorMessage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Timestamp = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivityLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ActivityLogs_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Athletes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Age = table.Column<int>(type: "int", nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: true),
                    Weight = table.Column<float>(type: "real", nullable: true),
                    Height = table.Column<float>(type: "real", nullable: true),
                    Sport = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PhotoPath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Athletes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Athletes_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReferenceMovements",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MovementName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SportType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AnglesJson = table.Column<string>(type: "TEXT", nullable: false),
                    IsCustom = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReferenceMovements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReferenceMovements_Users_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Sessions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AthleteId = table.Column<int>(type: "int", nullable: false),
                    MovementType = table.Column<int>(type: "int", nullable: false),
                    RecordedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    VideoPath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CalibrationId = table.Column<int>(type: "int", nullable: true),
                    Score = table.Column<float>(type: "real", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    DurationSeconds = table.Column<double>(type: "float", nullable: true),
                    TotalFrames = table.Column<int>(type: "int", nullable: true),
                    AverageFps = table.Column<float>(type: "real", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sessions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Sessions_Athletes_AthleteId",
                        column: x => x.AthleteId,
                        principalTable: "Athletes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Sessions_Calibrations_CalibrationId",
                        column: x => x.CalibrationId,
                        principalTable: "Calibrations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Sessions_Users_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "JointAngles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SessionId = table.Column<int>(type: "int", nullable: false),
                    FrameNumber = table.Column<int>(type: "int", nullable: false),
                    JointName = table.Column<int>(type: "int", nullable: false),
                    Angle = table.Column<float>(type: "real", nullable: false),
                    Deviation = table.Column<float>(type: "real", nullable: false),
                    Velocity = table.Column<float>(type: "real", nullable: false),
                    Acceleration = table.Column<float>(type: "real", nullable: false),
                    Timestamp = table.Column<double>(type: "float", nullable: false),
                    Confidence = table.Column<float>(type: "real", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JointAngles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JointAngles_Sessions_SessionId",
                        column: x => x.SessionId,
                        principalTable: "Sessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PoseFrames",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SessionId = table.Column<int>(type: "int", nullable: false),
                    FrameNumber = table.Column<int>(type: "int", nullable: false),
                    Timestamp = table.Column<double>(type: "float", nullable: false),
                    LandmarksJson = table.Column<string>(type: "TEXT", nullable: false),
                    PersonDetected = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PoseFrames", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PoseFrames_Sessions_SessionId",
                        column: x => x.SessionId,
                        principalTable: "Sessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AppSettings",
                columns: new[] { "Key", "Description", "UpdatedAt", "Value" },
                values: new object[,]
                {
                    { "AiServerUrl", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "http://127.0.0.1:8000" },
                    { "AlertSound", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "true" },
                    { "AlertThreshold", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "15" },
                    { "AutoBackup", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "true" },
                    { "BackupInterval", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "7" },
                    { "CameraIndex", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "0" },
                    { "CameraResolution", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "640x480" },
                    { "FirstRun", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "true" },
                    { "FrameSkip", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "1" },
                    { "Language", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "ar" },
                    { "ModelComplexity", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "1" },
                    { "Theme", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "light" }
                });

            migrationBuilder.InsertData(
                table: "ReferenceMovements",
                columns: new[] { "Id", "AnglesJson", "CreatedAt", "CreatedBy", "Description", "IsCustom", "MovementName", "SportType" },
                values: new object[,]
                {
                    { 1, "{\n  \"knee_left\":     {\"min\":160,\"max\":180,\"weight\":0.15},\n  \"knee_right\":    {\"min\":160,\"max\":180,\"weight\":0.15},\n  \"hip_left\":      {\"min\":170,\"max\":185,\"weight\":0.10},\n  \"hip_right\":     {\"min\":170,\"max\":185,\"weight\":0.10},\n  \"shoulder_left\": {\"min\":160,\"max\":180,\"weight\":0.10},\n  \"shoulder_right\":{\"min\":160,\"max\":180,\"weight\":0.10},\n  \"elbow_left\":    {\"min\":160,\"max\":180,\"weight\":0.10},\n  \"elbow_right\":   {\"min\":160,\"max\":180,\"weight\":0.10},\n  \"ankle_left\":    {\"min\":85,\"max\":100,\"weight\":0.05},\n  \"ankle_right\":   {\"min\":85,\"max\":100,\"weight\":0.05}\n}", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "الوقوف في وضع طبيعي — النموذج الأساسي", false, "الوقوف الطبيعي", "عام" },
                    { 2, "{\n  \"knee_left\":     {\"min\":85,\"max\":100,\"weight\":0.20},\n  \"knee_right\":    {\"min\":85,\"max\":100,\"weight\":0.20},\n  \"hip_left\":      {\"min\":85,\"max\":110,\"weight\":0.15},\n  \"hip_right\":     {\"min\":85,\"max\":110,\"weight\":0.15},\n  \"shoulder_left\": {\"min\":160,\"max\":180,\"weight\":0.05},\n  \"shoulder_right\":{\"min\":160,\"max\":180,\"weight\":0.05},\n  \"elbow_left\":    {\"min\":140,\"max\":170,\"weight\":0.05},\n  \"elbow_right\":   {\"min\":140,\"max\":170,\"weight\":0.05},\n  \"ankle_left\":    {\"min\":70,\"max\":90,\"weight\":0.05},\n  \"ankle_right\":   {\"min\":70,\"max\":90,\"weight\":0.05}\n}", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "حركة القرفصاء — تمرين أساسي", false, "القرفصاء", "عام" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[] { 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "admin@sportmotion.local", "مدير النظام", true, "$2a$11$SEED_PLACEHOLDER_CHANGE_ON_FIRST_RUN", 0, "admin" });

            migrationBuilder.CreateIndex(
                name: "IX_ActivityLogs_Timestamp",
                table: "ActivityLogs",
                column: "Timestamp");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityLogs_UserId",
                table: "ActivityLogs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Athletes_UserId",
                table: "Athletes",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_JointAngles_SessionId_FrameNumber_JointName",
                table: "JointAngles",
                columns: new[] { "SessionId", "FrameNumber", "JointName" });

            migrationBuilder.CreateIndex(
                name: "IX_PoseFrames_SessionId_FrameNumber",
                table: "PoseFrames",
                columns: new[] { "SessionId", "FrameNumber" });

            migrationBuilder.CreateIndex(
                name: "IX_ReferenceMovements_CreatedBy",
                table: "ReferenceMovements",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Sessions_AthleteId",
                table: "Sessions",
                column: "AthleteId");

            migrationBuilder.CreateIndex(
                name: "IX_Sessions_CalibrationId",
                table: "Sessions",
                column: "CalibrationId");

            migrationBuilder.CreateIndex(
                name: "IX_Sessions_CreatedBy",
                table: "Sessions",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ActivityLogs");

            migrationBuilder.DropTable(
                name: "AppSettings");

            migrationBuilder.DropTable(
                name: "JointAngles");

            migrationBuilder.DropTable(
                name: "PoseFrames");

            migrationBuilder.DropTable(
                name: "ReferenceMovements");

            migrationBuilder.DropTable(
                name: "Sessions");

            migrationBuilder.DropTable(
                name: "Athletes");

            migrationBuilder.DropTable(
                name: "Calibrations");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
