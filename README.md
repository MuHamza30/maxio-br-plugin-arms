# maxio-br-plugin-arms, branch open-mindbody-d57373b05

*Status: live* - 2026-12-07. One branch of the arms repo (see `main`'s README for the repo): the Mindbody plugin of
the open-model business-rules pilot, plugin-experiments design `br-open-pilot-v1`, arm `br-mindbody-plugin-open`.
This branch's marketplace lists one plugin, `mindbody`, under `plugins/mindbody/`; there is no `plugins/maxio`.

| Item | Value |
|---|---|
| Generator | codegen-v2 `main` at `d57373b0570c6b723cb1f3a9f9bc201b709ff8eb` (2026-12-04), exported with `git archive` to a clean folder, built once (the same export as `open-maxio-d57373b05`) |
| Source | plugin-experiments `research/docs/mindbody/public-api/src` at `b9d27f76c` (the Public API v6 spec; its `rules/` from apimatic/skills' apimatic-business-rules at 5cb3779, commit cd3ef21f2, Rafay, 2 Dec: 480 rules) |
| Command | `uv run loop plugin --generator-dir C:\claude-runs\_open-codegen-d57373b05 --src ../research/docs/mindbody/public-api/src --out C:\claude-runs\_open-plugins\mindbody` |
| Plugin | `plugins/mindbody`, 791 files, content tree sha: see the commit message; text files written LF |
| What it holds | 10 C# skills, the planner agent `mindbody-public-api-planner`, the bundled C# SDK, and `business-rules/` (rules.md, every-request.md, background.md, 12 operation pages) |
| Checks | `claude plugin validate plugins/mindbody` passes on Claude Code 2.1.319 with one warning, which `--strict` turns into a failure: the generated plugin README's install line names no marketplace owner (`/plugin install mindbody`). The Maxio plugin's README carries the same line. The harness installs from its pinned marketplace clone, never from the README, so the plugin is left unedited |
| Edits | None. The plugin is the generator's output byte for byte, apart from the line-ending normalisation |
| Used by | plugin-experiments `test-suite/config/arms/br-mindbody-plugin-open.json`, on claude-code (Sonnet 5.5 medium) and opencode-cli (DeepSeek V4.1 Flash 1017, DeepInfra fp8); a pilot that counts in no result |
| Approved by | Not yet reviewed by a second person. A generated plugin, not a content change under RULES 4 |
