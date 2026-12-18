# maxio-br-plugin-arms, branch cg-maxio-94b18e1a1

*Status: live* - 2026-12-18. One branch of the arms repo (see `main`'s README for the repo): one side of the
codegen-v2 head-vs-previous comparison in plugin-experiments, arm `brcg-maxio-94b18e1a1` (Hamza's go, 18 Dec: two Sonnet 5.5
medium Maxio builds, one on the latest codegen-v2 main commit and one on the commit before it).

| Item | Value |
|---|---|
| Generator | codegen-v2 `main` at `94b18e1a1ea03f4dad5db99771d9b92aab2f2d8f` (2026-12-18, "feat(plugin): ship a build's mcp servers in the plugin (#1095)"), exported with `git archive` to a clean folder (`C:\claude-runs\_cmp-codegen-94b18e1a1`), built once |
| Source | plugin-experiments `research/docs/maxio/src` at `2af0adfe3` (its `rules/` from apimatic/skills' apimatic-business-rules at 5cb3779, commit 9a4d0bfd6, Rafay, 2 Dec: 1,106 rules), the same src the 7 Dec pilot and the loop used |
| Command | `uv run loop plugin --generator-dir C:\claude-runs\_cmp-codegen-94b18e1a1 --src ../research/docs/maxio/src --out C:\claude-runs\_cmp-plugins\94b18e1a1\maxio` (plugin-experiments `loop/`, the generator harness `loop/src/loop/infrastructure/PluginHarness.cs`) |
| Plugin | `plugins/maxio`, 1622 files, content tree sha `dd43df8838138f6d733f8e99a4f9bb7ecd8b6af04289f797813c02eb5abb9122 1622` (`test-suite/scripts/content-tree-sha.ps1`); text files written LF (52 of them were CRLF from the generator on Windows) |
| Checks | `claude plugin validate --strict plugins/maxio` passes on Claude Code 2.1.319 |
| Edits | None. The plugin is the generator's output byte for byte, apart from the line-ending normalisation |
| Base | Branched from `cg-maxio-fe5a92ca7` so `git diff cg-maxio-fe5a92ca7 cg-maxio-94b18e1a1` shows what codegen-v2 main changed between the two |
| Used by | plugin-experiments `test-suite/config/arms/brcg-maxio-94b18e1a1.json`, on claude-code (Sonnet 5.5 medium) |
| Approved by | Not yet reviewed by a second person. A generated plugin, not a content change under RULES 4 |
