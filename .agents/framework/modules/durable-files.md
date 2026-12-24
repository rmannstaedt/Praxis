# Durable files and publication

**Hard requirement.** Define what a successful write guarantees. Distinguish staged, verified and published content. Never let a reader trust a completion marker before its required data is ready. Protect unrelated data and retain recovery evidence on uncertainty.

**Strong default.** Trace the intended root, link handling, file identity, content proof, replace order, backup and cleanup owner. Exercise conflicts, missing roots, full storage, held files, cancellation, interruptions between steps and retry after restart. Verify the next reader's view and the actual restored bytes. Record format version, provenance and retention without storing private contents in logs.
