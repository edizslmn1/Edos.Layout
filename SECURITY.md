# Security scope

The library takes rectangles, IDs and sizes from its caller. It keeps the current board in memory. It has no code for network access, file storage, native device calls, credential handling or process execution. The sample uses standard input and output. The repository contains no installer or automatic update mechanism.

Validate untrusted input in the host. Set practical limits on tile counts and on how often a layout is recalculated. Layout search is designed for a small number of cards. Large or deliberately dense layouts can stall a UI.

When reporting a problem, use a minimal synthetic set of rectangles, a gap and the expected result. Remove user names, personal notes and machine-specific details. Avoid posting confidential information or credentials in a public issue.
