using System.Collections.Generic;
using System.Linq;
using SportMotionAnalysis.Core.Models;
using SportMotionAnalysis.Core.Interfaces;

namespace SportMotionAnalysis.Core.Services;

/// <summary>
/// خدمة تحليل مراحل الحركة
/// </summary>
public class PhaseAnalysisService
{
    public List<MovementPhase> ConvertFromDto(List<PhaseDto> dtos, int sessionId)
    {
        if (dtos == null) return new List<MovementPhase>();
        
        return dtos.Select(dto => new MovementPhase
        {
            SessionId = sessionId,
            PhaseName = dto.Name,
            PhaseNameAr = dto.NameAr,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            Duration = dto.Duration,
            Description = dto.Description
        }).ToList();
    }

    /// <summary>
    /// يحسب اجمالي وقت الرحلة (Flight Time) للقفز
    /// </summary>
    public float CalculateFlightTime(List<MovementPhase> phases)
    {
        var takeoff = phases.FirstOrDefault(p => p.PhaseName == "takeoff");
        var landing = phases.FirstOrDefault(p => p.PhaseName == "landing");
        
        if (takeoff != null && landing != null)
        {
            return landing.EndTime - takeoff.StartTime;
        }
        return 0f;
    }
}
