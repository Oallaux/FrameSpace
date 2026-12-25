# Wakes

**Framespace Studio 3.10**　/　Edition 7　·　[Directing](Directing.md)　·　[Contact](Hulls.md)　·　[Light](Marine.md)　·　[Water studies](Water.md)

[![Eight Studio renders in two rows, from pale porcelain in jade water to luminous green wakes on black.](wake-studies.jpg)](wake-studies.jpg)

Look just behind a shell as the current reverses. For a moment, the object and the foam can travel in opposite directions. That gap is one of the best places to see the weight of a form.

Open **Ask → Library** and choose a title. The eight plates above use a neutral circular ground. For a mapped work choose **Ask → Porcelain wake**. Check the draft for **3D model**. Set **Ground** to **Painting** and enable **Model collision** if you are adapting a library piece. Use the same alignment as the projector.

## Eight ways into the water

Read each row of the image from left to right. In the Mac package, **Wakes-Studies.html** pairs each scene with a four-second clip and its exact controls.

| Study | First impression | Direction |
| --- | --- | --- |
| **Chalk Float** | A pale elastic form in a dark jade wash | Follow the small shadow at the edge of the shell. Set Current to zero to see the tide take over. |
| **Cast Brass** | Two gold facets in warm light | Count the turns in the reflected light. Slow the crosswind before lowering the overall speed. |
| **Opal Fleet** | Seven small opals on blue-black water | Watch the spaces between adjacent wakes. Reduce Body size before adding an eighth shell. |
| **Ivory Scree** | White facets in shallow cyan surf | Keep Foam low. A brief shower of drops should lift clear of the surface and fall back through the sunlight. |
| **Broken Silver** | A pale elastic form and two hard, reflective neighbors | Compare the moving edge of the soft form with the narrow highlights on the metal. Lower roughness to see their paths more clearly. |
| **Indigo Glass** | Two soft opals in a violet pool | Spray is off. Raise the swell while watching how long the thin silver lines stay connected. |
| **Amber Crossing** | Two soft and two rigid shells in copper light | Follow a single warm glint, then change Key position. Leave the wind alone until the direction of the light feels right. |
| **Green Lanterns** | A line of metal forms cuts a luminous green wake | Follow the bright water after each form has passed. Dim Bioluminescence to find the shadow underneath. |

## Build around the painting

1. **Start with a dry feature.** Set Fill near .58, Drive near .6 and Foam near .3. Look for one exposed shoulder of the relief between waves. Lower Fill if a sheet covers the entire painting. Raise it if the floating forms come to rest on the bed.
2. **Give the wave something to turn.** Choose Tidal and Mixed. Begin with three bodies, one soft. Body density near .4 makes them easy to carry. Set Current to zero to remove the extra horizontal drive. The initial motion, gravity, pressure and surface contacts remain.
3. **Separate the edge from the mist.** Start with Surface tension .35 and Sheet retention .7. Raise retention when a thin film breaks apart too early. Use Spray to send droplets above a crest. Use Foam to control the surface and bubble population. Warm light and low foam make the falling drops easier to see.
4. **Check the contact.** Watch the front divide around a stationary ridge, then look for a change in direction behind a moving shell. Compare the same variation at two densities. Repeat with the same camera and output size.

[Directing a moving tide](Directing.md) includes follow-up prompts, exact settings and the choice between Tidal and Cinematic. [Light on a moving shell](Marine.md) covers occlusion and shading.

## What is simulated

Tidal transfers liquid marker velocities to a staggered 3D grid. Six views of each rotating or deforming shell describe the solid boundary. A blocked face contributes the shell’s normal velocity to the pressure solve. Integrating pressure on the boundary and resolving remaining particle contacts sends a load and torque back to the body. The next shell step uses that load to turn the core and compress the skin.

The coupled path reads a 128 × 7 array of four-channel values from the GPU once per fluid tick. Separate groups of eight accumulation bins per body collect pressure and residual contact. Reducing them gives six regional impulses and a torque vector per form. [Contact mechanics](Hulls.md) explains the shape and fitting limits.

Surface tension estimates curvature from the grid occupancy and applies a bounded force before projection. Sheet retention changes the velocity blend and surface reconstruction. Both are artistic approximations at grid scale. Spray uses a separate airborne state with gravity and drag. Returning droplets can feed foam. These secondary particles add no liquid mass. Foam and spray share a fixed pool with space reserved for spray when enabled.

The painting supplies a **stationary front relief**. Tidal resolves the visible height at each location. A cavity behind that front and an overhanging underside cannot fill independently. The moving solids are one to eight generated shells. Extremely thin edges, close contacts and rapid motion can show overlap. Use Cinematic for a fixed liquid sample count. Tidal sets its own count from detail, aspect, fill and available space.

## Frame budget

The deployment target is the base **Mac mini M4**. These are **Apple M1 Pro** measurements. The same three-shell run over a fixed relief used a 1080 × 1080 render target, a 24 Hz simulation timeline and a blocking pixel read per frame. After 30 warm-up frames, the test timed 70 more. It excludes the display, projector output, export and the final particle inspection.

| Surf detail | Grid | Pressure iterations | Liquid markers | Airborne at end | Mean | 95th percentile |
| --- | --- | ---: | ---: | ---: | ---: | ---: |
| Fast | 64 × 17 × 64 | 13 | 23,278 | 502 | 18.61 ms | 21 ms |
| Balanced | 84 × 22 × 84 | 18 | 85,280 | 1,041 | 22.81 ms | 25 ms |
| Fine | 110 × 29 × 110 | 26 | 225,670 | 1,505 | 32.69 ms | 36 ms |

Start with **Balanced**. Fine exceeded a 33.3 ms frame budget in the slower frames of this run. A separate Balanced scene with eight rigid shells averaged 29.67 ms and reached 34 ms at the 95th percentile. Check the frame-rate button under the Studio preview with the intended output running. Switch to Fast before sacrificing the timing of the piece.

## Repeatability

A separate test set Current to zero, kept the water and initial variation unchanged and compared shell density .36 with 1.30. After 182 ticks, both shell positions and liquid marker positions differed. Repeating .36 on the same machine reproduced the sampled shell and marker arrays exactly. All 220,842 liquid markers remained live in each run. This check does not establish determinism across different GPUs.

The spray-only run ended with 3,967 airborne particles and zero foam or bubbles. The foam-only run ended with 340,582 foam or bubble particles and zero ballistic drops. These were separate compositions. Their counts verify isolation of the two controls.
