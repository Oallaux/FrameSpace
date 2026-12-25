# A field of colliding spheres

Use **Sphere collisions** in Ask for a single group whose members bounce against one another and the registered scene. The renderer draws shaded spheres with their own depth, moving highlights and contact shadows. In a thin stream, track the order of two spheres before and after impact. In a dense field, look for the channel opening along a ridge.

## Three studies

| Direction | Start here | Inspect |
| --- | --- | --- |
| **Tarnished brass** | 8,192 polished spheres, scale .93, bounce .96, gravity .03. Use bronze, gold and warm ivory with the painting visible. | A glancing collision changes the direction of both bodies. The smaller one takes a greater share of the change. |
| **Frost line** | 16,384 porcelain spheres, scale 1.1, gravity .12, bounce .66. Let the lightest pigment sit close in value to the painting. | Look for a higher local concentration above a long inclined surface. Reduce gravity to disperse the band. |
| **An ember at contact** | 4,096 spheres, scale 1.15, bounce .91. Route impacts into mist and combine it with the spheres. | A short flash should appear near a contact and a separate plume should grow from that location. Use wake for continuous emission. |

Confirm that the draft reports the 3D model. A depth map supplies a single front surface. With only a matte, expect a boundary around the picture. Test the final display before increasing count. The inspector's maximum count represents capacity.

## What the GPU does

- **Compute → Auto** can use the GPU for 1–32,768 spheres. A fallback to Classic CPU preserves the count up to 8,192. **GPU** requires acceleration. A count above the chosen path’s limit produces an error.
- At reset, Studio builds the distance field from the registered artwork, places spheres in free space and uploads their initial positions, velocities and color seeds. The seeded positions agree with Classic for the shared range.
- A fixed step advances velocity and position 80 or 120 times per simulated second. The shader projects penetrations along the sampled field gradient and reflects inward motion. A second projection follows pair contact.
- Two raster passes write sphere IDs to 3D spatial bins in opposite orders. Each participant checks its own cell and 26 neighbors. The solver separates overlapping spheres and exchanges normal impulses in proportion to inverse mass. Mass scales with radius cubed. State textures feed the renderer and impact or wake passes directly.
- **Approximation.** A bin retains two IDs per step. The grid origin shifts and selection order rotates so the same particles do not stay hidden in a dense cluster. A third occupant can miss a contact in a crowded step. Simultaneous impulses, the speed cap and the sampled scene can change trajectories relative to Classic. This path targets moving fields. For a stable pile requiring complete pair enumeration, use fewer spheres and Classic, then inspect the result. Thin obstacles can disappear below grid resolution.

For collision within a population of trail heads, choose the sculpture path with sphere physics. It has a separate 8,192-head limit and does not exchange contacts with other populations.

## Diagnostics

Run `node Source/GpuSwarmTests.mjs` from the source tree for seeded placement, bin layout, scheduling, fallback and resource lifetime. Run `gpuSwarmCheck(gl)` from `Shared/web/foundry/gpuSwarmCheck.js` on a separate WebGL2 context to test the shader. It checks head-on impacts along each axis, a bounce against a raised shelf and repeatability across two frame cadences. Normal playback does not read the simulation back to the CPU.
