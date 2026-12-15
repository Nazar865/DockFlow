---
name: git-workflow
description: Use for any git operation in DockFlow: creating a branch, committing, pushing, or opening a Pull Request. Enforces no direct commits to master, branch naming and PR flow.
---

# Git workflow

Rule zero: **nothing is ever committed or pushed directly to `master`.** Every change goes through a branch and a Pull Request.

## 1. Before changing anything

```bash
git status
git branch --show-current
```

- If the current branch is `master`, create a working branch first (step 2). Do not edit, commit or stage on `master`.
- If there are uncommitted changes on `master`, create the branch from there; the changes come along. Never commit them to `master` first.
- If a suitable branch for this task already exists, continue on it.

## 2. Create the branch

Update first, then branch from `master`:

```bash
git fetch origin
git switch -c <type>/<short-description> origin/master
```

Naming: `<type>/<short-description>`

- `feature/` for new functionality or improvements.
- `bugfix/` for fixing incorrect behavior.
- Description: lowercase, words separated by hyphens, 2 to 5 words, says what the branch does.
- Examples: `feature/dock-scheduling`, `bugfix/null-reference-on-login`, `feature/add-claude-guidelines`.
- No spaces, no uppercase, no ticket-less vague names like `feature/stuff` or `bugfix/fix`.

If the type is not obvious, ask the user.

## 3. Commit

- Small, focused commits; one logical change each. Do not mix unrelated changes.
- Message: imperative mood, capitalized, no trailing period, up to ~72 characters. Example: `Add dock entity and EF configuration`. Add a body when the *why* is not obvious.
- Stage files explicitly (`git add <paths>`), not blindly. Review `git diff --staged` before committing.
- Never commit secrets, `appsettings.*.json` with real credentials, `bin/`, `obj/`, `.vs/`, or `.claude/settings.local.json`.
- Commit or push only when the user asked for it.
- Before the final commit, make sure `dotnet build DockFlow.slnx` and relevant tests pass (run them, do not assume).

## 4. Push and open the PR

```bash
git push -u origin HEAD
gh pr create --base master --fill
```

- Never `git push origin master`, never force-push to `master`. Avoid `--force`; if a rewritten branch needs it, use `--force-with-lease` and only on your own feature branch.
- PR title follows the commit style. PR description: what changed, why, how it was verified (build/tests actually run), and anything risky (migrations, destructive schema changes, security-relevant changes).
- If `gh` is not installed or not authenticated, push the branch and give the user the compare URL: `https://github.com/Nazar865/DockFlow/compare/<branch>`.
- Do not merge the PR yourself unless the user asks. Preferred merge: squash and delete the branch.

## 5. After the PR is merged

```bash
git switch master
git pull origin master
git branch -d <branch>
```

## Never do

- Commit or push to `master`, or rewrite its history.
- `git reset --hard`, `git clean -fd`, or branch deletion on work that is not merged, without explicit user approval.
- Skip the PR "just this once".
