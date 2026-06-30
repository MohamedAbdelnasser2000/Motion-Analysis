using Xunit;
using SportMotionAnalysis.Core.Enums;
using SportMotionAnalysis.Core.Services;
using SportMotionAnalysis.Core.Models;
using System.Collections.Generic;

namespace SportMotionAnalysis.UnitTests.Services;

public class ComparisonServiceTests
{
    private readonly ComparisonService _service;

    public ComparisonServiceTests()
    {
        _service = new ComparisonService();
    }

    [Fact]
    public void Compare_IdealAngles_ReturnsHighOverallScore()
    {
        // Arrange
        var actualAngles = new Dictionary<JointName, float>
        {
            { JointName.KneeLeft, 100f }, // Ideal is between 90 and 110 based on mock logic
            { JointName.KneeRight, 100f }
        };
        var reference = new ReferenceMovement(); // mock reference

        // Act
        var result = _service.Compare(actualAngles, reference);

        // Assert
        Assert.Equal(100f, result.OverallScore);
        Assert.Empty(result.RecommendationsAr); // No recommendations if perfect
    }

    [Fact]
    public void Compare_DeviatedAngles_ReturnsLowerScoreAndRecommendations()
    {
        // Arrange
        var actualAngles = new Dictionary<JointName, float>
        {
            { JointName.KneeLeft, 70f } // 20 degrees deviation from 90 (min ideal)
        };
        var reference = new ReferenceMovement();

        // Act
        var result = _service.Compare(actualAngles, reference);

        // Assert
        Assert.True(result.OverallScore < 100f);
        Assert.NotEmpty(result.RecommendationsAr);
        Assert.Contains(result.RecommendationsAr, r => r.Contains("الركبة اليسرى"));
    }
}
