using Microsoft.EntityFrameworkCore;
using SportMotionAnalysis.Core.Models;
using SportMotionAnalysis.Core.Enums;

namespace SportMotionAnalysis.Data;

/// <summary>
/// EF Core DbContext — SQL Server LocalDB Database Context
/// يشمل: 9 Entities + Fluent API + Seed Data
/// </summary>
public class AppDbContext : DbContext
{
    // ==================== DbSets ====================
    public DbSet<User>              Users              { get; set; }
    public DbSet<Athlete>           Athletes           { get; set; }
    public DbSet<Session>           Sessions           { get; set; }
    public DbSet<PoseFrame>         PoseFrames         { get; set; }
    public DbSet<JointAngle>        JointAngles        { get; set; }
    public DbSet<Calibration>       Calibrations       { get; set; }
    public DbSet<ReferenceMovement> ReferenceMovements { get; set; }
    public DbSet<AppSetting>        AppSettings        { get; set; }
    public DbSet<ActivityLog>       ActivityLogs       { get; set; }
    public DbSet<TrajectoryPoint>   TrajectoryPoints   { get; set; }
    public DbSet<MovementPhase>     MovementPhases     { get; set; }
    public DbSet<SymmetryResult>    SymmetryResults    { get; set; }
    public DbSet<CenterOfMassData>  CenterOfMassData   { get; set; }

