# Pinned WS4Net source snapshots

These reference-only text files come from Discord.Net 3.20.2 source commit
`be2c8de62d27e38c4e886c209eb1fd9fe4fca1f4` in
[discord-net/Discord.Net](https://github.com/discord-net/Discord.Net/tree/be2c8de62d27e38c4e886c209eb1fd9fe4fca1f4/src/Discord.Net.Providers.WS4Net).
They were extracted with `git show <commit>:<original-path>` and have LF line
endings, UTF-8 encoding without a byte-order mark, and otherwise unchanged content.
They are not compiled or used to connect to any service.

| Snapshot | Original path | Normalized-LF SHA-256 |
| --- | --- | --- |
| WS4NetProvider.cs.txt | src/Discord.Net.Providers.WS4Net/WS4NetProvider.cs | `17b99fd2753f72ea5e1c4e696c09f1189ad95c07ba605c8ff4d432a088547338` |
| WS4NetClient.cs.txt | src/Discord.Net.Providers.WS4Net/WS4NetClient.cs | `f92f11ed5effc61431f827a8ad15e8e7462f6f410761c8377e85d45430a9e533` |

The MIT license and original copyright notice are preserved in this directory's
`LICENSE`, copied from the repository root `LICENSE`. Both snapshots and that
license are embedded in the audit executable. The audit verifies the fixed
hashes in `Program.cs` before accepting any source, including Git output.
Hashing replaces CRLF and standalone CR with LF, then hashes the UTF-8 bytes;
it does not trim whitespace or the final newline.

The default `--baseline-source=auto` tries the pinned Git object, embedded
snapshots, then the repository snapshot files. A valid fallback does not make
the audit incomplete. `--baseline-source=embedded` skips Git and repository
files; `--baseline-source=repository` skips Git and embedded resources. These
forced modes allow verification without changing or deleting `.git`. The audit
records `baseline_pinned_source` provenance and the accepted origin plus both
expected and actual hashes in `types.json`.
