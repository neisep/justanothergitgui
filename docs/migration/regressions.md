# Rust regression comparison

All 323 archived Linux tests passed. The [case list](rust-cases.csv) maps each Rust test to one assessment and the nearest passing .NET Release test. Several Rust cases can point to the same test. The totals count Rust cases.

**Tested** means the .NET assertion checks the same core outcome. **Partial** means the cited test checks a narrower case. **Different** means the behavior, layout or underlying mechanism changed. **Deferred** identifies a capability missing from this migration. For the last two categories, the test shows the current behavior where relevant.

| Area | Tested | Partial | Different | Deferred | Total |
|---|---:|---:|---:|---:|---:|
| Activity log | 7 | 0 | 0 | 0 | 7 |
| Branches | 5 | 0 | 0 | 0 | 5 |
| Checkout UI | 12 | 0 | 33 | 0 | 45 |
| Checkouts | 29 | 0 | 4 | 0 | 33 |
| Commit messages | 17 | 0 | 2 | 0 | 19 |
| Conflict editor | 31 | 0 | 11 | 0 | 42 |
| Discard and reset | 16 | 0 | 1 | 0 | 17 |
| History | 9 | 0 | 2 | 0 | 11 |
| Metadata | 21 | 0 | 2 | 0 | 23 |
| Operations | 2 | 0 | 6 | 0 | 8 |
| Patch display | 10 | 0 | 0 | 0 | 10 |
| Publishing | 5 | 0 | 0 | 0 | 5 |
| Remotes | 9 | 0 | 6 | 0 | 15 |
| Status and index | 24 | 0 | 1 | 0 | 25 |
| Tags | 14 | 0 | 2 | 0 | 16 |
| Workspace UI | 11 | 0 | 9 | 0 | 20 |
| Worktree review | 19 | 0 | 3 | 0 | 22 |
| **Total** | **241** | **0** | **82** | **0** | **323** |

## Scope and limitations

- The separate **Different** column includes the new workspace design, changes to Git operations and the replacement of Rust-specific internals. Read the corresponding CSV rows before assuming feature parity. No archived cases are currently marked deferred.
- The seven logging cases cover stable per-repository storage, clearing and recovery. The client keeps up to 250 session messages in memory. Persisting up to 250 failure summaries per repository is opt-in. Saved entries contain the time and a fixed operation label. Git output stays out of these files.
- The [visual review](visual-review.md) covers compact and desktop layouts. Tests also check the source, result and navigation bounds in the merge editor and refresh after external resolution or removal.
- Integration tests use disposable repositories, local transports and simulated GitHub responses. SSH routing is checked without a live SSH server. Platform credential checks use isolated test identities. Hosted CI and release status are tracked in the [checklist](../../tasks.md).

## Changes that affect users

- The [workspace](../design/README.md) uses dialogs for worktrees, task metadata and reviews. Line totals are calculated on request. The app refuses forced removal of dirty checkouts.
- Filtered bulk actions apply only to matching files. The inline commit form shows how many staged paths are hidden. **Diff options → Show patch metadata** reveals the Git file headers above the hunks.
- Git performs the three-way merge. The [editor](../design/README.md#resolve-conflicts) protects unresolved ranges and stages only an explicit save. At the end of a file, Current and Incoming preserve the chosen version's final newline. Typing in Result overrides that choice. Files without usable markers require external resolution. For mixed line endings, manual input uses CRLF if the original contains any CRLF.
- With no app token, GitHub HTTPS operations can use Git's configured credentials. SSH stays on the Git authentication path. An undecodable ref or path stops the operation to prevent ambiguous names. Patch previews can still display text containing non-UTF-8 bytes.
- [Tag suggestions](../../src/JustAnotherGitGui/Services/Branches.cs) use the latest tagged commit, with numeric version order for ties. A legacy `v1.2.3.4` suggests `v1.2.4`. New tags follow SemVer, including prerelease and build identifiers. The suggestion requires a click and creation requires confirmation.
- Conventional Commit prefixes use a dropdown with configured and staged directory names. Rust ranked paths and filtered suggestions as the subject changed.

## Recheck the inventory

Run from the repository root on Linux. An empty diff means the CSV contains every discovered test exactly once.

```sh
list=$(mktemp)
CARGO_TARGET_DIR="$PWD/target" cargo test --manifest-path archive/Cargo.toml --locked
CARGO_TARGET_DIR="$PWD/target" cargo test --manifest-path archive/Cargo.toml --locked -- --list \
  | sed -n 's/: test$//p' | LC_ALL=C sort > "$list"
tail -n +2 docs/migration/rust-cases.csv | cut -d, -f1 | LC_ALL=C sort | diff -u "$list" -
rm "$list"
dotnet test -c Release
```
