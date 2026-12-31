using System;
using System.Collections.Generic;
using System.Drawing;

namespace Edos.Layout
{
    public enum PlacementMode
    {
        Nearest,
        Snap,
        Compact
    }

    /// <summary>Integer geometry only. Coordinates are relative to the virtual desktop.</summary>
    public static class SlotSearch
    {
        public static bool TryFind(Rectangle bounds, Size size, IEnumerable<Rectangle> obstacles,
            Point target, int gap, out Rectangle result,
            PlacementMode mode = PlacementMode.Nearest, int pitch = 0, bool allowSwap = false)
        {
            Validate(bounds, nameof(bounds));
            if (size.Width <= 0 || size.Height <= 0) throw new ArgumentOutOfRangeException(nameof(size));
            if (gap < 0) throw new ArgumentOutOfRangeException(nameof(gap));
            if (pitch < 0) throw new ArgumentOutOfRangeException(nameof(pitch));
            if (mode != PlacementMode.Nearest && mode != PlacementMode.Snap && mode != PlacementMode.Compact)
                throw new ArgumentOutOfRangeException(nameof(mode));
            if (obstacles == null) throw new ArgumentNullException(nameof(obstacles));

            result = Rectangle.Empty;
            if (size.Width > bounds.Width || size.Height > bounds.Height) return false;
            int xmax = bounds.Right - size.Width, ymax = bounds.Bottom - size.Height;
            var xs = new SortedSet<int> { bounds.X, xmax };
            var ys = new SortedSet<int> { bounds.Y, ymax };
            if (mode == PlacementMode.Nearest)
            {
                xs.Add(Math.Min(xmax, Math.Max(bounds.X, target.X)));
                ys.Add(Math.Min(ymax, Math.Max(bounds.Y, target.Y)));
            }
            else if (mode == PlacementMode.Snap && pitch > 0)
            {
                GridNear(xs, bounds.X, xmax, target.X, pitch);
                GridNear(ys, bounds.Y, ymax, target.Y, pitch);
            }

            var blocks = new List<Rectangle>();
            foreach (var box in obstacles)
            {
                Validate(box, nameof(obstacles));
                if (!Conflicts(bounds, box, gap)) continue;
                blocks.Add(box);
                Edges(xs, bounds.X, xmax, box.X, box.Right, size.Width, gap);
                Edges(ys, bounds.Y, ymax, box.Y, box.Bottom, size.Height, gap);
            }

            // A nearest legal origin lies at the target, a boundary, or the edge
            // of an expanded obstacle. No scan of individual screen pixels.
            decimal best = decimal.MaxValue;
            foreach (int x in xs)
            foreach (int y in ys)
            {
                decimal dx = (decimal)x - target.X, dy = (decimal)y - target.Y;
                decimal distance = dx * dx + dy * dy;
                if (mode != PlacementMode.Compact && distance >= best) continue;
                var proposed = new Rectangle(x, y, size.Width, size.Height);
                bool clear = true, swapped = false;
                foreach (var box in blocks)
                {
                    if (!Conflicts(proposed, box, gap)) continue;
                    if (allowSwap && !swapped && proposed == box) swapped = true;
                    else { clear = false; break; }
                }
                if (!clear) continue;
                result = proposed;
                best = distance;
                if (distance == 0 || mode == PlacementMode.Compact) return true;
            }
            return best != decimal.MaxValue;
        }

        internal static void Validate(Rectangle box, string param)
        {
            if (box.Width <= 0 || box.Height <= 0 ||
                (long)box.X + box.Width > int.MaxValue || (long)box.Y + box.Height > int.MaxValue)
                throw new ArgumentOutOfRangeException(param, "Use a positive rectangle with representable edges.");
        }

        internal static bool Conflicts(Rectangle a, Rectangle b, int gap) =>
            (long)a.Left < (long)b.Right + gap && (long)b.Left < (long)a.Right + gap &&
            (long)a.Top < (long)b.Bottom + gap && (long)b.Top < (long)a.Bottom + gap;

        private static void GridNear(SortedSet<int> points, int start, int end, int target, int pitch)
        {
            long offset = (long)Math.Min(end, Math.Max(start, target)) - start;
            long a = start + (offset / pitch) * pitch;
            points.Add((int)a);
            if (a + pitch <= end) points.Add((int)(a + pitch));
        }

        private static void Edges(SortedSet<int> points, int min, int max,
            int left, int right, int extent, int gap)
        {
            long before = (long)left - gap - extent, after = (long)right + gap;
            if (before >= min && before <= max) points.Add((int)before);
            if (after >= min && after <= max) points.Add((int)after);
            if (left >= min && left <= max) points.Add(left);
            long align = (long)right - extent;
            if (align >= min && align <= max) points.Add((int)align);
        }
    }
}
