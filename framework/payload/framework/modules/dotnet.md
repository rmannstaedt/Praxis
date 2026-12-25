# .NET and C#

For complexity, inspect the effective CA1502 threshold and build severity where configured. Keep advisory measurements separate from mandatory compiler failures. Check unreachable statements and unused members with compiler and analyser evidence such as CS0162 and IDE0051. Confirm build-time code style analysis actually ran. Trace reflection, dependency injection, generated calls and serialisation before deciding a member is dead. Compare the evaluated project references and resolved transitive dependencies with the allowed graph.

**Project requirement.** Apply the project's SDK, target frameworks, language version, nullable context, package source, analyzers and build commands. Check direct and transitive references against the allowed assembly graph.

**Strong default.** Check service lifetimes, deterministic disposal, cancellation propagation and exception observation across async boundaries. Avoid blocking on tasks in a context that must resume them. Distinguish an absent value from an enum default. Make culture, time zone and equality semantics explicit at durable boundaries. Check public XML documentation against return values, cancellation, exceptions and ownership. Exercise a clean build with the intended generators and package versions. Use compiled dependency checks where available.
