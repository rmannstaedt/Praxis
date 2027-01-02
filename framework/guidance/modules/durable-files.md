# Durable files

**Hard requirement.** Define what a successful write guarantees. Distinguish staged, verified and published content. Never let a reader trust a completion marker before its required data is ready. Protect unrelated data and retain recovery evidence on uncertainty.

**Strong default.** Trace the intended root, link handling, file identity, content proof, replace order, backup and cleanup owner. Exercise conflicts, missing roots, full storage, held files, cancellation, interruptions between steps and retry after restart. Verify the next reader's view and the actual restored bytes. Record format version, provenance and retention without storing private contents in logs.

## Publication and recovery

For each artifact identify producer, intended reader, owner, operation ID, attempt, input version, destination and proof required before use. Trace temporary files, replacement, journal or marker, report and cleanup in order. Separate evidence of a write from evidence that the final reader can open the expected content.

| Interruption | Inspect after reopening |
| --- | --- |
| During a temporary write | Previous good version remains readable. A partial write cannot masquerade as complete. |
| After replacement, before a receipt | Reconcile the actual destination with the expected version before retry. Account for an intervening edit. |
| During cleanup | Distinguish retained recovery evidence from abandoned files. Unrelated or user-owned files survive. |

Check same-volume assumptions, locked files, changes to the root, aliases, casing, timestamp resolution, collisions, permissions and cross-machine path meaning. Treat an inaccessible root separately from a confirmed deletion. Preserve identity across disappearance and return.

For structured formats check encoding, schema version, missing versus null or default fields, unknown values and duplicate records. For append-only data test a truncated last record and a corrupt interior record. Establish when a partial read can be trusted. Verify restore into a fresh location, including metadata the contract promises.

- Read [Formats and ownership](../files/formats.md) — persistent file formats, publication, append or logging
- Read [Publication and recovery](../files/recovery.md) — replacement, transfer, interruption, format changes, backup, restore or cleanup
