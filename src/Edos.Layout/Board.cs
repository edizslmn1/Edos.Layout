using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Linq;

namespace Edos.Layout
{
    /// <summary>One work area. An unsuccessful edit leaves all rectangles unchanged.</summary>
    public sealed class Board
    {
        private readonly Dictionary<string, Rectangle> tiles =
            new Dictionary<string, Rectangle>(StringComparer.Ordinal);
        public IReadOnlyDictionary<string, Rectangle> Tiles { get; }
        public Rectangle Bounds { get; private set; }
        public int Gap { get; }

        public Board(Rectangle bounds, int gap = 0)
        {
            SlotSearch.Validate(bounds, nameof(bounds));
            if (gap < 0) throw new ArgumentOutOfRangeException(nameof(gap));
            Bounds = bounds;
            Gap = gap;
            Tiles = new ReadOnlyDictionary<string, Rectangle>(tiles);
        }

        public bool TryAdd(string id, Size size, Point target)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Supply a tile ID.", nameof(id));
            if (tiles.ContainsKey(id)) return false;
            if (!SlotSearch.TryFind(Bounds, size, tiles.Values, target, Gap, out var slot)) return false;
            tiles.Add(id, slot);
            return true;
        }

        public bool Remove(string id) => tiles.Remove(id);

        public bool TryMove(string id, Point target, bool exchange = false, int pitch = 0)
        {
            if (!tiles.TryGetValue(id, out var current)) return false;
            var others = tiles.Where(x => x.Key != id);
            if (!SlotSearch.TryFind(Bounds, current.Size, others.Select(x => x.Value), target, Gap,
                out var slot, pitch == 0 ? PlacementMode.Nearest : PlacementMode.Snap, pitch, exchange))
                return false;
            if (exchange)
            {
                var partner = others.FirstOrDefault(x => x.Value == slot);
                if (partner.Key != null) tiles[partner.Key] = current;
            }
            tiles[id] = slot;
            return true;
        }

        public bool TryResize(string id, Size size)
        {
            if (!tiles.TryGetValue(id, out var old)) return false;
            if (size.Width <= 0 || size.Height <= 0) throw new ArgumentOutOfRangeException(nameof(size));
            if (size.Width > Bounds.Width || size.Height > Bounds.Height) return false;
            var resized = new Rectangle(Math.Min(old.X, Bounds.Right - size.Width),
                Math.Min(old.Y, Bounds.Bottom - size.Height), size.Width, size.Height);

            // Preserve the selected corner first. Stage all displaced neighbours
            // in a new map so that a late failure cannot leave a partial edit.
            var draft = new Dictionary<string, Rectangle>(StringComparer.Ordinal) { [id] = resized };
            var displaced = new List<KeyValuePair<string, Rectangle>>();
            foreach (var tile in tiles)
            {
                if (tile.Key == id) continue;
                if (SlotSearch.Conflicts(resized, tile.Value, Gap)) displaced.Add(tile);
                else draft.Add(tile.Key, tile.Value);
            }
            foreach (var tile in displaced.OrderByDescending(x => (long)x.Value.Width * x.Value.Height)
                .ThenBy(x => x.Key, StringComparer.Ordinal))
            {
                if (!SlotSearch.TryFind(Bounds, tile.Value.Size, draft.Values, tile.Value.Location,
                    Gap, out var slot))
                {
                    // Can the selected card move without moving its neighbours?
                    if (!SlotSearch.TryFind(Bounds, size, tiles.Where(x => x.Key != id).Select(x => x.Value),
                        old.Location, Gap, out var alternate)) return false;
                    tiles[id] = alternate;
                    return true;
                }
                draft.Add(tile.Key, slot);
            }
            Apply(draft);
            return true;
        }

        /// <summary>Keep relative offsets when possible. Retry with a compact packing.</summary>
        public bool TryReflow(Rectangle bounds, bool compact = false)
        {
            SlotSearch.Validate(bounds, nameof(bounds));
            if ((!compact && TryArrange(bounds, false)) || TryArrange(bounds, true))
            {
                Bounds = bounds;
                return true;
            }
            return false;
        }

        private bool TryArrange(Rectangle bounds, bool compact)
        {
            var order = compact
                ? tiles.OrderByDescending(x => x.Value.Height).ThenByDescending(x => x.Value.Width)
                : tiles.OrderBy(x => x.Value.Y).ThenBy(x => x.Value.X);
            var draft = new Dictionary<string, Rectangle>(StringComparer.Ordinal);
            foreach (var tile in order.ThenBy(x => x.Key, StringComparer.Ordinal))
            {
                var r = tile.Value;
                var target = new Point((int)Math.Min(bounds.Right, (long)bounds.Left + (r.Left - Bounds.Left)),
                    (int)Math.Min(bounds.Bottom, (long)bounds.Top + (r.Top - Bounds.Top)));
                if (!SlotSearch.TryFind(bounds, r.Size, draft.Values, target, Gap, out var slot,
                    compact ? PlacementMode.Compact : PlacementMode.Nearest)) return false;
                draft.Add(tile.Key, slot);
            }
            Apply(draft);
            return true;
        }

        private void Apply(Dictionary<string, Rectangle> draft)
        {
            foreach (var tile in draft) tiles[tile.Key] = tile.Value;
        }
    }
}
