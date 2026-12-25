# Water and moving shells

Use Studio 3.9 on an Apple silicon Mac. In a liquid look, choose **Floating bodies**. Start with two bodies and use **Auto** or **GPU**. The Classic CPU solver handles liquid and bodies separately. The paired solution requires GPU liquid. The Mac mini M4 is the target for playback. Verify the actual display and workload with the Studio fps check.

## Watch one interaction at a time

| Study | Set the scene | What to look for |
| --- | --- | --- |
| **Loaded waterline** | Tide, Fill .85, Gravity .9, Drive .34, Viscosity .26. Two rigid bodies. Body size 1.06, Body density .45, Current .08. | Watch the first descent, then the waterline during a reversal. Raise density to 1.52. The same shells carry more inertia and sit lower in the water. |
| **An elastic hull** | Three mixed bodies, one soft, smooth topology, Body density .56, Flexibility .89. Choose Porcelain & alloy and a dark stage. | Follow the surface closest to a moving crest. A load compresses the soft skin. A hard neighbor takes the impulse as translation and spin. |
| **Crossing a ridge** | Tide, three rigid faceted bodies, Fill .72, Drive .52, Current .13. Set Ground to Painting and Model collision to On. | Choose an aligned model. Watch a raised edge redirect water and deflect a shell. Increase friction for a stronger transfer of tangential motion. |

For an unambiguous check, use a single shell and set Current to zero. Watch the liquid push it. Move the tide with Drive. Under identical controls, reset with a different Body density and compare the water as well as the shell. If the surface is hard to read, lower the count of bodies before raising the liquid sample count.

## Where forces pass

1. The existing shell solver advances two mesh substeps for each 1/60 second liquid step. It handles body contact, gravity, spin, collisions with the registered artwork and radial skin dynamics.
2. Studio rasterizes the moving triangles from six directions around each body. Each 64 × 64 tile stores depth and the current surface normal. These are the same deformed vertices that appear in the render.
3. Nearby liquid samples query the shell from the dominant axis. Penetration projects the sample out of the shell. The contact velocity includes translation and spin. A tangential impulse entrains a thin layer of liquid, and a pressure estimate on the wet underside supports the shell against gravity. After projection, the registered artwork has priority in narrow gaps.
4. The GPU accumulates the opposite change of momentum in six directional patches and a torque sum for each body. A small 8 × 7 RGBA reduction returns to the mesh solver each coupled tick. The CPU applies the loads on the next substep. Translation scales with inverse mass, spin with inverse inertia, and localized loads drive the soft skin. The full particle cloud stays on the GPU during playback.

## Limits

The current moving shapes are round or faceted Studio shells, up to eight, with rigid, elastic or mixed dynamics. The imported artwork remains stationary. Each particle resolves the closest active surface in a step. The six projections approximate a closed shell, so thin gaps, grazing contacts and very small bodies are approximate. Pressure uses a local immersed-boundary estimate. Buoyancy depends on resolution, fill and drive. Speed and impulse caps protect the solver at low sample counts. This is intended for visual simulation. It is unsuitable for estimating physical loads or measuring displaced volume.

For diagnostics, run `node Source/ExchangeTests.mjs`. The on-device `gpuExchangeCheck(gl)` probe compares equal elapsed times, checks clearance, and compares liquid and shell motion at two body densities.
