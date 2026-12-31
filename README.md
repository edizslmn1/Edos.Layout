# Edos.Layout

**0.1.0 · C# · .NET 8 and .NET Standard 2.1**  |  [Türkçe](README.tr.md)

Place and rearrange rectangular cards without a UI framework. Edos.Layout grew out of a desktop widget manager. It computes positions in memory, leaving rendering, storage and display detection to the host.

A resize can displace other cards. When a change cannot be completed, the board keeps its previous positions.

```text
Swap two cards                       Grow Clock and move its neighbours

+-------+ +-------+ +-------+        +------------+       +-------+
|Clock  | |Timer  | |Notes  |        |Clock       |       |Notes  |
+-------+ +-------+ +-------+        |            |       +-------+
                                     +------------+
+-----------------+                  +-----------------+  +-------+
|Music            |                  |Music            |  |Timer  |
+-----------------+                  +-----------------+  +-------+
```

## Try it locally

Install the .NET 8 SDK and run these commands from the project root. The included NuGet configuration clears external package feeds. The sample and tests use SDK libraries only.

```sh
dotnet build src/Edos.Layout -c Release
dotnet run --project tests -c Release
dotnet run --project sample -c Release
dotnet run --project sample -c Release -- --interactive
```

In interactive mode try `move Notes 26 0`, `size Clock 17 5`, `pack` and `quit`.

## Use a board

Reference `src/Edos.Layout/Edos.Layout.csproj` from your project. A board represents one usable work area in integer coordinates. Negative origins are supported.

```csharp
using System.Drawing;
using Edos.Layout;

var board = new Board(new Rectangle(-1280, 0, 1280, 720), gap: 12);
board.TryAdd("clock", new Size(160, 160), new Point(-1280, 0));
board.TryAdd("notes", new Size(160, 160), new Point(-1108, 0));

if (board.TryMove("clock", new Point(-1108, 0), exchange: true))
    Console.WriteLine(board.Tiles["notes"].Location);

board.TryResize("notes", new Size(332, 160));
board.TryReflow(new Rectangle(0, 0, 960, 600));
```

- Coordinates identify the top-left corner. Leave space for taskbars and margins when constructing the board. Keep all measurements in the same units.
- Tile IDs use ordinal, case-sensitive comparison. Lookups in `Tiles` reflect the current layout. For a snapshot, copy those entries first.
- `TryAdd` and `TryMove` choose a nearby legal position. Positive pitch selects grid, edge and neighbour snap candidates. Exchange is possible when two rectangles match exactly at the destination.
- `TryResize` first tries to keep the selected corner fixed. It moves conflicting neighbours, largest first, then tries a different position for the selected tile if required.
- `TryReflow` preserves offsets from the original work area where possible. Its fallback packs taller cards first, in column order. Greedy packing can fail even if a different global arrangement exists.
- `SlotSearch.TryFind` also works with existing rectangles. With `allowSwap`, the host must handle the matching occupied rectangle. Use `Board` for automatic swaps.
- Nearest mode compares squared distances. Ties favour lower X, then lower Y. The algorithm checks candidate edges, not every pixel. For n obstacles the worst case is cubic. Use small desktop or dashboard boards and bound input counts.
- Invalid geometry and negative gaps throw argument exceptions. A valid edit that cannot fit returns false. A board is intended for one UI thread.

## Checks

The console tests include seeded, exhaustive comparisons on 3,000 small boards and 500 edit operations. They cover boundaries, exact gaps, negative origins, collisions, swaps, resize rollback, extreme target coordinates and monitor changes.

## Scope and licensing

The layout engine, console example and tests are available under the [MIT license](LICENSE). Development and testing used OpenAI Codex. The project does not bundle third-party packages.
