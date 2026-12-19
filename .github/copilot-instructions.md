# Commit messages

Use Conventional Commits 1.0: `type(scope): subject`.

- Types: feat, fix, docs, style, refactor, perf, test, build, ci, chore, revert.
- Scope: the changed module, lowercase. Modules: drafts, guestdrafts, movies, users, administration, audit, communications, integrations, reporting, realtimeupdates, web, infra. Omit the scope when changes span several modules.
- Subject: imperative mood, lowercase, no trailing period, 72 characters or fewer.
- Body: only when the why is not obvious. Wrap at 72 characters.
- Mark breaking changes with `!` after the scope and a `BREAKING CHANGE:` footer.
- Output only the message.
