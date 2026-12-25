# GPU particle sculpture

Use **Compute → Auto** for a mixed composition. Each of the three populations can choose its own path. **GPU** requires every active population to run there. It reports a conflict if a requested profile needs the CPU. **Classic CPU** reproduces the previous solver.

## Three ways to see the change

| Study | Start here | What to watch |
| --- | --- | --- |
| **Ribbon and silt** | Group A, 360 crimson satin ribbons, figure eight, spline orbit, speed .56. B, 3,200 pale lances, twin jets, flocking, speed 1.15. C, 1,100 jade pearls, ring, vortex, speed .29. | At a crossing the ribbon should hide some lances and receive shadows from others. Freeze the pearls. The two quicker layers should continue. |
| **Gilded relief** | Load and align the model. A, 2,048 narrow alloy tubes from the model, curl .78, hold .82, contact Model, stage Painting. B, 900 graphite tiles with the same source and contact, speed .35, motion Spring. | Follow one edge at a grazing angle of light. The fine tubes should bend at a raised face, and the broad tiles should make the change in slope legible. |
| **Countercurrent** | A, 4,096 small opal crystals on a shell, speed .42, motion Shockwave. B, 1,024 thin porcelain ribbons on a wave sheet, speed .67, curl 1.15. Use a dark ground. | The pulse crosses the shell in waves. Look through a gap in the crystals for motion running across the pulse. |

Start with the counts in a study and check the actual display before raising them. At equal counts a crystal is much less expensive than a swept ribbon or tube. Light and camera both render the surface geometry. The maximum settings are capacity limits.

## What runs where

| Path | Per population | Features |
| --- | ---: | --- |
| GPU | 1–32,768 | Tubes, ribbons, pearls, crystals, tiles and lances. All ten sources, all seven motion modes, all six color modes, off or model contact. |
| CPU | 1–8,192 | All profiles. Connections and facets use exact neighboring indices. Sphere physics includes pair contacts. |

Set B or C to zero to release that population. Speed zero holds its current motion. All three share the camera and light. Each keeps a separate force, seed, history, clock and neighborhood field. A head in one population does not exert contact forces on another.

Once per population rebuild, Studio samples anchors using the same artwork coordinates and seed sequence as Classic. A 30 Hz fixed step advances XYZ position, velocity and a rotation-minimizing frame on the GPU. Tubes and ribbons retain 52 samples. Other accelerated shapes use three. Only the new slice is written to the trail atlas each tick. In normal playback Studio never reads paths back to the CPU. Rendering interpolates between samples.

GPU flocking accumulates positions and velocities on a 3D grid. Each head reads the 27 adjacent and central cells and subtracts itself before estimating local alignment, cohesion and separation. Density shading also uses the grid. These estimates can yield different flock paths and density colors from Classic. Model contact checks the registered front surface at the midpoint and end of each step. It can miss thin details and does not sweep the entire rendered tube.

## Diagnostic checks

Run `node Source/GpuPathsTests.mjs` to check command sequencing, ring addressing, independence, fallback and cleanup. For numerical checks call `gpuPathsCheck(gl)` from `Shared/web/foundry/gpuPathsCheck.js` on a fresh WebGL2 context. It compares the curl field with reference CPU steps and reads a few heads to verify path history, frame orthogonality, freezing and surface contact. The diagnostic reads data only on demand.
