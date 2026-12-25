# A tide, a dent, a current

**Framespace Studio 3.7**　/　Edition 4　/　[Three populations](Populations.md)　·　[Shell contact](Contact.md)　·　[Smoke](Fluid.md)　·　[Particle atlas](Atlas.md)

Ask for **Counterpoint**. Follow the green ring through the red folds. At the crossing, a bead should disappear, travel behind the ribbon and emerge on the other side. Now ask **Freeze group B**. The ribbon should keep moving, passing in front of stationary beads.

![Sixteen real Framespace frames. Four rows show intertwined structures, liquid surfaces, contact shells and transported smoke.](kinetic-studies.jpg)

The studies run from left to right in each row. Each frame comes from a running simulation. These plates use neutral stages to isolate the movement. For contact with the painting use the prompts below.

| Frame | Ask for | Start here | Change one thing |
| --- | --- | --- | --- |
| A1 | **Counterpoint** | 68 red ribbons, 510 jade beads and 170 ivory lances | Slow C until a single lance remains visible across a whole fold. |
| A2 | **The Gilded Seam** | 1,270 plates and 1,250 flocking lances | Lower the return of B. Watch the opening widen before the plates turn back. |
| A3 | **Polar Lace** | 2,590 proximity links under a shell of 945 shards | Reduce the width of B until gaps reveal the connections. |
| A4 | **Pinwheel** | 123 folded bands and 1,690 gold beads | Hold the rosette still. The small beads should continue circulating. |
| B1 | **Silver Tide** | 2,890 samples, tide, viscosity .21 | Reduce gravity until the leading edge nearly hangs at the top of the stroke. |
| B2 | **Lacquer Spring** | 3,010 samples in a recirculating fountain | Thicken the liquid. The streams should hang together longer before turning. |
| B3 | **Tidal Lens** | A shallow glass ring of 2,480 samples | Reduce Fill. The opening should stay visible through more of the orbit. |
| B4 | **Blue Mercury** | A suspended metallic drop, viscosity .76 | Lower viscosity and watch the secondary lobe overshoot. |
| C1 | **Carillon** | Four soft and four rigid shells, separated by finish | Set Current to zero and compare rebounds as the ensemble settles. |
| C2 | **Fallen Glass** | Eight faceted alloy bodies | Increase friction. Follow a highlight to see the change in spin. |
| C3 | **Soft Stone** | Six opal shells with high flexibility | Reduce flexibility and watch the contact patch shrink. |
| C4 | **Matchlight** | Seven shells feed a smoke field through impacts | Replace impacts with wake. Compare brief bursts with continuous injection. |
| D1 | **Evening Stratus** | Two jets, a curl field and grazing light | Turn down the lift to separate the two inlets from the merged canopy. |
| D2 | **Night Bloom** | Hot gas from a moving sphere, vortex and cooling | Increase cooling. The white core should shrink before the outer smoke. |
| D3 | **Iris Milk** | An orbiting source steeps a low-lift volume in pigment | Reduce pigment, keeping velocity unchanged. |
| D4 | **Azimuth** | Pulsed jets deposit density along particle paths | Shorten Particle life to draw the visible front closer to its source. |

## Direct a piece from the painting

**First, decide where the motion lives.** Use the active OBJ or STL for a registered obstacle. Check the geometry label on the draft. A depth map supplies a single front surface. An outline can only describe the aperture. Geometry can only be as accurate as the alignment between artwork and model.

> Invent volumetric smoke flowing around the model in this painting. Use the contours as vents and a slow curl noise fluid affector.

Keep the source and obstacle separate. Vents sample the model. A curl field connects to the first input of a barrier and the scene to its second input. Feed vents and the barrier into volume. Set Model vents to Contours and choose High fidelity. Watch one plume at the crest and another in the lee. Reject a primitive box, an unattached sphere or an unbroken density sheet across the solid.

> Invent three soft bodies and two rigid bodies bouncing against the model in my painting. Use porcelain and bronze.

Use mixed, Mesh, five bodies and three soft. Set ground to Painting, Model collision to On, finish to Porcelain & alloy. Keep glow below .07 and leave out smoke on the first pass. A soft contact shortens the leading spokes. A hard contact changes angular velocity. Change the slope in a test asset and check where the bodies come to rest.

