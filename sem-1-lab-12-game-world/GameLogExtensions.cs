using System.Text;
using GameReplay;

public static class GameLogExtensions
{
    public static void AppendGameEvent(this StringBuilder builder, int step, ReplayCell target, string result)
    {
        builder.Append("Ход ");
        builder.Append(step);
        builder.Append(" | (");
        builder.Append(target.X);
        builder.Append(", ");
        builder.Append(target.Y);
        builder.Append(") | ");
        builder.AppendLine(result);
    }
}
