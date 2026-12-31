![Edos.Layout – a desktop widget board](https://raw.githubusercontent.com/edizslmn1/Edos.Layout/main/layout.svg)

# Edos.Layout

[**Try the live playground**](https://edizslmn1.github.io/Edos.Layout/#en) · [Türkçe](https://github.com/edizslmn1/Edos.Layout/blob/main/README.tr.md) · [Console example](https://github.com/edizslmn1/Edos.Layout/tree/main/sample) · [Report an issue](https://github.com/edizslmn1/Edos.Layout/issues/new)

Arrange rectangular cards in a desktop widget manager or a dashboard. When a card grows, Edos.Layout moves its neighbours to make room. If the resize fails, every card keeps its previous position.

**C#  ·  .NET 8  ·  .NET Standard 2.1  ·  MIT  ·  No external packages**

## Try it in 30 seconds

Open the [playground](https://edizslmn1.github.io/Edos.Layout/#en) or open `index.html` from a local copy. Select **Clock**, click **Grow and move neighbours**, then **Test a failed resize**. Watch the board and the C# call under it. Drag cards or use the arrow keys. Try **Undo**, **Compact** and **Reset**.

The browser demo uses a small JavaScript port of the board operations. The console sample runs the actual .NET library. No account or network connection is needed to run the local demo.

## Install

Download the package from [GitHub Releases](https://github.com/edizslmn1/Edos.Layout/releases), save it in a local folder called `packages` in your application directory and run the following command there.

```sh
dotnet add package Edos.Layout --version 0.1.1 --source ./packages
```

You can also reference `src/Edos.Layout/Edos.Layout.csproj` directly. The repository's NuGet configuration clears external package feeds for offline development.

## Make room for a card

```csharp
using System;
using System.Drawing;
using Edos.Layout;

var board = new Board(new Rectangle(0, 0, 32, 22), gap: 1);
board.TryAdd("Clock", new Size(8, 8), new Point(2, 2));
board.TryAdd("Weather", new Size(8, 8), new Point(12, 2));

if (board.TryResize("Clock", new Size(10, 9)))
    Console.WriteLine(board.Tiles["Weather"].X); // 13

bool fits = board.TryResize("Clock", new Size(32, 22));
Console.WriteLine(fits);                       // False
Console.WriteLine(board.Tiles["Weather"].X);   // 13
```

The board computes rectangles in memory. Your application owns rendering, display detection and storage. Keep all measurements in the same units and exclude reserved areas such as taskbars from the bounds.

| Method | Behaviour |
| --- | --- |
| `TryAdd` | Finds a legal position near the target. Negative monitor origins are supported. |
| `TryMove` | Set `exchange: true` for exact swaps. A positive `pitch` enables snap candidates from the grid, edges and neighbours. |
| `TryResize` | Tries the existing corner, moves displaced tiles largest first, then tries relocating the selected card. |
| `TryReflow` | Retains offsets when possible. The compact fallback places taller tiles first, in column order. |
| `SlotSearch.TryFind` | Searches existing rectangles without a board. The caller handles any swap. |

### Limits

- IDs use ordinal, case-sensitive comparisons. `Tiles` reflects subsequent edits. Copy the entries to take a snapshot.
- Nearest mode compares squared distances and breaks ties by X, then Y. Candidate edges keep the search independent of display resolution.
- Worst-case search is cubic in the number of obstacles. Limit the number of tiles. Greedy packing may reject a layout even if a different global arrangement exists.
- Use a board from one UI thread. Invalid geometry and negative gaps raise exceptions. A valid edit that cannot fit returns `false`.

## Build and verify

Run from the repository root with the .NET 8 SDK.

```sh
dotnet build src/Edos.Layout -c Release
dotnet run --project tests -c Release
dotnet run --project sample -c Release
dotnet run --project sample -c Release -- --interactive
```

In the console try `move Notes 26 0`, `size Clock 17 5`, `pack` and `quit`. The tests compare 3,000 seeded boards with exhaustive search and exercise 500 edits, including collisions, extreme coordinates and rollback.

## Feedback

Working on a dashboard? Try your layout and [share a small reproducible example](https://github.com/edizslmn1/Edos.Layout/issues/new). Include the board size, gap, starting rectangles and expected positions. The playground can prefill an issue with synthetic card coordinates. Review the text before submitting.

[Contributing](https://github.com/edizslmn1/Edos.Layout/blob/main/CONTRIBUTING.md) · [Security](https://github.com/edizslmn1/Edos.Layout/blob/main/SECURITY.md) · [MIT license](https://github.com/edizslmn1/Edos.Layout/blob/main/LICENSE)

Development and testing used OpenAI Codex.
