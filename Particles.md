[Framespace](README.md)   /   [Studies](Studies.md)   /   [Build guides](Experiments.md)   /   [Index](techniques-v1.json)

# Large particle systems

20 references. **Try** opens a related Studio study. Each experiment describes further work for a renderer.

## Contents

- [Search by motion](Particles.md#particle-motion-search) · 2025
- [Contour-following flocks](Particles.md#contour-flocking) · 1999
- [Softened orbital attraction](Particles.md#softened-gravity-tiles) · 2007
- [Sorted cell collisions](Particles.md#sorted-cell-contact) · 2010
- [Sparse collision hashing](Particles.md#sparse-collision-hash) · 2003
- [Compressed neighbor clusters](Particles.md#compressed-neighbor-clusters) · 2026
- [Fluid and obstacle feedback](Particles.md#two-way-distance-coupling) · 2026
- [Physics-driven splats](Particles.md#dynamic-gaussian-particles) · 2025
- [Twist-resistant trails](Particles.md#elliptical-trail-ribbons) · 2022
- [Filtered splat footprints](Particles.md#filtered-particle-footprints) · 2024
- [Reusable particle pools](Particles.md#gpu-particle-pool) · 2017
- [GPU-driven draw batches](Particles.md#metal-indirect-batches) · Manual
- [Procedural strand geometry](Particles.md#metal-procedural-strands) · 2022
- [Adaptive point batches](Particles.md#point-batch-precision) · 2022
- [Radix sorting by particle key](Particles.md#particle-radix-pass) · 2022
- [Tiled sprite rendering](Particles.md#tiled-sprite-compute) · Manual
- [Shared tile sorting](Particles.md#shared-tile-sorting) · 2025
- [Stable overlapping splats](Particles.md#hierarchical-splat-order) · 2024
- [Weighted particle transparency](Particles.md#weighted-particle-transparency) · 2015
- [Layered transparency on Metal](Particles.md#metal-tile-transparency) · Manual

<a id="particle-motion-search"></a>

## Search by motion

KinemaFX pairs descriptive cues with motion properties so people can explore and customize particle effects by how they move.

**Artist experiment**  
Ask for rain that hangs in the air, then offer three related takes that drift, spiral or gather on the drawing.

**Implementation**  
Index tested presets by measurable speed, spread and turning rate. Map requests to supported parameters and preview variants with the same seed.

**Try** [Placer](Studies.md#placer)  
**Related looks** Silt · Drift · Filaments  
**Source** [KinemaFX: A Kinematic-Driven Interactive System for Particle Effect Exploration and Customization](https://arxiv.org/abs/2507.19782) · Yifei Zhang et al. · 2025  
*intent · prompt · motion · exploration · controls*

[Back to contents](#contents)

---

<a id="contour-flocking"></a>

## Contour-following flocks

Combining local steering behaviors allows agents to follow a path, join a group and steer clear of obstacles.

**Artist experiment**  
Let a school of silver motes split at a fork in the drawing, gather beneath a bright brushstroke and rejoin downstream.

**Implementation**  
Precompute curve tangents and distances. Limit steering acceleration, keep branch choices stable and use a local neighbor search for separation.

**Try** [Cilia](Studies.md#cilia)  
**Related looks** Filaments · Line Trace · Coral Current  
**Build guide** [Currents that belong to the drawing](Experiments.md#drawn-currents)  
**Source** [Steering Behaviors For Autonomous Characters](https://www.red3d.com/cwr/papers/1999/gdc99steer.html) · Craig Reynolds · 1999  
*steering · swarms · flocking · path · avoidance*

[Back to contents](#contents)

---

<a id="softened-gravity-tiles"></a>

## Softened orbital attraction

Reusing blocks of body positions across pairwise gravity calculations reduces memory traffic, while softened forces avoid singular acceleration at close range.

**Artist experiment**  
Let tiny amber moons orbit a few dark pools of ink, exchanging companions as the pools draw close together.

**Implementation**  
Use a fixed step and nonzero softening. Full pairwise gravity still scales quadratically, so reserve it for a small set of attractors and advect the rest as tracers.

**Try** [Virga](Studies.md#virga)  
**Related looks** Orrery · Phosphor  
**Source** [GPU Gems 3, Chapter 31. Fast N-Body Simulation with CUDA](https://developer.nvidia.com/gpugems/gpugems3/part-v-physics-simulation/chapter-31-fast-n-body-simulation-cuda) · Lars Nyland, Mark Harris and Jan Prins · 2007  
*gravity · orbital · nbody · shared-memory · physics*

[Back to contents](#contents)

---

<a id="sorted-cell-contact"></a>

## Sorted cell collisions

Sorting particles by grid cell makes nearby candidates contiguous for a contact model that combines repulsion with damping.

**Artist experiment**  
Let pale grains run down a slanted stripe, collect against a line and tumble over the lip in small avalanches.

**Implementation**  
Choose cell width from the largest interaction distance or widen the search. Substep fast contacts and read neighbor state from a stable input buffer.

**Try** [Placer](Studies.md#placer)  
**Related looks** Silt · Christmas  
**Build guide** [A million-point target](Experiments.md#particle-budget)  
**Source** [Particle Simulation using CUDA](https://developer.download.nvidia.com/assets/cuda/files/particles.pdf) · Simon Green · 2010  
*collision · grid · sorting · damping · grains*

[Back to contents](#contents)

---

<a id="sparse-collision-hash"></a>

## Sparse collision hashing

A spatial hash maps occupied grid cells into a compact table to find candidate vertex and tetrahedron contacts in deforming geometry.

**Artist experiment**  
Let beads fall through the gaps of a twisting paper mobile and scatter when a moving fold brushes them aside.

**Implementation**  
For particle adaptation, preserve full cell keys, test candidate distances and handle bucket overflow. Tune cell width to the contact scale.

**Try** [Opal Scar](Studies.md#opal-scar)  
**Related looks** Folds · Suture  
**Build guide** [A million-point target](Experiments.md#particle-budget)  
**Source** [Optimized Spatial Hashing for Collision Detection of Deformable Objects](https://cgl.ethz.ch/Downloads/Publications/Papers/2003/Tes03/Tes03.pdf) · Matthias Teschner et al. · 2003  
*hashing · collision · sparse · broadphase · mesh*

[Back to contents](#contents)

---

<a id="compressed-neighbor-clusters"></a>

## Compressed neighbor clusters

Sorting along a space-filling curve and grouping nearby particles allows short-range interaction lists to use compact cluster references.

**Artist experiment**  
Crowd thousands of fine points into a dark braid, then release them into loose constellations across the open canvas.

**Implementation**  
Measure rebuild cost as particles move. Keep stable particle IDs across reorders and benchmark the compressed layout against a simple grid on Metal.

**Try** [Placer](Studies.md#placer)  
**Related looks** Silt · Filaments  
**Build guide** [A million-point target](Experiments.md#particle-budget)  
**Source** [GPU-Native Compressed Neighbor Lists with a Space-Filling-Curve Data Layout](https://arxiv.org/abs/2602.19873) · Felix Thaler and Sebastian Keller · 2026  
*memory · neighbors · locality · clustering · gpu*

[Back to contents](#contents)

---

<a id="two-way-distance-coupling"></a>

## Fluid and obstacle feedback

Signed distances correct fluid penetration while accumulated pressure and viscous forces move dynamic rigid obstacles in response.

**Artist experiment**  
Send a bright current around floating rings, letting each ring turn and shed a wake as the flow changes direction.

**Implementation**  
Use analytic distance gradients for simple shapes and reduce particle forces and torques per object. Keep mapped SVG boundaries fixed and couple only the free elements.

**Try** [Enamel](Studies.md#enamel)  
**Related looks** Liquid · Ripple · Undertow III  
**Build guide** [A stitched skin full of grains](Experiments.md#breathing-cloth)  
**Source** [Real-Time Two-Way Fluid–Rigid Body Interaction via SDF Coupling with GPU-Accelerated SPH and Volumetric Rendering](https://www.mdpi.com/2227-7390/14/11/1845) · Muhammad Waseem and Min Hong · 2026  
*sdf · water · collision · coupling · sph*

[Back to contents](#contents)

---

<a id="dynamic-gaussian-particles"></a>

## Physics-driven splats

Gaussian Splashing combines position-based dynamics with Gaussian primitives whose surface normals help maintain their orientation as materials deform.

**Artist experiment**  
Scatter a pool of pearl light into droplets that retain the painted highlights as they stretch and fold back together.

**Implementation**  
Keep simulation orientation and shading normals synchronized, clamp excessively thin splats and budget projected area independently of particle count.

**Try** [Enamel](Studies.md#enamel)  
**Related looks** Quicksilver · Liquid  
**Source** [Gaussian Splashing: Unified Particles for Versatile Motion Synthesis and Rendering](https://gaussiansplashing.github.io/) · Yutao Feng et al. · 2025  
*gaussian · dynamics · normals · glints · deformation*

[Back to contents](#contents)

---

<a id="elliptical-trail-ribbons"></a>

## Twist-resistant trails

Rendering a ribbon as a tube with an elliptical cross-section gives an edge-on strand enough thickness to remain visible.

**Artist experiment**  
Let each particle leave a fine turning strand of silk that flashes along its broad side and narrows to a copper hair at the edge.

**Implementation**  
Maintain a continuous frame along each trail, enforce a minimum projected width and shorten or simplify distant histories to cap geometry cost.

**Try** [Linen Observatory](Studies.md#linen)  
**Related looks** Filaments · Silk · Selvedge  
**Build guide** [A million-point target](Experiments.md#particle-budget)  
**Source** [Efficient High-Quality Rendering of Ribbons and Twisted Lines](https://www.cs.cit.tum.de/en/cg/research/publications/2022/efficient-high-quality-rendering-of-ribbons-and-twisted-lines/) · Christoph Neuhauser, Junpeng Wang, Michael Kern and Rüdiger Westermann · 2022  
*trails · ribbons · twisting · flicker · silhouette*

[Back to contents](#contents)

---

<a id="filtered-particle-footprints"></a>

## Filtered splat footprints

Mip-Splatting constrains spatial frequencies during reconstruction and filters projected footprints to reduce aliasing as the sampling scale changes.

**Artist experiment**  
Let a bed of sand dissolve into a soft band of light in the distance while keeping individual grains clear in the foreground.

**Implementation**  
For procedural particles, adapt the screen filter to the projector pixel footprint and normalize opacity as it widens. Inspect a slow zoom for brightness shifts.

**Try** [Placer](Studies.md#placer)  
**Related looks** Silt · Shimmer  
**Source** [Mip-Splatting: Alias-free 3D Gaussian Splatting](https://niujinshuchong.github.io/mip-splatting/) · Zehao Yu et al. · 2024  
*antialiasing · mip · projection · shimmer · gaussian*

[Back to contents](#contents)

---

<a id="gpu-particle-pool"></a>

## Reusable particle pools

The emitter draws slots from a free list while simulation writes surviving indices into a fresh live list for rendering.

**Artist experiment**  
Keep a quiet bed of embers glowing while short bursts of sparks rise from bright strokes and fade back into the field.

**Implementation**  
Preallocate state and index buffers, cap births to available slots and clear trail history when recycling an index. Synchronize counters between passes.

**Try** [Wake Lace](Studies.md#wake-lace)  
**Related looks** Phosphor · Christmas  
**Build guide** [A million-point target](Experiments.md#particle-budget)  
**Source** [GPU-based particle simulation](https://wickedengine.net/category/devblog/2017/11/07/gpu-based-particle-simulation/index.html) · Wicked Engine · 2017  
*allocation · compaction · lifetime · indirect · gpu*

[Back to contents](#contents)

---

<a id="metal-indirect-batches"></a>

## GPU-driven draw batches

A Metal compute pass decides which objects are visible and writes their draw commands into an indirect command buffer.

**Artist experiment**  
Build a night garden with dormant clusters in shadow and wake each cluster when a moving pool of light reaches it.

**Implementation**  
Batch emitters or spatial clusters, reset stale commands and declare indirect resource usage. Compare against a single instanced draw for uniform particles.

**Try** [Paper Moons](Studies.md#paper-moons)  
**Related looks** Folia · Mycelium  
**Build guide** [A million-point target](Experiments.md#particle-budget)  
**Source** [Encoding indirect command buffers on the GPU](https://developer.apple.com/documentation/Metal/encoding-indirect-command-buffers-on-the-gpu) · Apple  
*metal · indirect · culling · commands · batches*

[Back to contents](#contents)

---

<a id="metal-procedural-strands"></a>

## Procedural strand geometry

Metal object shaders can select geometry work before mesh shaders expand compact curve descriptions into renderable strands.

**Artist experiment**  
Let bright strokes unravel into fine tassels wherever the current turns, thinning to short dashes at the edges of the projection.

**Implementation**  
Check mesh shader support at runtime. Bound output vertices per group and keep a compute-generated or instanced strip fallback.

**Try** [Thistledown](Studies.md#thistledown)  
**Related looks** Filaments · Line Trace  
**Build guide** [One stroke into a bundle of fibers](Experiments.md#fiber)  
**Source** [Transform your geometry with Metal mesh shaders](https://developer.apple.com/videos/play/wwdc2022/10162/) · Apple · 2022  
*metal · mesh · culling · strands · geometry*

[Back to contents](#contents)

---

<a id="point-batch-precision"></a>

## Adaptive point batches

A compute rasterizer selects coordinate precision and detail per batch of points while rejecting batches outside the view.

**Artist experiment**  
Resolve an archipelago of pale particles into sharp pinholes near the viewer and merge far clusters into soft islands of light.

**Implementation**  
Budget for rebuilding moving bounds and test projected quantization error. Profile the live solver separately from point-cloud rendering.

**Try** [Placer](Studies.md#placer)  
**Related looks** Silt · Soundings  
**Source** [Software Rasterization of 2 Billion Points in Real Time](https://arxiv.org/abs/2204.01287) · Markus Schütz, Bernhard Kerbl and Michael Wimmer · 2022  
*points · precision · visibility · bandwidth · culling*

[Back to contents](#contents)

---

<a id="particle-radix-pass"></a>

## Radix sorting by particle key

Onesweep uses a single-pass prefix sum during each digit distribution to reduce global memory traffic in large GPU sorts.

**Artist experiment**  
Let thin curtains of rain pass in front of one another while each drop keeps the same thread of color from birth to impact.

**Implementation**  
Sort compact key and index pairs with a stable tie rule. For Metal, prefer separate scan dispatches when progress between waiting threadgroups is uncertain.

**Try** [Placer](Studies.md#placer)  
**Related looks** Drift · Silt  
**Source** [Onesweep: A Faster Least Significant Digit Radix Sort for GPUs](https://arxiv.org/abs/2206.01784) · Andy Adinets and Duane Merrill · 2022  
*radix · sort · gpu · scan · bandwidth*

[Back to contents](#contents)

---

<a id="tiled-sprite-compute"></a>

## Tiled sprite rendering

AMD’s particle sample offers a compute path that renders particles in screen tiles alongside a conventional billboard renderer.

**Artist experiment**  
Send a low sheet of fireflies across the darkest region of the painting, concentrating most of the light in a few small pockets.

**Implementation**  
Bin each projected footprint into every touched tile, handle overflow explicitly and compare GPU time with instanced quads at both low and high coverage.

**Try** [Pollen Atlas](Studies.md#pollen)  
**Related looks** Aura · Phosphor  
**Source** [GPUParticles11 DirectX® 11 SDK Sample](https://gpuopen.com/learn/gpuparticles11-directx-11-sdk-sample/) · AMD GPUOpen  
*tiles · sprites · depth · compute · overdraw*

[Back to contents](#contents)

---

<a id="shared-tile-sorting"></a>

## Shared tile sorting

GS-TG shares sorting across groups of adjacent tiles and uses per-splat coverage masks to select work for each smaller tile.

**Artist experiment**  
Let broad opal droplets cross several fine streams of light, with a distinct translucent edge around each drop.

**Implementation**  
This accelerator design needs a separate software prototype on Metal. Measure duplicated keys, mask bandwidth and wrong-depth blends against a per-tile baseline.

**Try** [Meniscus](Studies.md#meniscus)  
**Related looks** Dispersion · Prism  
**Source** [GS-TG: 3D Gaussian Splatting Accelerator with Tile Grouping for Reducing Redundant Sorting while Preserving Rasterization Efficiency](https://arxiv.org/abs/2509.00911) · Joongho Jo and Jongsun Park · 2025  
*sorting · splats · grouping · bitmask · tiles*

[Back to contents](#contents)

---

<a id="hierarchical-splat-order"></a>

## Stable overlapping splats

StopThePop refines depth order and culls splats hierarchically to reduce sudden visibility changes under camera motion.

**Artist experiment**  
Let overlapping translucent scales turn slowly from indigo to pearl without a whole scale flashing when two centers pass in depth.

**Implementation**  
Use a local ordering pass where elongated footprints overlap, cap its working set and inspect slow crossings for residual pops.

**Try** [Meniscus](Studies.md#meniscus)  
**Related looks** Shimmer · Prism  
**Source** [StopThePop: Sorted Gaussian Splatting for View-Consistent Real-time Rendering](https://r4dl.github.io/StopThePop/) · Lukas Radl et al. · 2024  
*visibility · sorting · popping · depth · gaussian*

[Back to contents](#contents)

---

<a id="weighted-particle-transparency"></a>

## Weighted particle transparency

Accumulating weighted color and remaining transmittance in separate targets approximates translucent compositing without sorting individual fragments.

**Artist experiment**  
Let cool translucent pollen pass through a warm cloud of sparks and retain a quiet view of the painting beneath the densest overlap.

**Implementation**  
Tune weights to the depth range and test for overflow in bright regions. Closely layered opaque marks can lose separation with this approximation.

**Try** [Wake Lace](Studies.md#wake-lace)  
**Related looks** Aura · Drift · Phosphor  
**Build guide** [A million-point target](Experiments.md#particle-budget)  
**Source** [Implementing Weighted, Blended Order-Independent Transparency](https://casual-effects.blogspot.com/2015/03/implemented-weighted-blended-order.html) · Morgan McGuire · 2015  
*transparency · blending · overlap · color · depth*

[Back to contents](#contents)

---

<a id="metal-tile-transparency"></a>

## Layered transparency on Metal

Apple’s image block sample stores a bounded number of depth-sorted transparent fragments per pixel in tile memory.

**Artist experiment**  
Layer a few large glass beads over a veil of luminous thread, keeping the closest bead sharply separated from the strands behind it.

**Implementation**  
Check raster order group support and tile memory limits. The example drops far fragments when full, so provide a weighted fallback for dense clouds.

**Try** [Meniscus](Studies.md#meniscus)  
**Related looks** Prism · Caustics  
**Build guide** [A million-point target](Experiments.md#particle-budget)  
**Source** [Implementing order-independent transparency with image blocks](https://developer.apple.com/documentation/metal/implementing-order-independent-transparency-with-image-blocks) · Apple  
*metal · transparency · imageblock · layers · depth*

[Back to contents](#contents)

---
