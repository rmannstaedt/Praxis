# Cryptography and verification

### Before introducing cryptography

**Hard requirement.** Treat a new cryptographic feature or a new use of an existing mechanism as a design decision. This includes content hashes, checksums used for verification, signatures, encryption, key management and certificate pinning. An advisory comparison becoming a reason to reject input is a new decision even if the algorithm stays the same.

Before writing code or changing a format, check whether a binding requirement or the project owner's explicit decision already covers this use. Cite it and stay within its scope. A rule about which algorithm to use applies once the need for that mechanism is established.

For an open choice, explain the trade-offs in plain language and obtain the owner's explicit agreement before implementing that part. A general request to build an importer or improve security leaves the choice open. Continue independent work. Keep a brief record in the plan, decision log or task notes.

1. **Purpose.** What could go wrong, who would be affected and at which step? Identify the required guarantee and who supplies the evidence. Distinguish accidental corruption, content identity, origin, confidentiality and permission to act.
2. **Choice.** Compare the proposed mechanism with the simplest design that meets the same requirements. If existing safeguards already suffice, recommend adding nothing. Explain what each option leaves unresolved and give a recommendation.
3. **Consequences.** State what happens when evidence is missing, stale or wrong. Who could be blocked and how could they recover? Identify affected readers, stored data, keys, backups and the cost of a future change. Plan how to preserve required guarantees through migration and rollback.
4. **Decision.** Record the owner, source, agreed scope and a check that demonstrates the outcome. Keep proposed, declined, experimental and approved uses distinct. Limit an agreed experiment to disposable data and its stated scope. Seek a separate decision before production use.

Explain any lasting commitment up front, even for a prototype. Once a check controls access or becomes part of a file format, changing it can require human review, migration and compatibility work. Do not assume a future assistant can undo it.

Routine use of an approved mechanism for its agreed purpose, ordinary collection hashing and running existing verification tools need no fresh decision. Preserve mandatory safeguards and existing protections throughout.

**Example.** A user wants to preview a package description. Which fields and paths can the reader safely display? A later step may need to establish that the package still matches the reviewed copy. Trusting its publisher raises a third question. Identify the evidence each step needs before proposing a check. A checksum supplied alongside the file can help detect accidental corruption. By itself it cannot identify the publisher.

### Cryptography and verification

- Use platform cryptography APIs and well-known algorithms.
- Do not design custom cryptography.
- Apply the agreed algorithm and compatibility requirements only within the approved purpose.
- Do not use MD5 or SHA-1 for security decisions.
- A matching digest is evidence of a content match. Establish the source and trustworthiness of the expected value separately.
- Check what establishes authenticity within the approved design. Evaluate existing trusted transport before suggesting a new mechanism.
- Manage keys as secrets with rotation and storage policy.
- Distinguish integrity, authenticity, confidentiality, and authorization in contracts and UI text.
