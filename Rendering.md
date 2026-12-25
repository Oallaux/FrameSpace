# Framespace · The shape of motion

*11 ways to draw a simulation · 12 ways to reveal its structure*

A flock turning into the light can read as loose pollen, a mesh tearing along a seam or the raised grain of a bronze casting. **Choose the visible material before styling the light.** Keep the model, simulation seed and camera constant while comparing renderers. That makes the contribution of each choice easy to see.

These are original art directions informed by the [Notch 2026.2 particle reference](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/). The linked names identify reference techniques. Check the current Framespace engine for supported controls before composing a look. When a necessary operation is missing, name it and label any approximation. The suggested controls and checks below are design targets.

## Listen for the visual promise

| What the artist says | Preserve | Build and verify |
| --- | --- | --- |
| “Pack the relief with thousands of bouncing marbles” | Population, solid form, mutual and model contact | Simulate at least 2,000 distinct bodies for an unspecified plural of thousands. Draw spheres at their collision radii. Log active bodies and contacts with other bodies and with the asset separately. Inspect an impact in slow motion. |
| “Give the marbles solid tails that twist in the flow” | Existing subjects and contacts, new flow and path geometry | Keep identities through the edit. Apply a spatially coherent curl field, store ordered 3D samples and sweep each path. Inspect a crossing with heads and bloom hidden. |
| “Smoke pools behind the peaks” | An identifiable source, obstacle, wake and viewpoint | Transform the actual mesh into simulation space. Exclude its solid interior, divert velocity along the flanks and integrate visible density to the nearest opaque surface. Move one peak and verify the wake changes. |
| “Make my painting come apart” | A recognizable source and the order of its release | Sample colour on the painting, peel the leading edge away and leave the last third anchored. Reverse the release to test registration. |
| “Another direction” | Every stated subject, count, motion and material constraint | Change an unconstrained relationship, such as where a wave begins or how bands intersect. Check the new silhouette at thumbnail size before changing palette. |

## Read the example images

The reference studies make useful pairs. The same high-density silhouette breaks into square steps in the matrix example, distinct specks in the point example and overlapping shaded beads in point geometry. The line connections make a mass of short rods. Trails make parallel curved bundles with readable ends. Distinguish those structures in a still frame before judging the animation.

In the shading examples, a stream carries a gradual tint along its length, a separate distance study picks out a central band, and the noise study breaks the colour into islands. All three can start from identical motion. Hold the motion fixed and change just the driver to see whether the direction survives.

## Three studies to build first

### The porcelain undertow

Start two tight groups of seeds beside a ridge of the selected model. Give the broadest curl a wavelength comparable to the ridge width, then add a second field at one quarter the wavelength and one fifth the strength. Keep neighbouring paths close enough to turn as a sheaf. Preserve a quiet opening inside the bend.

For a starting study, capture 32 positions over roughly a second per path. Subdivide turns until the silhouette loses its corners. Carry the tube frame along the tangent without flipping it, cap the ends and use a broad warm key with a dim cool fill. Let a few strands leave the bundle. A shadow inside the fold should show which layer is above. Clear gaps at respawn. If a trail cuts through a ridge, check the swept radius and intervening samples.

### A tide of seeds

Divide the requested population into a dense slow shelf and a faster returning stream. Use the same sphere radius for rendering and collision. Place the stream just above a saddle so impacts redirect part of it into the shelf. Add colour by speed to reveal energy transfer. Preserve bare areas of the painting between waves.

Compare two passes with one seed. Disable mutual collision in one pass. The active version should build a thicker shelf and exchange momentum at individual contacts. If playback is slow, reduce geometry detail and shadow cost first. Disclose any reduction in simulated count.

### A cloud cut by stone

Feed a plume from a short stretch of shoreline. Fit the density grid around the source, obstacle and downstream drift with enough empty margin for dissipation. Transport density around the moving silhouette, taper at the open boundary and keep the black interior of the rock free of smoke. Place a low light across the split so the two lobes reunite in shadow.

Disable the model while holding the seed and source fixed. The plume should cross the place where it previously split. A rectangular void that survives this test points to an incorrect obstacle or grid mask. If the only available input is a depth image, identify the result as a view-dependent approximation.

## Rendering

Choose the representation that carries the main idea. Use a second representation only when it adds information, such as a sparse set of heads marking the direction of travel along a tube.

### [Dot Matrix Renderer](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/rendering/dot-matrix-renderer/) · Night ferry

A fixed grid quantizes the projected positions. Cell pitch controls the smallest readable detail.

