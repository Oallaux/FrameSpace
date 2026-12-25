# Smoke around the painting

**Direct the contact first.** A plume that reaches a sloping roof should divide and change speed at the ridge. Look for a quieter pocket behind the peak. Move the light only after the route is legible.

## Three studies

| Study | Source and motion | Starting controls | Reject the preview if… |
| --- | --- | --- | --- |
| **Kiln at dusk** | Emit from the model contours. A rising cloud rolls over the high faces and trails into the lee. | Balanced, lift 1.2, wall slip .9, swirl .74, fine structure .55, backlight .78 | Smoke occupies an unrelated box or leaves the same gaps when the model is removed. |
| **The wake** | Drive pale smoke across a solid along a shallow diagonal. Compare low and high slip from the same seed. | Fine, lift .24, wall slip .18 then .96, diffusion .02, swirl .85 | Drag changes the speed of the entire field equally or the flow crosses a continuous wall. |
| **Blue ember** | Send short bursts through a model opening. Keep the hot center compact and let cooler ash outlast it. | Fine, lift 1.35, burn rate 1.3, cooling .52, shadow depth .78, fine structure .72 | A single flat color covers both the core and the cooled edges, or all motion stops together. |

Select **High fidelity** under Transport. For model studies, connect the scene as the barrier, enable scene contact and confirm the active artwork has a registered depth source. The camera-facing atlas can hold two solid intervals per pixel. A relief provides a simpler surface. A matte alone describes the aperture. If the geometry is missing, explain that limitation before offering a model-dependent study.

## What the engine computes

1. **Transport.** A midpoint trace predicts velocity, heat, density, fuel, material markers and premultiplied pigment together. A reverse trace estimates interpolation loss. The correction is clamped per channel to eight local donors. Sampled paths stop before solid voxels, and interpolation near a wall compensates for missing donors.
2. **Movement.** Buoyancy, a coherent three-dimensional curl field and vorticity confinement shape different scales of rolling motion. Wall slip controls drag in cells neighboring a solid. Lower values slow the boundary layer. Every setting keeps stationary solid faces closed.
3. **Projection.** The solver computes divergence from flux through shared faces. It iterates a pressure equation with momentum, removes the pressure difference at each open face and reconstructs cell velocities for transport. Heat may request local expansion. The outer layer holds zero pressure to let the plume leave.
4. **Light.** Density gradients define the lit edges. A short optical-depth march toward the key governs self-shadowing. A directional scattering function lifts translucent rims. Two transported markers carry small folds. The camera integrates front to back until the visible scene depth or high opacity stops the ray.

## Cost and checks

| Detail | Square field | Pressure sweeps per substep | Extra predictor storage |
| --- | --- | --- | --- |
| Fast | 76 × 76 × 24 | 7 | 3.2 MiB |
| Balanced | 104 × 104 × 32 | 10 | 7.9 MiB |
| Fine | 132 × 132 × 42 | 14 | 16.8 MiB |

The three RGBA16F predictors allocate on first use. Projection reuses the illumination atlas. Small previews use Fast. Start at Balanced on Apple silicon and compare playback on the target display before choosing Fine. Classic remains available for existing looks.

Run `node Source/FluidTests.mjs` for a CPU reference. On its 18 × 16 × 12 fixture, ten sweeps reduced RMS face divergence from 0.2107 to 0.0108 with zero wall flux. A one-dimensional translation retained a peak of 0.718 after forty steps, compared with 0.453 for first-order transport. Both stayed within the input range. These are controlled numerical examples. They do not measure frame rate or establish conservation for every scene.

For a separate browser check, call `await fluidCheck(document.createElement('canvas').getContext('webgl2'))` from the exported module `Shared/web/foundry/fluidCheck.js`. It compiles the main volume shaders and runs the actual pressure passes on half-float textures. It reports the residual and wall flux before cell reconstruction. A second GPU check carries ink across a gap and stops it at a one-cell wall.

**Scope.** This is an Eulerian gas simulation with finite pressure iterations, a fixed-view scene atlas and approximate light scattering. Thin obstacles below voxel resolution and very fast motion can still lose detail. The field does not solve a free liquid surface, FLIP particle transfers or arbitrary moving triangle meshes.

## References

- [Notch fields](https://manual.notch.one/2026.2/en/docs/reference/nodes/fields/) and [volume rendering](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/rendering/volume-renderer/) inform the separation of source, field behavior and lighting.
- [Notch curl noise](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/affectors/curl-noise-fluid-affector/) illustrates coherent eddies. Here curl is one input to a pressure solve.
- [GPU Gems 3, chapter 30](https://developer.nvidia.com/gpugems/gpugems3/part-v-physics-simulation/chapter-30-real-time-simulation-and-rendering-3d-fluids) covers bounded high-order transport and volumetric rendering.
- [Bridson and Müller-Fischer, Fluid Simulation](https://www.cs.ubc.ca/~rbridson/fluidsimulation/fluids_notes.pdf) describes the relationship between face velocities, pressure gradients and solid boundaries.
