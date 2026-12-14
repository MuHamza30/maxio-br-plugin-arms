# maxio-br-plugin-arms, branch brvar-maxio-control-084c94ee5

*Status: live* - 2026-12-14. One branch of the arms repo: one plugin of the DeepSeek variant run,
plugin-experiments design `br-open-variant-v1`, arm `brvar-maxio-control` (opencode-cli, DeepSeek V4.1 Flash 1017).

| Item | Value |
|---|---|
| Plugin | codegen-v2 084c94ee5 (loop 2's control commit), unedited: round 4's arms/Maxio/control.zip as it is |
| Generator | codegen-v2 `084c94ee5`, loop 2's control commit (`loop/runs/20261208T173018Z`), from `research/docs/maxio/src` with its rules/ |
| Built from | `loop/runs/20261208T173018Z/round-4/arms/Maxio/control.zip` (LF), the patch applied with `git -c core.autocrlf=false apply` on the LF form; the same bytes the loop's gate-2 builds and Ali's 14 Dec builds installed |
| Plugin files | `plugins/maxio`, 1618 files, all text LF |
| Edits | None beyond the named patch |
| Siblings | `brvar-maxio-control-084c94ee5`, `brvar-maxio-cok-084c94ee5`, `brvar-maxio-cokfacts-084c94ee5`: `git diff` between any two shows the plugin change under test |
| Approved by | Hamza, 14 Dec 2026 (the control and converge-on-key are the loop's own; the variant is Ali's, reviewed by Hamza) |