Let a shoal of apricot squares turn beneath the horizon. Keep the grid still, leave a single dark cell between banks and reveal the turn through changes in occupancy.

**Check** — Pan by half a cell. The shoal should step across an unwavering grid.

### [Geometry Connection Renderer](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/rendering/geometry-connection-renderer/) · Paper quarry

Connected particles can define faces and edges. The connection rule determines where a continuous surface can tear.

Grow an ochre canopy across two curling fronts. Triangulate local neighbours, discard long edges and show a pale underside as the canopy folds.

**Check** — Separate the fronts. No triangle should stretch across the channel that opens.

### [Gradient 2D Renderer](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/rendering/gradient-2d-renderer/) · Dusk press

Each projected particle anchors a colour in a continuous two-dimensional field.

Move three pigment sources at different depths and project their colours into a wash. Let indigo hold most of the frame while a thin seam of persimmon presses into pale grey.

**Check** — Freeze the motion and move one anchor. The blend should travel with it, with no additional flecks.

### [Line Connection Renderer](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/rendering/line-connection-renderer/) · Frost bridge

Short links form between nearby moving particles. Briefly retaining each pair steadies the lattice.

Weave a silver frost line between two swarms. Start with three neighbours per particle, give links a slight bevel and fade broken bonds over several frames.

**Check** — Split the swarms. Links at the divide must break cleanly while the undisturbed lace holds still.

### [Line Renderer](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/rendering/line-renderer/) · Solar harp

A line joins two current endpoints. An explicit anchor gives the entire fan a common origin.

Pin fine brass wires to one summit and let their far ends sweep a tilted oval. Leave a wide gap at the top of the fan so the painting remains legible.

**Check** — Move the summit. Every root follows on the same frame and straight spans remain taut.

### [Particles To Point Geometry](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/rendering/particles-to-point-geometry/) · Seed vault

A sphere at each centre gives particles a curved surface, depth and a physical scale. Contact forces require a separate simulation.

Roll a dense tide of porcelain beads over a ridge. Keep most radii within 15% of the median, pick out a few umber beads and rake one large light across the pile.

**Check** — Pause on a pile. The near row hides the far row. Scrub a collision and check that both trajectories change.

### [Point Renderer](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/rendering/point-renderer/) · Pollen hour

A small image or disc at each position preserves separation and makes a sparse population economical to draw.

Shed pale pollen from one illuminated edge. Put a few broad, soft flecks close to the lens and keep the far cloud fine enough to describe the draft.

**Check** — Turn off glow. Individual grains and a quiet opening in the cloud must survive.

### [Render Particles To Surfaces](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/rendering/render-particles-to-surfaces/) · Wet stone

Nearby particles contribute marks on the receiving geometry. Distance to that surface controls the footprint.

Run a narrow shower across a faceted stone. Let copper stipples brighten at contact, stretch over sloping faces and fade when the droplets lift.

**Check** — Rotate the receiver. The stipple follows the faces and vanishes where the droplets miss.

### [Soft Ball Renderer](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/rendering/soft-ball-renderer/) · Breathing fruit

Soft spheres deform at contacts. Flattened seams and gradual recovery reveal pressure.

Compress a family of plum and blush lobes through a narrow throat. Stagger their sizes, keep a dark crease between neighbours and slow the rebound.

**Check** — Watch one pair through contact. The flattened patch grows, relaxes, then disappears on separation.

### [Trail Renderer](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/rendering/trail-renderer/) · Kiln current

A trail stores successive positions of one particle. Sweeping a round cross-section along those samples gives the trail a solid profile.

Gather close seeds into bundles. Let broad curl fold them back over a ridge, sweep ivory tubes with rounded tips and light the inside of the loop obliquely. Clear history at respawn.

**Check** — Hide the heads and orbit. Continuous curved strands should occlude one another and retain thickness through the bend.

### [Volume Renderer](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/rendering/volume-renderer/) · Strait of ash

Reconstruct a three-dimensional density field from the particles. Integrating extinction along the view ray makes overlapping folds look deeper.

Breathe ash from the waterline into a saddle in the model. Split the flow around its two walls, reconnect it downstream and let grazed edges catch a narrow amber light.

**Check** — Turn the camera across the saddle. Inspect both sides for density inside solids, opaque box faces and abrupt slice boundaries.

## Shading

Choose one dominant signal and hold the others steady. Change that signal in isolation to check that its effect can be read. The two displacement studies alter position, so check them in profile.

### [Attribute Shading](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/shading/attribute-shading/) · Copper flash

