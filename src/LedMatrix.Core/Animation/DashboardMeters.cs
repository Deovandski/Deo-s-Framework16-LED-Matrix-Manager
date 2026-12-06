namespace LedMatrix.Core.Animation;

/// <summary>
/// Volume (left) and battery (right) gauges with their icons: ten rows in the bottom half under other
/// content (<see cref="Draw"/>), or the full height above the icons on a module of their own
/// (<see cref="DrawFull"/>). Both move in 5% steps.
/// </summary>
internal readonly record struct DashboardMeters(int? Battery, int? Volume, bool Muted)
{
    private const byte Full = 255;
    private const byte Dim = 64;
    private const int BarBottom = Frame.Height - 7;

    public void Draw(Frame frame)
    {
        for (var y = SideContent.DashboardTopHeight; y < Frame.Height; y++)
        {
            for (var x = 0; x < Frame.Width; x++)
            {
                frame[x, y] = 0;
            }
        }

        var volumeBrightness = Muted || Volume is null ? Dim : Full;
        DrawBar(frame, 1, 2, Volume, volumeBrightness);
        DrawBar(frame, 7, 6, Battery, Full);

        DrawIcon(frame, 1, ["#.#", "#.#", ".#."], volumeBrightness);
        DrawIcon(frame, 6, [".#.", "###", "#.#", "#.#", "###"], Battery is null ? Dim : Full);
    }

    /// <summary>The Dashboard content type: two LEDs wide, 100% filling every row above the icons.</summary>
    public void DrawFull(Frame frame)
    {
        frame.Clear();
        var volumeBrightness = Muted || Volume is null ? Dim : Full;
        DrawTallBar(frame, 1, Volume, volumeBrightness);
        DrawTallBar(frame, 6, Battery, Full);

        DrawIcon(frame, 1, ["#.#", "#.#", ".#."], volumeBrightness);
        DrawIcon(frame, 6, [".#.", "###", "#.#", "#.#", "###"], Battery is null ? Dim : Full);
    }

    private static void DrawTallBar(Frame frame, int left, int? percent, byte brightness)
    {
        // 5% steps spread over the 28 rows from the top down to the bar's bottom (1.4 rows a step).
        var steps = Math.Clamp(percent.GetValueOrDefault(), 0, 100) / 5;
        var rows = (int)Math.Round(steps * (BarBottom + 1) / 20.0, MidpointRounding.AwayFromZero);
        for (var row = 0; row < rows; row++)
        {
            frame[left, BarBottom - row] = brightness;
            frame[left + 1, BarBottom - row] = brightness;
        }
    }

    private static void DrawBar(Frame frame, int outer, int inner, int? percent, byte brightness)
    {
        var steps = Math.Clamp(percent.GetValueOrDefault(), 0, 100) / 5;
        for (var row = 0; row < steps / 2; row++)
        {
            frame[outer, BarBottom - row] = brightness;
            frame[inner, BarBottom - row] = brightness;
        }

        if (steps % 2 == 1)
        {
            frame[inner, BarBottom - steps / 2] = brightness;
        }
    }

    private static void DrawIcon(Frame frame, int left, ReadOnlySpan<string> rows, byte brightness)
    {
        for (var row = 0; row < rows.Length; row++)
        {
            for (var column = 0; column < rows[row].Length; column++)
            {
                if (rows[row][column] == '#')
                {
                    frame[left + column, Frame.Height - rows.Length + row] = brightness;
                }
            }
        }
    }
}
