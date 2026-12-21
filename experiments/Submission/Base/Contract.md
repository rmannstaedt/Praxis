# Dispatch desk

The desk handles one submission per call. The caller supplies the latest receipt state for this request, the desk's admission state and a callback that writes once. These observations refer to one request and are stable for the call. Scheduling, persistence and transmission are outside this module.

- A confirmed receipt completes the request without another write, regardless of current admission state.
- With no receipt, a closed desk or a desk occupied by another operator declines the request without invoking the writer.
- An available desk invokes the writer once. Normal return confirms submission. An I/O exception can occur on either side of persistence. Other errors propagate.
- The client continues on confirmed success, schedules a retry on definite non-submission and checks the ledger if persistence is uncertain. The desk returns a single status. The writer returns no data.
