# Async and resources

### Async, Cancellation, and Long-Running Work

- Async code must preserve truthful completion, failure, cancellation, exception observation, resource disposal, and
  synchronization-context behavior.
- Avoid blocking on asynchronous work with `.Result`, `.Wait()`, or equivalent patterns.
- Avoid fire-and-forget work unless its lifetime, error handling, and cancellation behavior are explicit.
- Use cancellation tokens for long-running I/O, network, database, import/export, scan, hash, copy, verification,
  finalization, service, worker, and endpoint operations.
- Pass cancellation tokens through relevant call chains.
- Cancellation should leave durable state truthful and recoverable where durable state is involved.
- Report each completed effect separately from cancellation, partial failure and any missing required verification.
- Avoid unobserved tasks and swallowed background exceptions.
- Async methods should return `Task`, `Task<T>`, `ValueTask`, `ValueTask<T>`, or `IAsyncEnumerable<T>` as appropriate.
  Use `async void` only for event handlers.
- Do not use `Task.Run` to hide blocking I/O inside application services. Prefer true async APIs or make the blocking
  behavior explicit at the boundary.
- General-purpose, app-model-agnostic library code should avoid capturing synchronization context unless the contract
  requires it.
- UI code should preserve or explicitly return to the UI context when updating UI state. WPF, WinUI, MAUI, Blazor, web,
  mobile, and other UI frameworks may have different synchronization and dispatching rules; follow the project instructions
  and framework conventions.
- Timeout, cancellation, retry, and shutdown are related but distinct concerns. Do not represent all of them as
  generic failure.
- Use `ConfigureAwait(false)` in general-purpose libraries unless the contract requires context capture. Preserve the UI context in application code where needed.

### Concurrency and Thread Safety

- Make thread-safety explicit. A type that is safe for concurrent use should say so in its contract; otherwise callers
  should assume instances are not thread-safe.
- Avoid shared mutable state. Prefer immutable snapshots, per-operation state, channels, queues, or explicit
  synchronization when work crosses threads or tasks.
- Do not use unbounded concurrency for file, network, hashing, verification, UI refresh, or endpoint operations.
  Concurrency limits should reflect resource ownership and failure behavior.
- Do not hold locks across `await`.
- Background work must have explicit ownership, cancellation, exception observation, and shutdown behavior.
- Progress and UI refresh events should be ordered, throttled, or versioned when stale or out-of-order updates could
  regress visible state.

### Resource, File, Path, and Stream Handling

These rules apply when a project reads, writes, transfers, imports, exports, verifies, packages, uploads, downloads,
or otherwise handles external resources.

- Use streaming APIs for file hashing, copying, comparison, and verification.
- Small, explicitly bounded metadata files and test fixtures may be read into memory when doing so is simpler and
  safe.
- Treat external resources as fallible and mutable unless the contract proves otherwise. This includes files,
  streams, network resources, database records, queues, caches, external processes, and user-supplied payloads.
- Handle missing files, missing directories, already-existing paths, permission-denied cases, locked files, long
  paths, and transient I/O failures where relevant.
- Consider casing, symlinks, junctions, reparse points, and network-share behavior where relevant to safety.
- Capture file size and modified timestamp before and after reads where file stability matters.
- Treat files that change during scan, hash, transfer, or verification as unstable and not verified.
- Dispose streams, file handles, locks, timers, and other resources correctly.
- Make ownership of streams and disposable objects clear.

#### File and Path Handling

- Use streaming APIs for file hashing, copying, comparison, and verification.
- Do not load unbounded or user-supplied file payloads into memory in production paths.
- Normalize and validate paths before safety-sensitive use.
- Do not allow path traversal, unsafe relative paths, unexpected root changes, or bypass of allowlists/restricted roots.
