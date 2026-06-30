using Xunit;
using SportMotionAnalysis.Core.Services;

namespace SportMotionAnalysis.UnitTests.Services;

public class KinematicsCalculatorTests
{
    private readonly KinematicsCalculator _calculator;

    public KinematicsCalculatorTests()
    {
        _calculator = new KinematicsCalculator();
    }

    [Fact]
    public void CalculateVelocity_NormalMovement_ReturnsCorrectVelocity()
    {
        // Arrange
        float prevAngle = 90f;
        float currAngle = 100f;
        double prevTime = 1.0;
        double currTime = 1.5; // dt = 0.5s

        // Act
        float velocity = _calculator.CalculateVelocity(prevAngle, currAngle, prevTime, currTime);

        // Assert: (100 - 90) / 0.5 = 20 degrees/sec
        Assert.Equal(20f, velocity);
    }

    [Fact]
    public void CalculateAcceleration_NormalMovement_ReturnsCorrectAcceleration()
    {
        // Arrange
        float prevVel = 10f;
        float currVel = 30f;
        double prevTime = 2.0;
        double currTime = 2.5; // dt = 0.5s

        // Act
        float accel = _calculator.CalculateAcceleration(prevVel, currVel, prevTime, currTime);

        // Assert: (30 - 10) / 0.5 = 40 degrees/sec^2
        Assert.Equal(40f, accel);
    }
}