A measured particle property drives a colour ramp. Choose a useful range from the observed distribution.

Turn the fastest tenth of a slate shoal to hot copper as it whips past a promontory. Smooth the threshold over several frames to keep the glint coherent.

**Check** — Slow the current locally. The glint should drain from that patch.

### [Density Shading](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/shading/density-shading/) · Ink well

Local concentration gives the centre of a cluster and its sparse fringe different values. Kernel size sets the scale of the transition.

Push two milk-white drifts together. Let pooled pigment deepen to midnight blue over a neighbourhood about three bead diameters wide.

**Check** — Double the separation in depth while keeping the camera alignment. Two overlapping projections alone must leave the colour unchanged from separate drifts.

### [Displace To Shape](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/shading/displace-to-shape/) · Peel

Blending free positions towards a primitive surface changes the silhouette. A projection alone supplies no collision response.

Collect a flock on a tilted shell. Tighten the lower hemisphere first, leave the crown ragged and release the skin in a single spiral.

**Check** — Orbit halfway through the gathering. Both the far and near arcs must describe the same shell.

### [Distance Shading](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/shading/distance-shading/) · Sounding line

Distance to a reference point or shape drives a band of colour with a controlled falloff.

Send a pale green contour along the relief. Keep the band two particle diameters wide, with a dark blue shoulder on the side facing the open water.

**Check** — Slide the reference across a frozen cloud. Only particles within reach should change.

### [Image Displacement](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/shading/image-displacement/) · Blind emboss

Image samples can offset particle positions. The mapping and displacement axis establish where the relief sits.

Sample the painting in its own coordinates. Lift chalk strokes along the surface normal and let dark strokes sink, limiting travel to a fraction of the narrowest ridge.

**Check** — Inspect the edge in profile. A flat input produces uniform height and a ramp produces a slope.

### [Image Shading](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/shading/image-shading/) · Pigment theft

Image coordinates assign source colour to particles. Sampling once at birth and sampling every frame tell different stories.

Take pigment from a vermilion brushstroke at birth and carry it into pale air. Keep a strip of the source exposed for comparison.

**Check** — Track a single fleck into a differently coloured region. It must retain its original pigment.

### [Keyed Colour](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/shading/keyed-colour/) · Two exposures

Evaluate a colour animation with time measured from each birth. Uneven spacing between keys sets the rhythm.

Give every spark a brief lemon flash, a dark interval and a weaker rose afterglow exactly half a second after birth. Stagger the births.

**Check** — Compare sparks born a beat apart. Their second flashes should keep the same separation.

### [Life Colour Shading](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/shading/life-colour-shading/) · Cooling glass

Normalized particle age indexes a colour and opacity gradient. The same progression stretches over different lifetimes.

Start with a pearl glint, hold amber through the middle half of life, then sink through wine into transparency. Let the older edge of the stream disappear first.

**Check** — Double one lifetime. Its midpoint hue now arrives twice as late.

### [Lighting](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/shading/lighting/) · Lantern pass

Light distance and surface orientation influence brightness. Occlusion between particles needs an additional shadow calculation.

Move a small amber source beneath a suspended shoal. Use a broad cool fill above and let only the lowest bellies flare as the lantern passes.

**Check** — Freeze the shoal and move the lamp. The lit patch must cross stationary particles.

### [Noise Shading](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/shading/noise-shading/) · Malachite

A continuous noise field varies colour in space. Its wavelength sets the size of patches shared by neighbours.

Vein a pale swarm with broad moss-green islands and a second much finer trace of iron. Drift both scales together in the model’s local coordinates.

**Check** — Freeze the noise clock and turn the model. The islands remain attached while the camera moves.

### [Volume Shadow Shading](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/shading/volume-shadow-shading/) · Blue eclipse

Density accumulated towards a light attenuates illumination inside a cloud. A second dense layer can cast a shadow into the first.

Backlight two curtains of chalk dust. Push one in front of the other and let the crossing develop a deep cobalt fold. Preserve a hairline of silver at the edge.

**Check** — Move the front curtain sideways. Its shadow should slide off the second even with the camera held fixed.

### [Voxel Cone Shading](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/shading/voxel-cone-shading/) · Felt cavern

A cone samples a widening region of voxel data to estimate soft occlusion through a partially transparent cloud. Resolution depends on the volume covered.

Fit the grid around a porous arch of rust-coloured fibres. Keep the lip sharply lit and let the underside grade slowly into plum as the canopy thickens.

**Check** — Thin the canopy and inspect the hollow. Light should return gradually without cubic steps or a visible grid edge.
