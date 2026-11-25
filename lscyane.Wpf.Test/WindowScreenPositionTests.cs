using System;
using lscyane.Wpf.Utils;
using Xunit;

namespace lscyane.Wpf.Test;

public class WindowScreenPositionTests
{
    [Theory]
    [InlineData(10, 10, 30, 0, 100, 10)]
    [InlineData(-10, -10, 10, 0, 100, 0)]
    [InlineData(95, 95, 115, 0, 100, 80)]
    [InlineData(-250, -250, -150, -200, 0, -200)]
    [InlineData(-150, -150, -50, -200, 0, -150)]
    [InlineData(25, 25, 125, 25, 125, 25)]
    [InlineData(-100, -100, 101, 0, 100, 0)]
    [InlineData(int.MinValue, int.MinValue, int.MaxValue, 0, 100, 0)]
    public void CalculateAxisPosition_ClampsWindowWithinArea(
        int position,
        int windowStart,
        int windowEnd,
        int areaStart,
        int areaEnd,
        int expected)
    {
        Assert.Equal(expected, WindowScreenPosition.CalculateAxisPosition(
            position, windowStart, windowEnd, areaStart, areaEnd));
    }
}
