# A surface in motion

In a **3D liquid** study choose **Surface → Cinematic**. Keep one source of motion visible while you tune the light. A crest moving across a still bronze sphere is easier to judge than a full chamber of moving shapes.

## Three lighting studies

| Aim | Start here | Check in motion |
| --- | --- | --- |
| **A glass lip over bronze** | Tide, Glass, Night, Fill .64, Drive .47, Transmission .87, Roughness .16, Foam .39, Key position −.48. Add two rigid bodies and choose Alloy. | A rim of light slides over the crest. Its reflection should cross a body before the water covers the whole body. Reduce Transmission to distinguish a submerged edge from the dry side. |
| **Lit from within** | Choose deep navy, dark teal, turquoise and pale ivory. Try a Cascade on Night, Drive .84, Foam .64, Bioluminescence .81, Roughness .22. | Wait for the two currents to turn. The fastest water should flare and leave quieter liquid behind. Reduce Foam to isolate the light carried by ripples. |
| **A suspended mirror** | Suspended drop, Quicksilver, Studio, Fill .36, Viscosity .58, Gravity .09, Foam .03. | Move Key position across the drop. Then raise Roughness from .08 to .65. A broad reflection should replace the sharpest glints without affecting the flow. |

For a mapped painting, use **Ground → Painting** and enable **Model collision**. The painted image is the background sampled by the refracted ray. Alignment matters. A depth map can supply an approximate obstacle when the model is unavailable. Use the model label in the draft to confirm which geometry is present.

## How it draws

1. **Density and motion.** Each sample contributes velocity and mass through a compact kernel to nine neighboring depth slices. A continuous density field joins nearby samples into sheets. The solver and renderer use separate grids.
2. **Depth.** Orthographic rays locate the first density crossing and accumulate an optical thickness through the water. The registered scene and nearest moving shell bound each ray. A 3D density gradient supplies the normal. A depth-aware filter smooths it, preserving folds at larger depth changes.
3. **Light.** A directional key and broad studio reflectors respond to the moving normal. Refraction bends the view of the ground and shells. Absorption depends on path length and color. A separate pass deposits light where neighboring refracted rays converge. These caustics estimate a single transmitted light path.
4. **Whitewater.** Motion and velocity differences create foam on the visible sheet. It travels with the surface and decays. Two overlapping phases carry capillary detail along the current. Fine spray uses short ballistic paths extrapolated from exposed moving samples. These droplets are a visual layer and carry no additional mass. Bioluminescence weights the most agitated regions.
5. **Playback.** Start around 12,288 samples in Auto. Check the fps indicator on the playback Mac. Extra samples can improve thin shapes but increase the cost. For a smoother, calmer silhouette, increase Viscosity before adding particles.

## Limits

The closest surface controls reflection. Multiple layers contribute to absorption but do not generate recursively traced reflections. A thin droplet below the density threshold can disappear, and intersecting sheets may merge. Foam history is stored in view space and loses continuity during occlusion. The full liquid volume continues behind a moving body. The body clips the visible ray and receives its own lighting. Classic surface rendering stays available for earlier liquid looks. Floating bodies use the cinematic surface and require the GPU solver.
