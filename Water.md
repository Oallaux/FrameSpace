# Water studies

**Using Studio 3.10?** [Wakes](Wakes.md) adds moving shells, surface tension, sheet retention and separate airborne spray to Tidal. The original eight studies and measurements below describe Studio 3.9.

**Framespace Studio 3.9**　/　Edition 6　·　[Moving bodies](Exchange.md)　·　[Light and surfaces](Surface.md)　·　[Particle atlas](Atlas.md)

[![Eight water studies in two rows. Four overhead shores above four glass, pigment and shell studies.](water-studies.jpg)](water-studies.jpg)

*From left to right, one frame from each simulation. Each plate uses a neutral bed or studio stage. The circular crop is for comparison. The source painting and its geometry stay local.*

In **Ask → Library**, try **Salt Marsh** and **Low Moon** first. Watch an entire reversal. In Salt Marsh, the bright line runs along the water’s leading edge, breaks apart and drains back into the next wave. In Low Moon, follow a single reflection on a shell as the water passes in front of it.

| Study | Direction | Watch in motion |
| --- | --- | --- |
| **Salt Marsh** | Balanced surf · mineral green · daylight | Trace the narrow white channels as the water recedes. Lower Foam to see the water that carries them. |
| **Blue Estuary** | Dark bed · cold luminous foam | The breaking crest lights first. The thin trails lose their light as they age. Reduce Bioluminescence to expose the underlying current. |
| **Windward** | Shallow water · strong crosswind | Follow the edge where sand reappears through the sheet. Reverse Wind while keeping the same Fill. |
| **Fire Tide** | Warm grazing key · amber spray | Compare the gold rim of an active breaker with the red body of the water. Bring Sunlight up slowly for a change of hour. |
| **Low Moon** | One soft hull · two rigid neighbors | Follow the soft form through a collision. Increase Body density while leaving the current alone. |
| **Night Ferry** | Two elastic opals · dark pool | Watch the wake brighten near a submerged rim. Lower Current to let the tide do more of the work. |
| **Molten Arch** | Twin jets · vermilion pigment | Follow a neck as it pinches apart above the pool. Raise Viscosity to hold the fold together longer. |
| **Saffron** | Amber glass · faceted alloy | Find a sharp reflection through the rounded rim. Compare the momentum of the shells with the turning ring. |

## Direct a new look

Choose the physical event first. Decide what stays still, what moves, what is being illuminated, and what the eye should be able to follow after the first second. One clear event usually survives projection better than several unrelated effects.

### A wave climbs the work

> Send a shallow wave up my painting. Let whitewater split around the model and drain back through the low areas. Wind from the left, cold daylight and fine detail.

**Ask → Tidal surf** starts a related composition. Use **Look → Liquid → Surface → Tidal**. The camera looks straight down. Set **Ground → Painting** for the image, then **Scene → Model collision → On** for contact. Confirm the geometry label on the draft. Only **3D model** indicates that a model was found. A depth map gives approximate relief. An outline gives a much simpler silhouette.

Try **Fill .46**, **Swell .78**, **Drive .91**, **Wind −.55**, **Break line .47**, **Foam .83** and **Transmission .86**. The dry side should reveal the original painting. If the whole painting is flooded, reduce Fill first. If the return feels weak, lower the crosswind and raise Drive slightly. Change **Key position** to move the reflection across the piece without moving the obstacle.

### Light lives at the crest

> Keep this shore. Turn the sunlight down. Give the new whitewater a fine turquoise glow. Leave the quiet water nearly black.

Use a dark first color, blue-green second, turquoise third and warm white fourth. Start with **Sunlight .08** and **Bioluminescence .84**. New foam and the fastest ripples carry the strongest light. Reduce Foam and raise Bioluminescence separately to make the illuminated area smaller. Switch Ground to Night for isolation. Model collision is a separate choice.

### Three bodies share a current

> Float two soft porcelain bodies and one rigid bronze body in clear water. Let the water move them. Use 12,288 liquid samples on a dark stage.

