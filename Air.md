# Atmospheres

**Studio 3.11**　/　Edition 8　·　[Source placement](Vents.md)　·　[Mesh contact](Geometry.md)　·　[Directing light](Atmosphere.md)　·　[All instruments](instruments.json)

Start with **Ask → Sculpted smoke** on a registered model. Restart once. Watch the first wisp leave the contour. Now try **Light shafts**. Look for the change of origin, the shadow of the object and the darker sky between two bands of light. Those are three separate decisions the engine needs to make.

## Eight studies in open air

[![Ivory smoke, pulsed fire, mineral mist and violet dye above amber flame, blue cloud, copper smoke and gold cloud](air-studies.jpg)](air-studies.jpg)

Read left to right across each row. Choose a title in **Ask → Library**, or ask for it by name. The plate shows direct renders on a blank circular stage. The neutral studies use procedural sources so their shapes are easy to compare. The two Ask buttons above use the geometry in your project.

| Study | How to build it | What to watch |
| --- | --- | --- |
| **Alabaster Drift** | Two jets of smoke, curl noise, a warm key at −64° and high erosion. | The thin lit edge should turn over a dense, cooler fold. Lower erosion and watch the same large turn. |
| **Solar Flare** | A small sphere releases a pulse of fuel into a sideways vortex. Let it cool between pulses. | Follow the brightest point as a separate tongue curls out of the previous cloud. |
| **Cenote** | Particles carry the source into the field. The cloud and single grains share a curl current. | Follow one grain out of the turquoise bank. Change particle life before changing density. |
| **Iris Bath** | An orbit lays down colored material. Use a slower curl, low lift and a little diffusion. | Watch the pale pools join, then separate at their violet edges. |
| **Banked Coals** | Two jets feed a continuous flame. Keep cooling near the middle of its range. | The hot roots stay close to the source. A cooler plume stretches farther. Compare with Solar Flare. |
| **Monsoon Blue** | Give a round cloud source strong curl and low lift. Light it from the right at 76° with shafts at 47%. | The cloud should cut into the light. Turn shafts off and follow the same silhouette. |
| **Kiln Wash** | Push outward from a compact source. Use front light, deep shadows and 88% erosion. | Follow the breaking edge of the copper mass. Keep the center dense while you adjust the edge. |
| **Cirrus Gold** | Bend two jets to one side with a vortex. Use high drag and hold diffusion low. | Watch the upper lip fray as it drifts across the darker ground. |

## Directing a new composition

1. **Place the source.** Ask where the first frame of motion belongs. A contour, the foot of a sculpture, a drawing and a cluster of moving particles need different emission maps. For model-bound smoke, check the installed geometry first.
2. **Choose the obstacle separately.** A line drawing may release smoke that flows around an OBJ. Feed `lines` to the emission input and the registered `scene` to the obstacle input of a `barrier`. For a model source, replace `lines` with `vents`. Feed the current and obstacle into the barrier in that order. Connect the barrier to the gas velocity input.
3. **Choose the material.** Smoke carries density. A cloud expands as it rises. Particle mist deposits material along paths. Flame releases heat continuously, while pyro pulses. Color flow carries pigment. Pick the process before the palette.
4. **Design one large motion.** Choose curl for rolling folds, wind for a sweep, a vortex for a turn or a shockwave for expansion. Give the dominant form a quieter region to move into. Raise fine structure only after the motion reads at thumbnail size.
5. **Light the empty space.** Place the key across a ridge. Use shadow depth to separate the near and far folds. Add a little light through the gaps, then decide whether the silhouette of the painting still reads. Keep drawing alignment, emission, variation and timing fixed for a lighting-only revision.

For a concrete graph and examples of follow-up edits, see [Directing smoke with light](Atmosphere.md). A model-bound request must keep the source connected to the gas. Inserting a flat image operation between vents and gas loses the source depth.

## What Deep changes

The velocity solver transports smoke, heat, fuel and pigment through a pressure-projected 3D field. The imported mesh becomes [occupied cells](Geometry.md) and the [emission map](Vents.md) places new material on the air side of the visible surface. Fine openings can close. The model remains fixed.

Two staggered displacement fields carry the small optical folds with the flow. Each resets when its contribution reaches zero. **Erosion** changes that detail in the rendered density. **Fine structure** also affects the simulated current. **Vent width** spreads the source around its registered sites.

The light pass traces through density and solid cells. The outer matte confines motion and stays transparent to the key. The key sits inside the far clipping face, so the final 2.6% of the grid cannot cast shadows. Direct light uses a small spatial filter. An approximate local scatter and sky fill keep detail visible behind bright edges. The camera accumulates color and transmission up to the nearest visible surface. **Anisotropy** sets the directional response. **Light shafts** introduces a shaped beam, interrupted by the same gas and geometry. This is a real-time lighting approximation with a fixed camera.

## Playback budget

Start at **Balanced** on the target Mac mini M4. Measure with the actual projector resolution, output and transitions running. Click the frame-rate readout to check the active grid and mesh mode. Choose Fast if the high end of the frame times misses the show budget. Fine is useful when a silhouette needs the extra depth samples. Small draft previews use Fast.

| Detail | Square fluid grid | Long edge of gas pass, maximum | Mean on M1 Pro | 95th percentile |
| --- | --- | --- | --- | --- |
| Fast | 76 × 76 × 24 | 544 px | 11.99 ms | 15 ms |
| Balanced | 104 × 104 × 32 | 800 px | 14.28 ms | 16 ms |
| Fine | 132 × 132 × 42 | 1080 px | 21.66 ms | 24 ms |

Studio diagnostic run at **1080 × 1080** with the same static mesh, contour emission, key and curl field. Each row measures 180 frames after 30 warm-up frames, advancing the simulation by 1/24 s and reading one pixel per frame to wait for rendering. The figures include Studio composition and readback. They exclude startup, mesh baking, projection output and transitions. A 70-frame run of the same build measured 14.36 ms on Balanced. An earlier lighting build measured 40.03 ms under different run conditions. The difference cannot be attributed to the lighting change alone. These runs give no M4 frame-rate guarantee.

The longer Balanced test found material in 30 of 32 slices, counting slices with more than 0.1% of the total density. The sampled solid cells had zero density and velocity. A separate synthetic wall test stopped a trace at the wall and admitted it through an opening. These checks test contact at grid resolution. A narrow passage still needs inspection on the artwork.

[Back to the library](README.md)　·　[Wakes](Wakes.md)　·　[Particle sculpture](Atlas.md)
