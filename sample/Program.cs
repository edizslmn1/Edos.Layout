using System;
using System.Drawing;
using System.Linq;
using Edos.Layout;

var board = new Board(new Rectangle(0, 0, 48, 12), gap: 1);
board.TryAdd("Clock", new Size(12, 4), new Point(0, 0));
board.TryAdd("Notes", new Size(12, 4), new Point(13, 0));
board.TryAdd("Timer", new Size(12, 4), new Point(26, 0));
board.TryAdd("Music", new Size(25, 4), new Point(0, 5));
Show("Starting layout");

if (args.Contains("--interactive"))
{
    Console.WriteLine("move Notes 26 0 | size Clock 17 5 | pack | quit");
    while (true)
    {
        Console.Write("> ");
        string line = Console.ReadLine();
        if (line == null || line.Trim() == "quit") break;
        string[] words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        bool ok = false;
        if (words.Length == 1 && words[0] == "pack") ok = board.TryReflow(board.Bounds, true);
        if (words.Length == 4 && int.TryParse(words[2], out int x) && int.TryParse(words[3], out int y))
        {
            if (words[0] == "move") ok = board.TryMove(words[1], new Point(x, y), exchange: true);
            if (words[0] == "size" && x >= words[1].Length + 2 && y >= 3)
                ok = board.TryResize(words[1], new Size(x, y));
        }
        Show(ok ? "Updated" : "Invalid command or no space. Layout unchanged.");
    }
}
else
{
    if (!board.TryMove("Notes", new Point(26, 0), exchange: true)) return 1;
    Show("Swap Notes and Timer");
    if (!board.TryResize("Clock", new Size(17, 5))) return 1;
    Show("Enlarge Clock and move its neighbours");
    if (board.TryResize("Clock", new Size(48, 12))) return 1;
    Show("Reject a full-board resize without losing any tiles");
}
return 0;

void Show(string caption)
{
    Console.WriteLine();
    Console.WriteLine(caption);
    var rows = Enumerable.Range(0, board.Bounds.Height)
        .Select(_ => new string(' ', board.Bounds.Width).ToCharArray()).ToArray();
    foreach (var pair in board.Tiles)
    {
        var r = pair.Value;
        for (int y = r.Top; y < r.Bottom; y++)
        for (int x = r.Left; x < r.Right; x++)
        {
            bool horizontal = y == r.Top || y == r.Bottom - 1;
            bool vertical = x == r.Left || x == r.Right - 1;
            rows[y][x] = horizontal ? (vertical ? '+' : '-') : (vertical ? '|' : ' ');
        }
        pair.Key.CopyTo(0, rows[r.Y + r.Height / 2], r.X + 1, pair.Key.Length);
    }
    foreach (var row in rows) Console.WriteLine(new string(row).TrimEnd());
}
