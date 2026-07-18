using System.Numerics;
using SportMotionAnalysis.Core.Services;
using SportMotionAnalysis.Core.Interfaces;

namespace SportMotionAnalysis.Tests;

public class KinematicsCalculatorTests
{
    private readonly KinematicsCalculator _calculator;

    public KinematicsCalculatorTests()
    {
        _calculator = new KinematicsCalculator();
    }

    [Fact]
    public void CalculateVelocity_ValidInput_ReturnsCorrectVelocity()
    {
        // Arrange
        float prevAngle = 30f;
        float currentAngle = 60f;
        double prevTime = 0.0;
        double currentTime = 0.5; // 0.5 seconds elapsed

        // Act
        float velocity = _calculator.CalculateVelocity(prevAngle, currentAngle, prevTime, currentTime);

        // Assert
        Assert.Equal(60f, velocity); // (60 - 30) / 0.5 = 60 degrees/second
    }

    [Fact]
    public void CalculateVelocity_ZeroTimeDifference_ReturnsZero()
    {
        // Act
        float velocity = _calculator.CalculateVelocity(30f, 60f, 1.0, 1.0);

        // Assert
        Assert.Equal(0f, velocity);
    }

    [Fact]
    public void CalculateLinearVelocity_ValidPoints_ReturnsCorrectVelocity()
    {
        // Arrange
        var prevPoint = new Vector2(0, 0);
        var currentPoint = new Vector2(3, 4); // Distance is 5
        double prevTime = 1.0;
        double currentTime = 2.0;

        // Act
        float linearVelocity = _calculator.CalculateLinearVelocity(prevPoint, currentPoint, prevTime, currentTime);

        // Assert
        Assert.Equal(5f, linearVelocity); // 5 units / 1 second = 5
    }

    [Fact]
    public void CalculateCenterOfMass_NullLandmarks_ReturnsNull()
    {
        // Act
        var com = _calculator.CalculateCenterOfMass(null!);

        // Assert
        Assert.Null(com);
    }

    [Fact]
    public void CalculateCenterOfMass_InsufficientLandmarks_ReturnsNull()
    {
        // Arrange
        var landmarks = new List<PoseLandmark> { new PoseLandmark(11, 0, 0, 0, 1) }; // Only 1 landmark

        // Act
        var com = _calculator.CalculateCenterOfMass(landmarks);

        // Assert
        Assert.Null(com);
    }
}
