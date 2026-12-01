namespace LedMatrix.Core.Animation;

/// <summary>Draws two ten-row gauges and their icons in the bottom half of a module.</summary>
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
