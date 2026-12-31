# Working on Edos.Layout

Make changes against a local copy and run `dotnet run --project tests -c Release`. For geometry bugs, add a failing example using explicit rectangles before changing the solver. Include the expected coordinates, the gap and the reason the case matters.

Keep the core independent of screen enumeration, UI frameworks, native APIs and storage. Preserve deterministic tie-breaking and leave the board untouched after unsuccessful edits. Keep synthetic fixtures small enough to check by inspection.

The sample is an executable usage example. Its default mode should run without a prompt. Do not include personal screenshots, local application settings, generated binaries or unrelated product code.
