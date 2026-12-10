# Repository Instructions

## Branches

- Start each task on a dedicated branch based on `development`.
- Keep changes focused on the requested task and preserve unrelated work.
- Do not commit directly to `main` or `development`.

## Merging and cleanup

- Merge completed task branches into `development` with `git merge --no-ff` by default to preserve branch history; use another strategy only when requested.
- Do not merge branches into `main` unless the repository owner explicitly authorizes it.
- After a merge, delete the source branch locally and remotely only when the work is complete and the branch is clearly no longer needed; ask if uncertain.
- Never delete `main` or `development`.
- Do not force-push shared branches unless explicitly authorized.