    // ==================== Constructor ====================
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Parameterless constructor for migrations
    public AppDbContext()
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            // Using LocalDB for SQL Server as a default development database
            var connectionString = @"Server=(localdb)\mssqllocaldb;Database=SportMotionDb;Trusted_Connection=True;MultipleActiveResultSets=true;";
            optionsBuilder.UseSqlServer(connectionString)
                          .ConfigureWarnings(w => w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
        }
    }

    // ==================== Fluent API ====================
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ----- User -----
        modelBuilder.Entity<User>(e =>
        {
            e.HasKey(u => u.Id);
            e.HasIndex(u => u.Username).IsUnique();
            e.Property(u => u.Username).HasMaxLength(50).IsRequired();
            e.Property(u => u.PasswordHash).HasMaxLength(200).IsRequired();
            e.Property(u => u.FullName).HasMaxLength(100).IsRequired();
            e.Property(u => u.Email).HasMaxLength(150);
            e.Property(u => u.Role).HasConversion<int>();
        });

        // ----- Athlete -----
        modelBuilder.Entity<Athlete>(e =>
        {
            e.HasKey(a => a.Id);
            e.Property(a => a.Name).HasMaxLength(100).IsRequired();
            e.Property(a => a.Gender).HasMaxLength(1);
            e.Property(a => a.Sport).HasMaxLength(100);
            e.HasOne(a => a.User)
             .WithMany(u => u.Athletes)
             .HasForeignKey(a => a.UserId)
             .OnDelete(DeleteBehavior.Cascade);
            // Soft Delete filter
            e.HasQueryFilter(a => !a.IsDeleted);
        });

        // ----- Session -----
        modelBuilder.Entity<Session>(e =>
        {
            e.HasKey(s => s.Id);
            e.Property(s => s.MovementType).HasConversion<int>();
            e.HasOne(s => s.Athlete)
             .WithMany(a => a.Sessions)
             .HasForeignKey(s => s.AthleteId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(s => s.Calibration)
             .WithMany(c => c.Sessions)
             .HasForeignKey(s => s.CalibrationId)
             .OnDelete(DeleteBehavior.SetNull);
            e.HasOne(s => s.Creator)
             .WithMany()
             .HasForeignKey(s => s.CreatedBy)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ----- PoseFrame -----
        modelBuilder.Entity<PoseFrame>(e =>
        {
            e.HasKey(p => p.Id);
            e.HasIndex(p => new { p.SessionId, p.FrameNumber });
            e.Property(p => p.LandmarksJson).HasColumnType("TEXT");
            e.HasOne(p => p.Session)
             .WithMany(s => s.PoseFrames)
             .HasForeignKey(p => p.SessionId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // ----- JointAngle -----
        modelBuilder.Entity<JointAngle>(e =>
        {
            e.HasKey(j => j.Id);
            e.HasIndex(j => new { j.SessionId, j.FrameNumber, j.JointName });
            e.Property(j => j.JointName).HasConversion<int>();
            e.HasOne(j => j.Session)
             .WithMany(s => s.JointAngles)
             .HasForeignKey(j => j.SessionId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // ----- Calibration -----
        modelBuilder.Entity<Calibration>(e =>
        {
            e.HasKey(c => c.Id);
            e.Property(c => c.Name).HasMaxLength(100).IsRequired();
            e.Property(c => c.LensDistortionCoeffs).HasColumnType("TEXT");
            e.Property(c => c.CameraMatrixJson).HasColumnType("TEXT");
            e.Property(c => c.HomographyMatrixJson).HasColumnType("TEXT");
        });

        // ----- ReferenceMovement -----
        modelBuilder.Entity<ReferenceMovement>(e =>
        {
            e.HasKey(r => r.Id);
            e.Property(r => r.MovementName).HasMaxLength(100).IsRequired();
            e.Property(r => r.SportType).HasMaxLength(100).IsRequired();
            e.Property(r => r.AnglesJson).HasColumnType("TEXT");
            e.HasOne(r => r.Creator)
             .WithMany()
             .HasForeignKey(r => r.CreatedBy)
             .OnDelete(DeleteBehavior.SetNull);
        });

        // ----- AppSetting -----
        modelBuilder.Entity<AppSetting>(e =>
        {
            e.HasKey(a => a.Key);
            e.Property(a => a.Key).HasMaxLength(100);
            e.Property(a => a.Value).HasMaxLength(1000);
            e.Property(a => a.Description).HasMaxLength(500);
        });

        // ----- ActivityLog -----
        modelBuilder.Entity<ActivityLog>(e =>
        {
            e.HasKey(a => a.Id);
            e.HasIndex(a => a.Timestamp);
            e.Property(a => a.Action).HasMaxLength(100).IsRequired();
            e.Property(a => a.Details).HasColumnType("TEXT");
            e.HasOne(a => a.User)
             .WithMany(u => u.ActivityLogs)
             .HasForeignKey(a => a.UserId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // ----- TrajectoryPoint -----
        modelBuilder.Entity<TrajectoryPoint>(e =>
        {
            e.HasKey(t => t.Id);
            e.HasIndex(t => new { t.SessionId, t.LandmarkId, t.Timestamp })
             .HasDatabaseName("IX_Trajectory_Session_Landmark_Time");
            e.HasIndex(t => t.SessionId);
            e.HasOne(t => t.Session).WithMany().HasForeignKey(t => t.SessionId).OnDelete(DeleteBehavior.Cascade);
        });
        
        // ----- MovementPhase -----
        modelBuilder.Entity<MovementPhase>(e =>
        {
            e.HasKey(p => p.Id);
            e.HasIndex(p => p.SessionId);
            e.Property(p => p.PhaseName).HasMaxLength(50);
            e.Property(p => p.PhaseNameAr).HasMaxLength(50);
            e.HasOne(p => p.Session).WithMany().HasForeignKey(p => p.SessionId).OnDelete(DeleteBehavior.Cascade);
        });
        
        // ----- SymmetryResult -----
        modelBuilder.Entity<SymmetryResult>(e =>
        {
            e.HasKey(s => s.Id);
            e.HasIndex(s => s.SessionId).IsUnique(); // نتيجة واحدة لكل جلسة
            e.Property(s => s.Rating).HasMaxLength(100);
            e.HasOne(s => s.Session).WithOne().HasForeignKey<SymmetryResult>(s => s.SessionId).OnDelete(DeleteBehavior.Cascade);
        });
        
        // ----- CenterOfMassData -----
        modelBuilder.Entity<CenterOfMassData>(e =>
        {
            e.HasKey(c => c.Id);
            e.HasIndex(c => new { c.SessionId, c.Timestamp });
            e.HasOne(c => c.Session).WithMany().HasForeignKey(c => c.SessionId).OnDelete(DeleteBehavior.Cascade);
        });

        // ==================== Seed Data ====================
        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        // Admin User (seed password uses a placeholder hash on first migration)
        modelBuilder.Entity<User>().HasData(new User
        {
            Id           = 1,
            Username     = "admin",
            PasswordHash = "$2a$11$SEED_PLACEHOLDER_CHANGE_ON_FIRST_RUN",
            Role         = UserRole.Admin,
            FullName     = "مدير النظام",
            Email        = "admin@sportmotion.local",
            IsActive     = true,
            CreatedAt    = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        });

        // Default App Settings
        var settings = new List<AppSetting>
        {
            new() { Key = AppSetting.Keys.Language,         Value = "ar",                         UpdatedAt = new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
            new() { Key = AppSetting.Keys.CameraIndex,      Value = "0",                          UpdatedAt = new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
            new() { Key = AppSetting.Keys.CameraResolution, Value = "640x480",                    UpdatedAt = new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
            new() { Key = AppSetting.Keys.AiServerUrl,      Value = "http://127.0.0.1:8000",      UpdatedAt = new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
            new() { Key = AppSetting.Keys.ModelComplexity,  Value = "1",                          UpdatedAt = new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
            new() { Key = AppSetting.Keys.FrameSkip,        Value = "1",                          UpdatedAt = new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
            new() { Key = AppSetting.Keys.AlertSound,       Value = "true",                       UpdatedAt = new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
            new() { Key = AppSetting.Keys.AlertThreshold,   Value = "15",                         UpdatedAt = new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
            new() { Key = AppSetting.Keys.AutoBackup,       Value = "true",                       UpdatedAt = new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
            new() { Key = AppSetting.Keys.BackupInterval,   Value = "7",                          UpdatedAt = new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
            new() { Key = AppSetting.Keys.Theme,            Value = "light",                      UpdatedAt = new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
            new() { Key = AppSetting.Keys.FirstRun,         Value = "true",                       UpdatedAt = new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
        };
        modelBuilder.Entity<AppSetting>().HasData(settings);

        // Default Reference Movements
        modelBuilder.Entity<ReferenceMovement>().HasData(
            new ReferenceMovement
            {
                Id           = 1,
                MovementName = "الوقوف الطبيعي",
                SportType    = "عام",
                Description  = "الوقوف في وضع طبيعي — النموذج الأساسي",
                IsCustom     = false,
                CreatedAt    = new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc),
                AnglesJson   = """
                {
                  "knee_left":     {"min":160,"max":180,"weight":0.15},
                  "knee_right":    {"min":160,"max":180,"weight":0.15},
                  "hip_left":      {"min":170,"max":185,"weight":0.10},
                  "hip_right":     {"min":170,"max":185,"weight":0.10},
                  "shoulder_left": {"min":160,"max":180,"weight":0.10},
                  "shoulder_right":{"min":160,"max":180,"weight":0.10},
                  "elbow_left":    {"min":160,"max":180,"weight":0.10},
                  "elbow_right":   {"min":160,"max":180,"weight":0.10},
                  "ankle_left":    {"min":85,"max":100,"weight":0.05},
                  "ankle_right":   {"min":85,"max":100,"weight":0.05}
                }
                """
            },
            new ReferenceMovement
            {
                Id           = 2,
                MovementName = "القرفصاء",
                SportType    = "عام",
                Description  = "حركة القرفصاء — تمرين أساسي",
                IsCustom     = false,
                CreatedAt    = new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc),
                AnglesJson   = """
                {
                  "knee_left":     {"min":85,"max":100,"weight":0.20},
                  "knee_right":    {"min":85,"max":100,"weight":0.20},
                  "hip_left":      {"min":85,"max":110,"weight":0.15},
                  "hip_right":     {"min":85,"max":110,"weight":0.15},
                  "shoulder_left": {"min":160,"max":180,"weight":0.05},
                  "shoulder_right":{"min":160,"max":180,"weight":0.05},
                  "elbow_left":    {"min":140,"max":170,"weight":0.05},
                  "elbow_right":   {"min":140,"max":170,"weight":0.05},
                  "ankle_left":    {"min":70,"max":90,"weight":0.05},
                  "ankle_right":   {"min":70,"max":90,"weight":0.05}
                }
                """
            }
        );
    }
}
