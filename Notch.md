[Framespace](README.md)   /   [Studies](Studies.md)   /   [Build guides](Experiments.md)   /   [Index](techniques-v1.json)

# Notch · particle composition

20 references. **Try** opens a related Studio study. Each experiment describes further work for a renderer.

## Build two currents in Studio 3.2

Particle Loom is a separate Mac renderer. The signed study update for 3.1 does not install it. Start with Pelagic Lace, set the two sources to SVG edges and Rain, and use the share slider to give the rain a quarter of the pool. Set Local forces to Second. The line attraction, pressure and waves now shape the falling stream while the other particles share its moving current. Switch Color by to Speed and draw as Streaks to see where the current accelerates.

Particle Loom shares velocity and crowd density through a 2D grid. It approximates local alignment and repulsion. The fluid solvers, mesh collisions and open node graph below remain separate research targets.

## Contents

- [Shared and separate currents](Notch.md#notch-emitter-scope) · Manual
- [Synchronized particle playback](Notch.md#notch-projection-sync) · Manual
- [Bounds that follow the swarm](Notch.md#notch-tracking-domain) · Manual
- [Sparks at contact](Notch.md#notch-impact-births) · Manual
- [Emission aligned to the painting](Notch.md#notch-registered-births) · Manual
- [Outward strokes from a path](Notch.md#notch-outward-stitches) · Manual
- [Wakes of independent sparks](Notch.md#notch-secondary-wakes) · Manual
- [A filled shape at rest](Notch.md#notch-volume-seeding) · Manual
- [Speed-sensitive forces](Notch.md#notch-speed-mask) · Manual
- [Forces painted onto relief](Notch.md#notch-surface-mask) · Manual
- [Cohesive liquid beads](Notch.md#notch-liquid-cohesion) · Manual
- [Settling water in a vessel](Notch.md#notch-settling-water) · Manual
- [Collisions against a mapped relief](Notch.md#notch-rigid-relief) · Manual
- [Staggered wave fronts](Notch.md#notch-staggered-fronts) · Manual
- [Local eddies around a pulse](Notch.md#notch-local-eddies) · Manual
- [Color picked up in motion](Notch.md#notch-travelling-color) · Manual
- [Light gathered by density](Notch.md#notch-crowd-glow) · Manual
- [Trails that remember a turn](Notch.md#notch-time-ribbons) · Manual
- [Temporary lace between points](Notch.md#notch-temporary-lace) · Manual
- [Light at the surface](Notch.md#notch-contact-marks) · Manual

<a id="notch-emitter-scope"></a>

## Shared and separate currents

A Particle Root shares one pool across emitters, and the placement of an affector determines whether it reaches all emitters or only one branch.

**Artist experiment**  
Give two ink streams separate colors but one FLIP current so they curl around each other, then release the gold stream from the flow.

**Implementation**  
Place Fluid FLIP Affector on the root for shared motion or under one emitter for isolation. Budget the pool for both streams at peak overlap.

**Try** [Lantern Drift](Studies.md#lantern-drift)  
**Related looks** Atelier · Tidal  
**Source** [Particles](https://manual.notch.one/2026.1/en/docs/reference/nodes/particles/) · Notch Manual  
*notch · flip · routing · emitters · pressure*

[Back to contents](#contents)

---

<a id="notch-projection-sync"></a>

## Synchronized particle playback

Deterministic mode on Particle Root locks seeds and processing order to help matching systems reproduce particle motion.

**Artist experiment**  
Let one flock of tiny lanterns cross two overlapping projections without splitting into a double image at the seam.

**Implementation**  
Match playback time, frame rate and inputs on both machines. Test the extra processing cost with the busiest cue running.

**Try** [Pollen Atlas](Studies.md#pollen)  
**Related looks** Phosphor · Atelier  
**Source** [Particle Root](https://manual.notch.one/2026.1/en/docs/reference/nodes/particles/particle-root/) · Notch Manual  
*notch · deterministic · timing · projector · repeatability*

[Back to contents](#contents)

---

<a id="notch-tracking-domain"></a>

## Bounds that follow the swarm

Particle Bounding Box estimates the occupied space of a Particle Root and can smooth its center and size across frames.

**Artist experiment**  
Move a small zone of rippling air with a migrating cluster of points while the rest of the painting stays still.

**Implementation**  
Feed Particle Bounding Box into the bounds of a 3D field. Allow extra room for fast particles because the measurement arrives several frames late.

**Try** [Kiln Breath](Studies.md#kiln-breath)  
**Related looks** Smoke · Atelier  
**Source** [Particle Bounding Box](https://manual.notch.one/2026.1/en/docs/reference/nodes/particles/particle-bounding-box/) · Notch Manual  
*notch · bounds · tracking · smoothing · field*

[Back to contents](#contents)

---

<a id="notch-impact-births"></a>

## Sparks at contact

Particle Event can turn selected collisions into bursts from a second emitter located at each impact.

**Artist experiment**  
Let rain strike the painted roofline and send a small fan of gold dust upward on only a few drops.

**Implementation**  
Choose collision as the cause, connect a Target Emitter and reduce Particle Use Amount to keep bursts within the particle budget.

**Try** [Pollen Atlas](Studies.md#pollen)  
**Related looks** Phosphor · Silt  
**Source** [Particle Event](https://manual.notch.one/2026.1/en/docs/reference/nodes/particles/particle-event/) · Notch Manual  
*notch · event · collision · burst · trigger*

[Back to contents](#contents)

---

<a id="notch-registered-births"></a>

## Emission aligned to the painting

Image Emitter uses image channels for emission and can inherit the spatial placement of a connected Image Plane.

**Artist experiment**  
Release blue flecks from the exact edges of a painted sky, leaving the pale clouds untouched as the flecks drift away.

**Implementation**  
Prepare a color mask and connect its Image Plane to the Video Node input. Keep the emitter transform neutral and check three landmarks before adding motion.

**Try** [Lantern Drift](Studies.md#lantern-drift)  
**Related looks** Atelier · Lumen Vector  
**Source** [Image Emitter](https://manual.notch.one/2026.1/en/docs/reference/nodes/particles/emitters/image-emitter/) · Notch Manual  
*notch · image · rgba · mapping · emission*

[Back to contents](#contents)

---

<a id="notch-outward-stitches"></a>

## Outward strokes from a path

Spline Emitter can launch particles away from a curve along its normal while a moving goal guides them down the path.

**Artist experiment**  
Trace each contour with a slow moving stitch that sends a fringe of short copper hairs into the surrounding space.

**Implementation**  
Convert the selected SVG path into spline geometry, connect it to Object Nodes and verify normal direction before raising Initial Spline Normal Velocity.

**Try** [Gilt Edge](Studies.md#gilt-edge)  
**Related looks** Line Trace · Suture  
**Source** [Spline Emitter](https://manual.notch.one/2026.1/en/docs/reference/nodes/particles/emitters/spline-emitter/) · Notch Manual  
*notch · spline · svg · normals · emission*

[Back to contents](#contents)

---

<a id="notch-secondary-wakes"></a>

## Wakes of independent sparks

Trail Emitter spawns new particles at live parent positions and can give them a velocity component tangent to the parent motion.

**Artist experiment**  
Give a few bright comets a wake of smaller points that peel off sideways, turning into quiet eddies after the heads disappear.

**Implementation**  
Parent Trail Emitter to the source emitter or connect Source Particle Nodes. Limit Max Particles Per Source Particle per update and shorten secondary lifetimes.

**Try** [Pollen Atlas](Studies.md#pollen)  
**Related looks** Phosphor · Filaments  
**Source** [Trail Emitter](https://manual.notch.one/2026.1/en/docs/reference/nodes/particles/emitters/trail-emitter/) · Notch Manual  
*notch · trail · emission · inheritance · tangents*

[Back to contents](#contents)

---

<a id="notch-volume-seeding"></a>

## A filled shape at rest

Volume Emitter uses a signed distance representation of a 3D object to place particles throughout its interior.

**Artist experiment**  
Fill a sculpted arch with a still reservoir of garnet beads and let a single wave loosen them from within.

**Implementation**  
Supply a static closed mesh at the Object Node input. Verify even spacing in a cutaway before enabling a liquid solver, as this emitter excludes deforming meshes.

**Try** [Smoke Iris](Studies.md#smoke-iris)  
**Related looks** Atelier · Mesh  
**Source** [Volume Emitter](https://manual.notch.one/2026.1/en/docs/reference/nodes/particles/emitters/volume-emitter/) · Notch Manual  
*notch · volume · sdf · emission · spacing*

[Back to contents](#contents)

---

<a id="notch-speed-mask"></a>

## Speed-sensitive forces

Attribute Weight can convert each particle’s speed or velocity along a chosen direction into a local strength value for an affector.

**Artist experiment**  
Keep slow dust close to the painting and let only the fastest grains swing into broad loops of light.

**Implementation**  
Choose Velocity Magnitude and feed the result to the Weights input of Curl Noise Fluid Affector in the same system. Scale the response against measured speeds.

**Try** [Placer](Studies.md#placer)  
**Related looks** Silt · Atelier  
**Source** [Attribute Weight](https://manual.notch.one/2026.1/en/docs/reference/nodes/particles/weights/attribute-weight/) · Notch Manual  
*notch · weights · speed · velocity · curl*

[Back to contents](#contents)

---

<a id="notch-surface-mask"></a>

## Forces painted onto relief

Mesh Attribute Weight samples the nearest surface for values such as texture coordinates or a painted weight map.

**Artist experiment**  
Paint a narrow wake into a relief so that passing particles turn only over the gilded ridges and drift straight across the valleys.

**Implementation**  
Select Weightmap Value and route it to a local affector in the same system. Check the closest surface at narrow gaps where two ridges almost touch.

**Try** [Bias Weave](Studies.md#bias-weave)  
**Related looks** Mesh · Atelier  
**Source** [Mesh Attribute Weight](https://manual.notch.one/2026.1/en/docs/reference/nodes/particles/weights/mesh-attribute-weight/) · Notch Manual  
*notch · weights · mesh · uv · texture*

[Back to contents](#contents)

---

<a id="notch-liquid-cohesion"></a>

## Cohesive liquid beads

Fluid SPH Affector computes pressure from neighboring particles, with viscosity controlling resistance to flow and surface tension holding droplets together.

**Artist experiment**  
Let violet pearls creep along a line of gold leaf, merge briefly into a single thick drop and break free at the corner.

**Implementation**  
Set Cell Size relative to the emitter spacing before tuning Viscosity and Surface Tension separately. A wider neighborhood increases the interaction cost.

**Try** [Enamel](Studies.md#enamel)  
**Related looks** Liquid · Quicksilver  
**Source** [Fluid SPH Affector](https://manual.notch.one/2026.1/en/docs/reference/nodes/particles/affectors/fluid-sph-affector/) · Notch Manual  
*notch · sph · viscosity · tension · droplets*

[Back to contents](#contents)

---

<a id="notch-settling-water"></a>

## Settling water in a vessel

Fluid MPM Affector runs a moving least squares material point simulation on occupied grid cells and can confine the liquid to solid boundaries.

**Artist experiment**  
Unfold a cube of suspended water into a low pool and let the final ripples settle into a thin mirrored line.

**Implementation**  
Start with Volume Emitter and enable Solid Boundary. Keep the active region compact and tune Dampening for water, as very thick pastes exceed this solver’s intended range.

**Try** [Enamel](Studies.md#enamel)  
**Related looks** Liquid · Tidal  
**Source** [Fluid MPM Affector](https://manual.notch.one/2026.1/en/docs/reference/nodes/particles/affectors/fluid-mpm-affector/) · Notch Manual  
*notch · mpm · water · grid · gravity*

[Back to contents](#contents)

---

<a id="notch-rigid-relief"></a>

## Collisions against a mapped relief

Mesh Collision Affector tests particles against triangles in a spatial hierarchy and allows rigid movement of the collision object.

**Artist experiment**  
Let tiny white seeds skip once over a sculpted ridge, slow on the next impact and drift into the valley below.

**Implementation**  
Connect a static mesh through Object Nodes, match its transform to the relief and lower Collision Velocity Scale. Use rigid transforms only, as deforming or generated meshes are unsupported.

**Try** [Bias Weave](Studies.md#bias-weave)  
**Related looks** Silt · Mesh  
**Source** [Mesh Collision Affector](https://manual.notch.one/2026.1/en/docs/reference/nodes/particles/affectors/mesh-collision-affector/) · Notch Manual  
*notch · collision · mesh · triangles · bounce*

[Back to contents](#contents)

---

<a id="notch-staggered-fronts"></a>

## Staggered wave fronts

Shockwave Affector sends outward pulses that push and pull particles, with independent controls for pulse spacing, onset and travel speed.

**Artist experiment**  
Place a pair of pulse centers on opposite ends of a curve so their rings cross, draw a fleeting almond of light and drift apart.

**Implementation**  
Offset the second Shockwave Affector with Wave Offset. Keep Travel Speed moderate while testing Wave Delay so successive fronts remain visually distinct.

**Try** [Lantern Drift](Studies.md#lantern-drift)  
**Related looks** Atelier · Soundings  
**Source** [Shockwave Affector](https://manual.notch.one/2026.1/en/docs/reference/nodes/particles/affectors/shockwave-affector/) · Notch Manual  
*notch · pulse · concentric · timing · motion*

[Back to contents](#contents)

---

<a id="notch-local-eddies"></a>

## Local eddies around a pulse

Curl Noise Fluid Affector generates coherent swirling velocities procedurally and reduces their influence with distance from its center.

**Artist experiment**  
Bend a ring of moving points into scalloped crests only where it crosses a patch of cobalt, leaving the far edge circular.

**Implementation**  
Add this node alongside Shockwave Affector and place its Radius over the chosen patch. Use an actual fluid solver when pressure or volume conservation matters.

**Try** [Lantern Drift](Studies.md#lantern-drift)  
**Related looks** Atelier · Undertow III  
**Source** [Curl Noise Fluid Affector](https://manual.notch.one/2026.1/en/docs/reference/nodes/particles/affectors/curl-noise-fluid-affector/) · Notch Manual  
*notch · curl · turbulence · radius · flow*

[Back to contents](#contents)

---

<a id="notch-travelling-color"></a>

## Color picked up in motion

Image Shading samples an image or video for particle color and uses the supplied Image Plane transform to locate the pixels in space.

**Artist experiment**  
Let a stream of pearls change from jade to vermilion exactly where it crosses that boundary in the underpainting.

**Implementation**  
Connect the registered Image Plane to Image Node, select a Blend Mode and check the image edges for unwanted wrapping as points leave the artwork.

**Try** [Pollen Atlas](Studies.md#pollen)  
**Related looks** Phosphor · Brushflow  
**Source** [Image Shading](https://manual.notch.one/2026.1/en/docs/reference/nodes/particles/shading/image-shading/) · Notch Manual  
*notch · shading · image · underlayer · mapping*

[Back to contents](#contents)

---

<a id="notch-crowd-glow"></a>

## Light gathered by density

Density Shading brightens particles in crowded regions by evaluating local concentration within a discretized bounding box.

**Artist experiment**  
Keep individual droplets almost invisible and let pale fire appear where two crossing currents compress into one narrow vein.

**Implementation**  
Feed a stable Bounding Box around the active region. Expanding the box broadens the sampled area, so retune the brightness after changing the bounds.

**Try** [Pollen Atlas](Studies.md#pollen)  
**Related looks** Phosphor · Undertow III  
**Source** [Density Shading](https://manual.notch.one/2026.1/en/docs/reference/nodes/particles/shading/density-shading/) · Notch Manual  
*notch · shading · density · grid · brightness*

[Back to contents](#contents)

---

<a id="notch-time-ribbons"></a>

## Trails that remember a turn

Trail Renderer records a finite history of particle positions and draws points or lines through the stored samples.

**Artist experiment**  
Write a curl of pale ink into the open space between contours and let its oldest bend dissolve just as the next one forms.

**Implementation**  
Choose time-based Trail Fade Mode for Trail Decay. Check Control Point Time Spacing on the fastest curve because sparse samples flatten tight turns.

**Try** [Cilia](Studies.md#cilia)  
**Related looks** Filaments · Phosphor  
**Source** [Trail Renderer](https://manual.notch.one/2026.1/en/docs/reference/nodes/particles/rendering/trail-renderer/) · Notch Manual  
*notch · renderer · trail · decay · history*

[Back to contents](#contents)

---

<a id="notch-temporary-lace"></a>

## Temporary lace between points

Line Connection Renderer finds nearby particle pairs on a spatial grid and preserves links for a chosen interval while both particles live.

**Artist experiment**  
Let passing points stitch a web across a dark patch of canvas and release each thread just before the pattern becomes a solid mass.

**Implementation**  
Set Distance Threshold and Max Lines Per Particle together, then tune Line Connection Lifetime. Check the densest cluster for overdraw and excessive links.

**Try** [Understory](Studies.md#understory)  
**Related looks** Mycelium · Suture  
**Source** [Line Connection Renderer](https://manual.notch.one/2026.1/en/docs/reference/nodes/particles/rendering/line-connection-renderer/) · Notch Manual  
*notch · renderer · network · connections · lifetime*

[Back to contents](#contents)

---

<a id="notch-contact-marks"></a>

## Light at the surface

Render Particles To Surfaces draws marks on nearby mesh surfaces where particles come within range of the geometry.

**Artist experiment**  
Let a passing constellation become visible only where it grazes the raised contours of the artwork, like a brush touching paper.

**Implementation**  
Enclose the receiving geometry with Bounds Node, reduce Particle Size for fine detail and inspect the mapped surface through a UV Camera.

**Try** [Lantern Drift](Studies.md#lantern-drift)  
**Related looks** Atelier · Lumen Vector  
**Source** [Render Particles To Surfaces](https://manual.notch.one/2026.1/en/docs/reference/nodes/particles/rendering/render-particles-to-surfaces/) · Notch Manual  
*notch · renderer · surface · contact · projection*

[Back to contents](#contents)

---