Choose **Cinematic**, **Floating bodies → Mixed**, then **Contact bodies → Body count 3**, **Soft in mixed 2**, **Finish → Porcelain & alloy**. The third palette stop tints the alloy, the fourth tints the ceramic. Keep **Current** near .1 to isolate the effect of pressure. **Drive** moves the water. Start with **Body density .52** and **Body size 1.1**. A passing crest should change the path of a shell. Its turn should leave a wake. See [how forces pass](Exchange.md#where-forces-pass).

## What runs

| Surface | Motion and geometry | Detail and limits |
| --- | --- | --- |
| **Tidal** | A 3D FLIP/PIC solver projects velocity on a staggered grid. A separate population moves through spray, foam and bubble states. Oblique forcing drives run-up and return. | Auto or GPU. Surf detail, water level, available space and aspect set the population. The registered front surface becomes a stationary bed. There are no floating bodies or undercuts in this mode. |
| **Cinematic** | A particle liquid builds a continuous surface. Refraction bends behind that surface. Contact with optional rigid and elastic mesh shells exchanges momentum and torque. | Set Samples explicitly, up to 32,768 on GPU. Use up to eight moving shells. They require Auto or GPU. The imported painting remains stationary. Spray is a visual pass. |
| **Classic** | Earlier liquid studies retain their original surface treatment. | The Compute selector controls CPU or GPU separately. Classic CPU supports up to 6,144 samples. |

### How a Tidal frame is built

1. Sample the front of the registered relief at the artwork coordinates. Convert it to elevation. Build a signed distance volume and keep the finer field for particle contact. Without model collision, use a gently sloping mineral bed.
2. Scatter particle velocities to the grid. Add gravity, wind, return flow and vorticity. Solve pressure with red-black successive over-relaxation. Transfer velocity changes back to the particles with a small amount of averaging to control noise.
3. Project contacts on the coarse grid, then check the finer field at ridges. Reconstruct a 3D density field. Trace each viewing ray to the water or bed, retaining the surface normal and optical thickness.
4. Generate whitewater from local agitation. Separate exposed spray from submerged bubbles using the water depth. Use particle age to modulate emission. Only the visible part of the registered relief can occlude a crest.
5. Refract the painting through the moving surface. Color the light by depth and palette. Use changing normals for specular highlights and an approximate transmitted light pattern. The final highlights are screen-space estimates.

## Playback on the Mac mini

The target is the base **Mac mini M4**. Start with **Auto** and **Balanced**. Check the fps number beneath the Studio preview for ten seconds with the intended output running. Inspect the actual projection as well. If a Tidal study struggles, try Fast before changing the composition. For Cinematic, try 8,192 samples and two shells. A manually requested count stays explicit in Ask.

### Measured reference

The same relief, fill and current ran at three detail settings on an **M1 Pro**. The square render target was 1080 × 1080. Each test advanced by 1/24 second per frame before look speed scaling, warmed up for 30 frames and timed the next 70. A one-pixel read synchronized each frame. The grid includes border cells. Whitewater capacity is a limit, independent of the initial water population.

| Tidal detail | Grid | Pressure iterations | Initial particles | Whitewater capacity | Mean | P95 |
| --- | --- | ---: | ---: | ---: | ---: | ---: |
| Fast | 64 × 17 × 64 | 13 | 23,553 | 131,072 | 14.80 ms | 16 ms |
| Balanced | 84 × 22 × 84 | 18 | 77,385 | 393,216 | 18.96 ms | 21 ms |
| Fine | 110 × 29 × 110 | 26 | 209,379 | 786,432 | 28.26 ms | 31 ms |

The same harness measured **Salt Marsh** at 22.07 ms mean and 26 ms P95. **Low Moon**, with three coupled shells and 14,336 liquid samples, took 14.99 ms mean and 17 ms P95. The cinematic surface pass uses a smaller internal buffer. These measurements exclude initial setup, projector output and video encoding. M4 playback remains unmeasured.

### For implementers

The local program is **liquid3 → bloom**. The liquid node runs its own simulation and surface passes. The eight study entries contain palette, speed and bounded settings. See [instruments.json](instruments.json) for the parameter names and ranges. The engine validates incompatible combinations. A named edition study is repeatable on a given setup. An original prompt may choose a different seed, palette or motion.

[Light and surface details](Surface.md)　·　[Pressure, shells and limits](Exchange.md)　·　[Previous GPU edition](GPU.md)

