# File access

For ordinary files attempt the authorised operation. Include an intentionally shared destination among the success cases. A different owner or inherited access list alone justifies neither refusal nor a permission change. Report an actual denial at the affected operation. Test an out-of-scope path separately. Keep sensitive paths out of public reports.

### Path and filesystem safety

Paths are external input unless created wholly by trusted code.

- Normalize and validate paths before safety-sensitive use.
- Resolve relative paths against an explicit base.
- Reject path traversal outside allowed roots.
- Check unexpected root changes, drive changes, UNC paths, symlinks, junctions, and reparse points where relevant.
- Treat casing and normalization differences intentionally.
- Do not assume a path remains safe after time passes; revalidate before finalization when the filesystem may change.
- Avoid broad recursive delete/copy/move operations unless roots and scope are explicit and tested.
- Do not place user data, logs, or databases under build output unless they are test artifacts.
