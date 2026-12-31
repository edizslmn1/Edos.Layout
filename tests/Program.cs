using System;
using System.Drawing;
using System.Collections.Generic;
using System.Linq;
using Edos.Layout;

internal static class Program
{
    private static int tests;

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
        tests++;
    }

    private static bool Clear(Rectangle a, Rectangle b, int gap) =>
        a.Right + (long)gap <= b.Left || b.Right + (long)gap <= a.Left ||
        a.Bottom + (long)gap <= b.Top || b.Bottom + (long)gap <= a.Top;

    private static void Validate(Board board)
    {
        foreach (var a in board.Tiles)
        {
            Check(board.Bounds.Contains(a.Value), "Tile out of bounds");
            foreach (var b in board.Tiles.Where(b => b.Key != a.Key))
                Check(Clear(a.Value, b.Value, board.Gap), "Insufficient gap");
        }
    }

    private static void BoardEdits()
    {
        var b = new Board(new Rectangle(-110, 20, 110, 50), 10);
        var s = new Size(50, 50);
        Check(b.TryAdd("a", s, b.Bounds.Location), "First tile");
        Check(b.TryAdd("b", s, b.Bounds.Location), "Exact fit with gap");
        Check(!b.TryAdd("a", s, Point.Empty), "Duplicate ID");
        Check(b.Tiles["b"].X == -50, "Negative coordinates");
        Check(b.TryMove("a", b.Tiles["b"].Location, true), "Exchange");
        Check(b.Tiles["a"].X == -50 && b.Tiles["b"].X == -110, "Swapped positions");
        var snapshot = b.Tiles.ToArray();
        Check(!b.TryResize("a", new Size(51, 50)), "Reject crowded resize");
        Check(!b.TryReflow(new Rectangle(0, 0, 109, 50)), "Reject crowded reflow");
        Check(!b.TryAdd("c", new Size(1, 1), Point.Empty), "Reject extra card");
        Check(b.Tiles.SequenceEqual(snapshot) && b.Bounds.X == -110, "Atomic rollback");
        Check(b.TryReflow(new Rectangle(12, 3, 110, 50)), "Change monitor");
        Check(b.Tiles["a"].X == 72 && b.Tiles["b"].X == 12, "Keep offsets");
        Check(b.Remove("b") && !b.Remove("b"), "Remove");
        Check(b.TryResize("a", new Size(110, 50)), "Clamp to right edge");
        Validate(b);

        var mixed = new Board(new Rectangle(0, 0, 140, 90), 5);
        Check(mixed.TryAdd("notes", new Size(50, 40), Point.Empty), "Add notes");
        Check(mixed.TryAdd("clock", new Size(30, 40), new Point(55, 0)), "Add clock");
        Check(mixed.TryResize("notes", new Size(85, 40)), "Push neighbour");
        Check(mixed.Tiles["notes"].X == 0 && mixed.Tiles["clock"].X == 90, "Anchor preserved");
        Check(mixed.TryMove("notes", new Point(0, 45), true, 5), "Snap");
        Check(mixed.TryReflow(mixed.Bounds, true), "Compact");
        Validate(mixed);
        Check(!mixed.TryMove("other", Point.Empty) && !mixed.TryResize("other", s), "Unknown ID");
    }

    // Independent reference: visit every legal integer origin on a tiny board.
    private static void CompareToExhaustiveSearch()
    {
        var random = new Random(7182);
        for (int n = 0; n < 3000; n++)
        {
            var bounds = new Rectangle(-7, -5, random.Next(2, 18), random.Next(2, 16));
            int gap = random.Next(4);
            var size = new Size(random.Next(1, 9), random.Next(1, 9));
            var target = new Point(random.Next(-14, 16), random.Next(-15, 16));
            var blocks = Enumerable.Range(0, random.Next(7))
                .Select(i => new Rectangle(random.Next(-10, 10), random.Next(-9, 11),
                    random.Next(1, 7), random.Next(1, 8))).ToArray();
            var best = Rectangle.Empty;
            int min = int.MaxValue;
            for (int x = bounds.X; x <= bounds.Right - size.Width; x++)
            for (int y = bounds.Y; y <= bounds.Bottom - size.Height; y++)
            {
                var rect = new Rectangle(new Point(x, y), size);
                int dx = x - target.X, dy = y - target.Y, d = dx * dx + dy * dy;
                if (d >= min || !blocks.All(b => Clear(rect, b, gap))) continue;
                min = d;
                best = rect;
            }
            bool ok = SlotSearch.TryFind(bounds, size, blocks, target, gap, out var actual);
            Check(ok == !best.IsEmpty && actual == best, $"Search mismatch in case {n}: {actual} vs {best}");
        }
    }

    private static void RandomEdits()
    {
        var b = new Board(new Rectangle(-500, -60, 460, 290), 6);
        var rng = new Random(29);
        for (int i = 0; i < 12; i++)
            Check(b.TryAdd(i.ToString(), new Size(44, 34), b.Bounds.Location), "Initial pack");
        for (int i = 0; i < 500; i++)
        {
            var prev = b.Tiles.ToArray();
            var oldBounds = b.Bounds;
            string id = rng.Next(12).ToString();
            bool ok = (i % 5) switch
            {
                0 => b.TryReflow(new Rectangle(-300, 0, rng.Next(70, 500), rng.Next(90, 450))),
                1 => b.TryResize(id, new Size(rng.Next(20, 210), rng.Next(15, 150))),
                _ => b.TryMove(id, new Point(rng.Next(-540, 240), rng.Next(-200, 470)), true, i % 2 * 16)
            };
            if (!ok) Check(oldBounds == b.Bounds && prev.SequenceEqual(b.Tiles), "Partial edit");
            Validate(b);
        }
    }

    private static void Main()
    {
        BoardEdits();
        var huge = new Rectangle(int.MinValue, -100, int.MaxValue, 200);
        Check(SlotSearch.TryFind(huge, new Size(1, 1), Array.Empty<Rectangle>(),
            new Point(int.MaxValue, int.MaxValue), 0, out var far) && far.X == -2 && far.Y == 99, "Extreme target");
        Check(SlotSearch.TryFind(new Rectangle(0, 0, 240, 160), new Size(40, 40),
            Array.Empty<Rectangle>(), new Point(77, 25), 2, out var snap, PlacementMode.Snap, 30)
            && snap.Location == new Point(90, 30), "Grid pitch");
        bool rejected = false;
        try { new Board(new Rectangle(int.MaxValue, 0, 5, 5)); }
        catch (ArgumentOutOfRangeException) { rejected = true; }
        Check(rejected, "Overflowing bounds");
        CompareToExhaustiveSearch();
        RandomEdits();
        Console.WriteLine($"Passed {tests} assertions, including 3000 exhaustive comparisons and 500 board edits.");
    }
}
