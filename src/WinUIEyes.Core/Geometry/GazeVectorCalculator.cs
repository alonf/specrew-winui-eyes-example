using WinUIEyes.Core.Models;

namespace WinUIEyes.Core.Geometry;

public static class GazeVectorCalculator
{
    public static GazeOffset Calculate(PointInt windowTopLeft, SizeInt windowSize, PointerSnapshot pointer, double maxOffset)
    {
        var centerX = windowTopLeft.X + (windowSize.Width / 2d);
        var centerY = windowTopLeft.Y + (windowSize.Height / 2d);

        var deltaX = pointer.DesktopX - centerX;
        var deltaY = pointer.DesktopY - centerY;

        var magnitude = Math.Sqrt((deltaX * deltaX) + (deltaY * deltaY));
        if (magnitude < double.Epsilon)
        {
            return new GazeOffset(0d, 0d);
        }

        var unitX = deltaX / magnitude;
        var unitY = deltaY / magnitude;

        return new GazeOffset(unitX * maxOffset, unitY * maxOffset);
    }
}

public readonly record struct GazeOffset(double OffsetX, double OffsetY);
