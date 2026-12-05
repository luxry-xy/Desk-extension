# Desk Extension

A slim pull-out paper tray that hides under a desk and rolls out when you need it.

**Website (spin the 3D model and pull the tray out):** https://luxry-xy.github.io/Desk-extension/

**Download everything:** [Desk-extension-main.zip](https://github.com/luxry-xy/Desk-extension/archive/refs/heads/main.zip)

| | |
|---|---|
| Tray (inside) | 12.5 in deep × 14.5 in wide × 1.5 in |
| Overall height | 2 in |
| Pulls out | 9.25 in |
| Closed | Fully hidden behind the desk's front edge |

## Files

| File | What it is |
|---|---|
| [`cad/paper_tray.fs`](cad/paper_tray.fs) | Onshape FeatureScript that builds the whole model. You can change the pull-out distance. |
| `cad/paper-tray.stl`, `left-rail.stl`, `right-rail.stl`, `stop-block.stl` | One mesh per part in millimetres, ready to 3D print. |
| `cad/desk-board.stl` | The desk top, for reference only. |
| `index.html` | The website, with the 3D viewer. |
| [`docs/design-log.md`](docs/design-log.md) | Each problem that came up and how it was solved. |

## How it works

Two rails screw to the underside of the desk. The tray's side lips slide in the rails' slots. A small stop block stops the tray before it pulls all the way out. To use it, pull the round handle and push it back when you're done.

See [`docs/design-log.md`](docs/design-log.md) for the full build story.
