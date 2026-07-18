using Microsoft.EntityFrameworkCore;
using SportMotionAnalysis.Core.Models;
using SportMotionAnalysis.Data;

namespace SportMotionAnalysis.Data.Repositories;

// ==================== AthleteRepository ====================
public class AthleteRepository : Repository<Athlete>
{
    public AthleteRepository(AppDbContext db) : base(db) { }

    /// <summary>بحث بالاسم (جزئي)</summary>
    public async Task<List<Athlete>> SearchByNameAsync(string name)
        => await _set
            .Where(a => a.Name.Contains(name))
            .OrderBy(a => a.Name)
            .ToListAsync();

    /// <summary>جلب رياضيي مستخدم معين مع عدد الجلسات</summary>
    public async Task<List<Athlete>> GetWithSessionCountAsync(int userId)
        => await _set
            .Include(a => a.Sessions)
            .Where(a => a.UserId == userId)
            .OrderBy(a => a.Name)
            .ToListAsync();

    /// <summary>جلب رياضي مع آخر 5 جلسات له</summary>
    public async Task<Athlete?> GetWithRecentSessionsAsync(int athleteId)
        => await _set
            .Include(a => a.Sessions
                .OrderByDescending(s => s.RecordedAt)
                .Take(5))
            .FirstOrDefaultAsync(a => a.Id == athleteId);
}

// ==================== SessionRepository ====================
public class SessionRepository : Repository<Session>
{
    public SessionRepository(AppDbContext db) : base(db) { }

    /// <summary>جلب جلسات رياضي معين مرتبة بالتاريخ</summary>
    public async Task<List<Session>> GetByAthleteAsync(int athleteId, int limit = 50)
        => await _set
            .Where(s => s.AthleteId == athleteId)
            .OrderByDescending(s => s.RecordedAt)
            .Take(limit)
            .Include(s => s.Calibration)
            .ToListAsync();

    /// <summary>جلب جلسة كاملة مع زوايا المفاصل</summary>
    public async Task<Session?> GetFullSessionAsync(int sessionId)
        => await _set
            .Include(s => s.Athlete)
            .Include(s => s.JointAngles.OrderBy(j => j.FrameNumber))
            .Include(s => s.PoseFrames.OrderBy(p => p.FrameNumber))
            .Include(s => s.MovementPhases.OrderBy(p => p.StartTime))
            .Include(s => s.SymmetryResult)
            .Include(s => s.CenterOfMassData.OrderBy(c => c.Timestamp))
            .Include(s => s.Calibration)
            .Include(s => s.Creator)
            .FirstOrDefaultAsync(s => s.Id == sessionId);

    /// <summary>إحصائيات: متوسط الدرجة لرياضي معين</summary>
    public async Task<float?> GetAverageScoreAsync(int athleteId)
        => await _set
            .Where(s => s.AthleteId == athleteId && s.Score.HasValue)
            .AverageAsync(s => (float?)s.Score);

    /// <summary>جلسات حديثة عبر الجميع</summary>
    public async Task<List<Session>> GetRecentAsync(int count = 10)
        => await _set
            .OrderByDescending(s => s.RecordedAt)
            .Take(count)
            .Include(s => s.Athlete)
            .ToListAsync();
}

// ==================== JointAngleRepository ====================
public class JointAngleRepository : Repository<JointAngle>
{
    public JointAngleRepository(AppDbContext db) : base(db) { }

    /// <summary>جلب كل زوايا جلسة معينة (لـ Export)</summary>
    public async Task<List<JointAngle>> GetBySessionAsync(int sessionId)
        => await _set
            .Where(j => j.SessionId == sessionId)
            .OrderBy(j => j.FrameNumber).ThenBy(j => j.JointName)
            .ToListAsync();

    /// <summary>حفظ مجموعة زوايا دفعة واحدة (Bulk Insert)</summary>
    public async Task BulkInsertAsync(IEnumerable<JointAngle> angles)
    {
        await _set.AddRangeAsync(angles);
        await _db.SaveChangesAsync();
    }
}

// ==================== UserRepository ====================
public class UserRepository : Repository<User>
{
    public UserRepository(AppDbContext db) : base(db) { }

    public async Task<User?> GetByUsernameAsync(string username)
        => await _set.FirstOrDefaultAsync(u =>
            u.Username == username && u.IsActive);
}

// ==================== CalibrationRepository ====================
public class CalibrationRepository : Repository<Calibration>
{
    public CalibrationRepository(AppDbContext db) : base(db) { }

    public async Task<List<Calibration>> GetAllOrderedAsync()
        => await _set
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();
}

// ==================== AppSettingRepository ====================
public class AppSettingRepository : Repository<AppSetting>
{
    public AppSettingRepository(AppDbContext db) : base(db) { }

    public async Task<string?> GetValueAsync(string key)
    {
        var setting = await _set.FindAsync(key);
        return setting?.Value;
    }

    public async Task SetValueAsync(string key, string value)
    {
        var setting = await _set.FindAsync(key);
        if (setting == null)
        {
            await _set.AddAsync(new AppSetting { Key = key, Value = value });
        }
        else
        {
            setting.Value     = value;
            setting.UpdatedAt = DateTime.UtcNow;
        }
        await _db.SaveChangesAsync();
    }
}
