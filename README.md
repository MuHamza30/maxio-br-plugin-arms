# maxio-br-plugin-arms, branch open-maxio-d57373b05

*Status: live* - 2026-12-07. One branch of the arms repo (see `main`'s README for the repo): the plugin of the
open-model business-rules pilot, plugin-experiments design `br-open-pilot-v1`, arm `br-maxio-plugin-open`.

| Item | Value |
|---|---|
| Generator | codegen-v2 `main` at `d57373b0570c6b723cb1f3a9f9bc201b709ff8eb` (2026-12-04, "fix(java): resolve four qa-reported release issues (#1020)"), exported with `git archive` to a clean folder, built once |
| Source | plugin-experiments `research/docs/maxio/src` at `b9d27f76c` (its `rules/` from apimatic/skills' apimatic-business-rules at 5cb3779, commit 9a4d0bfd6, Rafay, 2 Dec: 1,106 rules) |
| Command | `uv run loop plugin --generator-dir C:\claude-runs\_open-codegen-d57373b05 --src ../research/docs/maxio/src --out C:\claude-runs\_open-plugins\maxio` (plugin-experiments `loop/`, the generator harness `loop/src/loop/infrastructure/PluginHarness.cs`) |
| Plugin | `plugins/maxio`, 1,618 files, content tree sha `cc4259c3b1b0c2af7ffe3acb25e052617d13cdf5fa106b3a5e09b46de3e312dd` (`test-suite/scripts/content-tree-sha.ps1`); text files written LF (52 of them were CRLF from the generator on Windows) |
| What it holds | 10 C# skills (the 9 of the pilot control plus `dotnet-upgrade-maxio-advanced-billing`), the planner agent, the bundled C# SDK, and `business-rules/` (rules.md, every-request.md, background.md, business-context/, 42 operation pages) |
| Checks | `claude plugin validate --strict plugins/maxio` passes on Claude Code 2.1.319 |
| Edits | None. The plugin is the generator's output byte for byte, apart from the line-ending normalisation |
| Base | Branched from `control-eed5f7cc` so `git diff control-eed5f7cc open-maxio-d57373b05` shows what codegen-v2 main changed since the pilot control, plus the rules |
| Used by | plugin-experiments `test-suite/config/arms/br-maxio-plugin-open.json`, on claude-code (Sonnet 5.5 medium) and opencode-cli (DeepSeek V4.1 Flash 1017, DeepInfra fp8); a pilot that counts in no result |
| Approved by | Not yet reviewed by a second person. A generated plugin, not a content change under RULES 4 |
