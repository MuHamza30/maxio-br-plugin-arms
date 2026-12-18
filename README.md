# maxio-br-plugin-arms, branch cg-maxio-fe5a92ca7

*Status: live* - 2026-12-18. One branch of the arms repo (see `main`'s README for the repo): one side of the
codegen-v2 head-vs-previous comparison in plugin-experiments, arm `brcg-maxio-fe5a92ca7` (Hamza's go, 18 Dec: two Sonnet 5.5
medium Maxio builds, one on the latest codegen-v2 main commit and one on the commit before it).

| Item | Value |
|---|---|
| Generator | codegen-v2 `main` at `fe5a92ca7b8137872a621fc63791d0229e1be727` (2026-12-17, "fix(skills): repeats converge on the provider's key (#1089)"), exported with `git archive` to a clean folder (`C:\claude-runs\_cmp-codegen-fe5a92ca7`), built once |
| Source | plugin-experiments `research/docs/maxio/src` at `2af0adfe3` (its `rules/` from apimatic/skills' apimatic-business-rules at 5cb3779, commit 9a4d0bfd6, Rafay, 2 Dec: 1,106 rules), the same src the 7 Dec pilot and the loop used |
| Command | `uv run loop plugin --generator-dir C:\claude-runs\_cmp-codegen-fe5a92ca7 --src ../research/docs/maxio/src --out C:\claude-runs\_cmp-plugins\fe5a92ca7\maxio` (plugin-experiments `loop/`, the generator harness `loop/src/loop/infrastructure/PluginHarness.cs`) |
| Plugin | `plugins/maxio`, 1621 files, content tree sha `7e2cc883ec2ef3d59cc02f5f926071ae05c4888d0ecfedf35257059139b8cbb7 1621` (`test-suite/scripts/content-tree-sha.ps1`); text files written LF (52 of them were CRLF from the generator on Windows) |
| Checks | `claude plugin validate --strict plugins/maxio` passes on Claude Code 2.1.319 |
| Edits | None. The plugin is the generator's output byte for byte, apart from the line-ending normalisation |
| Base | Branched from `open-maxio-d57373b05` so `git diff open-maxio-d57373b05 cg-maxio-fe5a92ca7` shows what codegen-v2 main changed between the two |
| Used by | plugin-experiments `test-suite/config/arms/brcg-maxio-fe5a92ca7.json`, on claude-code (Sonnet 5.5 medium) |
| Approved by | Not yet reviewed by a second person. A generated plugin, not a content change under RULES 4 |
