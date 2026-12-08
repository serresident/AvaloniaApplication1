using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Avalonia;

namespace AvaloniaApplication1.Services.Piping
{
    /// <summary>
    /// Parses and formats pipe vertices without LINQ or intermediate point collections.
    /// Offsets are added to each coordinate during formatting.
    /// </summary>
    public static class PipePointsSerializer
    {
        public static List<Point> Parse(string? value)
        {
            var points = new List<Point>();
            if (string.IsNullOrEmpty(value)) return points;

            var span = value.AsSpan();
            int position = 0;
            while (position < span.Length)
            {
                while (position < span.Length && IsSeparator(span[position])) position++;
                if (position >= span.Length) break;

                int start = position;
                while (position < span.Length && !IsSeparator(span[position])) position++;
                var token = span.Slice(start, position - start);
                int comma = token.IndexOf(',');
                if (comma <= 0 || comma >= token.Length - 1) continue;

                if (double.TryParse(token.Slice(0, comma), NumberStyles.Float, CultureInfo.InvariantCulture, out double x) &&
                    double.TryParse(token.Slice(comma + 1), NumberStyles.Float, CultureInfo.InvariantCulture, out double y))
                {
                    points.Add(new Point(x, y));
                }
            }

            return points;
        }

        public static string Format(
            IEnumerable<Point> points,
            double offsetX = 0,
            double offsetY = 0,
            string separator = ";",
            string format = "0.##")
        {
            ArgumentNullException.ThrowIfNull(points);
            ArgumentNullException.ThrowIfNull(separator);
            ArgumentNullException.ThrowIfNull(format);

            var builder = new StringBuilder(64);
            foreach (var point in points)
            {
                if (builder.Length > 0) builder.Append(separator);
                builder.Append((point.X + offsetX).ToString(format, CultureInfo.InvariantCulture));
                builder.Append(',');
                builder.Append((point.Y + offsetY).ToString(format, CultureInfo.InvariantCulture));
            }
            return builder.ToString();
        }

        private static bool IsSeparator(char value) => value == ';' || char.IsWhiteSpace(value);
    }
}
