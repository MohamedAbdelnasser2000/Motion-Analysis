using Xunit;
using SportMotionAnalysis.Core.Services;

namespace SportMotionAnalysis.UnitTests.Services;

public class AngleCalculatorTests
{
    private readonly AngleCalculator _calculator;

    public AngleCalculatorTests()
    {
        _calculator = new AngleCalculator();
    }

    [Fact]
    public void CalculateAngle2D_RightAngle_Returns90()
    {
        // Arrange
        // A(0, 1), B(0, 0), C(1, 0)
        float ax = 0, ay = 1;
        float bx = 0, by = 0;
        float cx = 1, cy = 0;

        // Act
        float angle = _calculator.CalculateAngle2D(ax, ay, bx, by, cx, cy);

        // Assert
        Assert.Equal(90f, angle);
    }

    [Fact]
    public void CalculateAngle2D_StraightLine_Returns180()
    {
        // Arrange
        // A(-1, 0), B(0, 0), C(1, 0)
        float ax = -1, ay = 0;
        float bx = 0, by = 0;
        float cx = 1, cy = 0;

        // Act
        float angle = _calculator.CalculateAngle2D(ax, ay, bx, by, cx, cy);

        // Assert
        Assert.Equal(180f, angle);
    }
}