> Invent a 3D liquid silver tide sloshing against the model in this painting, 2,048 samples.

Use liquid3 followed by a low bloom. Set the finish to Quicksilver, ground to Painting and Model collision to On. Start at .40 fill, .20 viscosity, .85 drive and three density passes. Observe a full reversal. If the volume covers the subject, lower Fill before raising transmission. For a pool of color use Pigment. For a lens use Glass and choose a background with a clear edge to refract.

## How the liquid moves

The solver keeps **256–6,144 moving samples** in three dimensions. Fill changes their spacing and approximate occupied volume. A cell index gathers nearby samples. The solver predicts motion, projects excess density over 2–5 passes, applies short-range cohesion, clips to the scene distance field and blends velocities with neighbors. Each fixed step represents 1/60 of a second. Catch-up stops at four steps per draw. Density constraints resist compression. Count stays fixed while reconstructed volume can drift.

The renderer finds the front surface and accumulates thickness in separate passes. Two pairs of depth-aware filters smooth the surface. A local normal bends the sampled background and catches the studio reflections. Thin streams can break into beads. Refraction is in screen space. The solver uses a single fixed view of the artwork and has no two-way exchange with moving shells. No FLIP, force-based SPH or ocean wave solver runs in this path.

For the underlying techniques, see Macklin and Müller’s [Position Based Fluids](https://mmacklin.com/pbf_sig_preprint.pdf), the [screen-space fluid rendering notes](https://developer.download.nvidia.com/tools/docs/Fluid_Rendering_Alice.pdf) and the [Notch particle reference](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/). The Framespace controls and rendered studies here are original.

## Choose a budget

Short diagnostic run on an Apple M1 Pro. Each case used a 1,080 × 1,080 target, a simulated 1/24 second per draw, 30 warm-up frames and 40 timed frames with readback. Internal resolution varies by renderer. The last column estimates a slow frame in this run. It is the sorted sample at index 38 of 40. These timings exclude the full projector chain.

| Scene | Mean time | Slow frame |
| --- | ---: | ---: |
| Ribbons, pearls and lances · 748 heads | 12.07 ms | 16 ms |
| Same profiles · 6,144 heads | 17.55 ms | 22 ms |
| Same profiles · 24,576 heads | 33.90 ms | 46 ms |
| Eight mixed bodies on the model | 12.53 ms | 17 ms |
| Liquid · 2,048 samples, five passes | 19.50 ms | 23 ms |
| Liquid · 6,144 samples, five passes | 35.65 ms | 42 ms |
| Model smoke · Fast | 11.30 ms | 15 ms |
| Model smoke · Balanced | 11.80 ms | 14 ms |
| Model smoke · Fine | 15.78 ms | 18 ms |
| Eight mixed bodies emitting smoke · Fine | 17.25 ms | 20 ms |

A 60 Hz display gives each frame about 16.7 ms. Leave room for the output, the underlayer and the installation. Start with Balanced smoke, 2,048 liquid samples or a few hundred sweeping paths. Ask before changing a specified population. Reduce unrequested detail first. Three groups can each hold 8,192 heads, with a shared light and depth buffer. Members in different groups can pass through one another. Use one sphere group for pair contact. The largest settings here are stress cases.

## Checks behind the frames

- **Gas** · In the GPU wall fixture, RMS face divergence went from .2106 to .0108. A dye probe read zero across the closed section and one through the opening.
- **Contact** · A ledge moved by .100 of the painting height shifted the resting shell by .101. The field stores up to two depth intervals per pixel. Small details can disappear in the grid. Moving objects are radial shells with approximate pair contact.
- **Liquid** · Over 40 sampled steps with 2,048 samples, mean excess density fell from 1.54% before the first correction to .88% entering the third. A second test moved a shelf and verified the liquid moved with it.
- **Direction** · A live request created 90 crimson ribbons and 420 jade pearls. The next request set B to Still. A separate automated check injected a change of count, speed and global palette into the proposed edit and verified that the only saved change was B’s speed.

The [inventory](instruments.json) lists operator IDs and ranges. The [signed studies](catalog-v1.json) provide editable values. Only the installed engine executes the reviewed graphs. The [reference map](Atlas.md#reference-map) distinguishes direct behavior, approximations and open work.
