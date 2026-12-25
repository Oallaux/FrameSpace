[Framespace](README.md)   /   [Studies](Studies.md)   /   [Build guides](Experiments.md)   /   [Index](techniques-v1.json)

# Fluids, solids and contact

27 references. **Try** opens a related Studio study. Each experiment describes further work for a renderer.

## Contents

- [Wet pigment drips](Simulation.md#dripping-thin-films) · 2026
- [Contour currents](Simulation.md#boundary-curl-noise) · 2007
- [Crossing swells](Simulation.md#water-wave-packets) · 2017
- [Sustained smoke curls](Simulation.md#leapfrog-flow-maps) · 2025
- [Vortical wakes](Simulation.md#vortex-particle-flow-maps) · 2025
- [Flow through channels](Simulation.md#lattice-boltzmann) · 2026
- [Fast liquid sheets](Simulation.md#spatiotemporal-flip) · 2026
- [Liquid along curved walls](Simulation.md#tube-maps-sph) · 2026
- [Cohesive droplets](Simulation.md#position-based-fluids) · 2013
- [Elastic material points](Simulation.md#position-based-mpm) · 2024
- [Yielding granular solids](Simulation.md#mixed-material-points) · 2026
- [Compliant threads](Simulation.md#xpbd-compliance) · 2016
- [Layered sheet contact](Simulation.md#offset-geometric-contact) · 2025
- [Silk wrinkles](Simulation.md#spline-cloth) · 2026
- [Smoke choreography](Simulation.md#keyframe-smoke) · 2003
- [Moving contour beads](Simulation.md#implicit-surface-particles) · 1994
- [Drifting soap films](Simulation.md#soap-film-transport) · 2020
- [Wet sand and sediment](Simulation.md#saturated-grains) · 2026
- [Windblown spray](Simulation.md#adaptive-phase-field-flip) · 2025
- [Bubbles to sea foam](Simulation.md#guided-wet-foam) · 2022
- [Shoreline refraction](Simulation.md#dispersive-shallows) · 2023
- [Plasma light](Simulation.md#gas-discharge-emission) · 2025
- [Spiraling storm fronts](Simulation.md#cyclogenesis) · 2024
- [Sliding contact](Simulation.md#divide-and-truncate) · 2026
- [Stacking and hinged motion](Simulation.md#augmented-vertex-block-descent) · 2025
- [Elastic rebound](Simulation.md#small-step-constraints) · 2019
- [Swirling dye on a grid](Simulation.md#texture-grid-fluid) · 2004

<a id="dripping-thin-films"></a>

## Wet pigment drips

A shallow film carries pigment across a grid while separate controls shape drip length, thickness and frequency.

**Artist experiment**  
Let warm paint pool along a dark brushstroke, split into uneven rivulets and leave a transparent stain as each one runs dry.

**Implementation**  
Store film height and pigment separately, limit outgoing flux in nearly dry cells and substep when fronts move too far.

**Try** [Lake Stain](Studies.md#lake-stain)  
**Related looks** Watercolor · Coral Current · Brushflow  
**Build guide** [Watercolor that carries the image](Experiments.md#pigment)  
**Source** [Dripping Thin Films for Real-time Digital Painting](https://eliemichel.github.io/dripping-thin-films/) · Zoé Herson, Axel Paris and Élie Michel · 2026  
*paint · pigment · gravity · watercolor · drips*

[Back to contents](#contents)

---

<a id="boundary-curl-noise"></a>

## Contour currents

Taking the curl of a spatially modulated noise potential creates swirling, divergence-free motion that can follow solid walls.

**Artist experiment**  
Thread fine sparks through the painting’s warmest contours, then let them peel away in cool eddies that leave the drawing legible.

**Implementation**  
For a 2D adaptation, fade the scalar potential to a constant at SVG walls before differentiation and filter frequencies above the grid limit.

**Try** [Starling](Studies.md#starling)  
**Related looks** Phosphor · Undertow III · Undertow  
**Build guide** [Currents that belong to the drawing](Experiments.md#drawn-currents)  
**Source** [Curl-Noise for Procedural Fluid Flow](https://www.cs.ubc.ca/~rbridson/docs/bridson-siggraph2007-curlnoise.pdf) · Robert Bridson, Jim Hourihan and Marcus Nordenstam · 2007  
*noise · particles · curl · flow · svg · trails*

[Back to contents](#contents)

---

<a id="water-wave-packets"></a>

## Crossing swells

Each moving particle carries a group of waves whose combined displacement describes the water surface.

**Artist experiment**  
Let a few long swells enter at oblique angles and catch the sun in broken patches as shorter ripples race across them.

**Implementation**  
Budget active packets and preserve phase at transitions, reserving a separate spray pass for breakers beyond the surface model.

**Try** [Blue Hour](Studies.md#blue-hour)  
**Related looks** Horizon · Tidal · Water Caustics  
**Build guide** [A sea without marching rows](Experiments.md#ocean)  
**Source** [Water Wave Packets](https://visualcomputing.ist.ac.at/publications/2017/WWP/) · Stefan Jeschke and Chris Wojtan · 2017  
*ocean · waves · water · dispersion · ripples*

[Back to contents](#contents)

---

<a id="leapfrog-flow-maps"></a>

## Sustained smoke curls

Alternating velocity and impulse transport with leapfrog integration preserves rolls in moving smoke while reducing the work of impulse transport.

**Artist experiment**  
Lift a pair of silver smoke rings from adjoining pools of color and let one slip through the other before the edges dissolve.

**Implementation**  
Profile pressure projection first on the target GPU because the published implementation relies on a specialized multigrid solver.

**Try** [Smoke Iris](Studies.md#smoke-iris)  
**Related looks** Smoke · Atelier  
**Source** [Leapfrog Flow Maps for Real-Time Fluid Simulation](https://yuchen-sun-cg.github.io/projects/lfm/) · Yuchen Sun et al. · 2025  
*smoke · vortex · fluid · advection · gpu*

[Back to contents](#contents)

---

<a id="vortex-particle-flow-maps"></a>

## Vortical wakes

Particles transport vorticity along flow maps and a grid reconstructs velocity around moving obstacles.

**Artist experiment**  
Drift a dark bead between colored threads and let its wake braid them into paired spirals long after the bead has passed.

**Implementation**  
Budget storage for second derivatives on particles and track remapping error in a small 2D prototype before extending to volumes.

**Try** [Estuary at Night](Studies.md#estuary)  
**Related looks** Atelier · Filaments · Undertow  
**Source** [Fluid Simulation on Vortex Particle Flow Maps](https://vpfm.sinanw.com/) · Sinan Wang et al. · 2025  
*fluid · wakes · particles · obstacles · vorticity*

[Back to contents](#contents)

---

<a id="lattice-boltzmann"></a>

## Flow through channels

Local collisions redistribute directional populations and a streaming step moves them to neighboring cells on a fixed lattice.

**Artist experiment**  
Float a pale veil of dye through the gaps between painted shapes, with still pockets behind broad faces and slim jets through the cracks.

**Implementation**  
Start with nine directional populations per 2D cell, keep lattice speeds low and measure memory bandwidth before increasing resolution.

**Try** [Estuary at Night](Studies.md#estuary)  
**Related looks** Liquid · Marbling · Atelier  
**Source** [Fluid Simulation with the Lattice Boltzmann Method](https://lwkobe.github.io/teachings/lbm-siggraph-2026/) · Wei Li et al. · 2026  
*lattice · fluid · lbm · obstacles · gpu*

[Back to contents](#contents)

---

<a id="spatiotemporal-flip"></a>

## Fast liquid sheets

Sampling particle times alongside positions and filtering their grid transfers in space and time reduces artifacts in rapidly moving liquids.

**Artist experiment**  
Pour a sheet of liquid bronze down a stepped silhouette, letting the lip thin into strands before the basin fills.

**Implementation**  
Requires a particle–grid solver with per-particle time offsets, so validate a cached high-speed pour before attempting live playback.

**Try** [Enamel](Studies.md#enamel)  
**Related looks** Liquid · Coral Current  
**Source** [SIGGRAPH’26: Spatiotemporal FLIP for Liquid Simulations](https://ge.in.tum.de/2026/07/16/siggraph26-spatiotemporal-flip-for-liquid-simulations/) · Thuerey Group · 2026  
*flip · liquid · splashes · transfer · aliasing*

[Back to contents](#contents)

---

<a id="tube-maps-sph"></a>

## Liquid along curved walls

Tube maps estimate the solid contribution to particle density from local surface geometry around the nearest point.

**Artist experiment**  
Let beads of indigo skim the underside of a painted arch and gather at its tips without the edge turning granular.

**Implementation**  
Requires a smoothed particle hydrodynamics solver and reliable local surface geometry, with a fallback at sharp corners and ambiguous closest points.

**Try** [Estuary at Night](Studies.md#estuary)  
**Related looks** Liquid · Silt · Atelier  
**Source** [Tube Maps: Fast SPH Boundary Handling in Tubular Coordinates](https://gatc.cs.columbia.edu/projects/tubemaps.html) · Daria Nogina and Silvia Sellán · 2026  
*sph · boundaries · curvature · droplets · fluid*

[Back to contents](#contents)

---

<a id="position-based-fluids"></a>

## Cohesive droplets

Repeated position corrections enforce particle density while artificial pressure improves the distribution of neighbors.

**Artist experiment**  
Scatter luminous droplets from bright dabs of paint and let them gather into a heavy translucent pool that sloshes when the light shifts.

**Implementation**  
Rebuild a spatial neighbor index each step and check density error as the iteration budget falls on slower devices.

**Try** [Pollen Atlas](Studies.md#pollen)  
**Related looks** Phosphor · Liquid · Atelier  
**Source** [Position Based Fluids](https://mmacklin.com/pbf_sig_preprint.pdf) · Miles Macklin and Matthias Müller · 2013  
*pbf · particles · liquid · density · splash*

[Back to contents](#contents)

---

<a id="position-based-mpm"></a>

## Elastic material points

A semi-implicit constraint update stabilizes the material point method as particle deformation interacts with a background grid.

**Artist experiment**  
Turn islands of color into soft gum that stretches between anchored lines and snaps back into rounded lobes as tension eases.

**Implementation**  
Test a small 2D grid first and measure contention where many particles transfer their mass and motion to the same grid nodes.

**Try** [Lantern Drift](Studies.md#lantern-drift)  
**Related looks** Atelier · White Box  
**Source** [A Position Based Material Point Method](https://media.contentapi.ea.com/content/dam/ea/seed/presentations/seed-siggraph2024-pbmpm-paper.pdf) · Chris Lewin · 2024  
*mpm · elasticity · softbody · particles · physics*

[Back to contents](#contents)

---

<a id="mixed-material-points"></a>

## Yielding granular solids

Compact grid stencils support implicit simulation of stiff materials that deform elastically before yielding and flowing.

**Artist experiment**  
Bank pearl snow on the highest edges of the artwork until a ledge gives way in a slow, powdery slide.

**Implementation**  
Use cached motion for densely packed scenes because the implicit solve can take seconds per frame at the scale of the paper’s sand example.

**Try** [Placer](Studies.md#placer)  
**Related looks** Silt · Christmas  
**Source** [Mixed Material Point Methods for Stiff Elastoplasticity](https://research.nvidia.com/labs/prl/mixed_mpm/) · Gilles Daviet · 2026  
*mpm · granular · sand · snow · plasticity*

[Back to contents](#contents)

---

<a id="xpbd-compliance"></a>

## Compliant threads

Accumulated constraint multipliers and explicit compliance reduce how strongly apparent stiffness depends on step length and iteration count.

**Artist experiment**  
Pin threads to neighboring strokes and pull them into a loose hammock that rebounds gently whenever a ripple passes.

**Implementation**  
Use fixed substeps, bound catch-up work after pauses and compare sag and rebound at multiple display rates.

**Try** [Linen Observatory](Studies.md#linen)  
**Related looks** Mesh · Suture · Selvedge  
**Source** [XPBD: Position-Based Simulation of Compliant Constrained Dynamics](https://mmacklin.com/xpbd.pdf) · Miles Macklin, Matthias Müller and Nuttapong Chentanez · 2016  
*xpbd · constraints · elastic · cloth · physics*

[Back to contents](#contents)

---

<a id="offset-geometric-contact"></a>

## Layered sheet contact

Offsetting mesh faces and bounding each vertex’s travel keeps thin layers from penetrating one another during contact.

**Artist experiment**  
Lift translucent paper leaves from the painting and let them settle into overlapping fans with slivers of light between the folds.

**Implementation**  
Start with separated layers, cull distant contact pairs and budget for the dense contacts created when many sheets stack.

**Try** [Paper Moons](Studies.md#paper-moons)  
**Related looks** Folia · Folds · Selvedge  
**Source** [Offset Geometric Contact](https://ankachan.github.io/Projects/OGC/index.html) · Anka He Chen et al. · 2025  
*collision · cloth · paper · folds · contact*

[Back to contents](#contents)

---

<a id="spline-cloth"></a>

## Silk wrinkles

Quadratic B-spline elements represent smooth bending and capture fine cloth wrinkles with fewer integration samples.

**Artist experiment**  
Suspend a silk panel from the topmost stroke and pass a soft gust along its hem so the painted highlights travel from fold to fold.

**Implementation**  
Profile the implicit solve and contact handling on a small panel or precompute the deformation and sample the live painting through fixed fabric coordinates.

**Try** [Velours](Studies.md#velours)  
**Related looks** Silk · Selvedge · Folds  
**Source** [Efficient B-Spline Finite Elements for Cloth Simulation](https://simulation-intelligence.github.io/BS-Cloth/) · Yuqi Meng et al. · 2026  
*cloth · silk · spline · bending · wrinkles*

[Back to contents](#contents)

---

<a id="keyframe-smoke"></a>

## Smoke choreography

An optimizer adjusts forces over time to guide simulated smoke toward artist-specified density keyframes.

**Artist experiment**  
Draw the painting’s outline in mist, let it disperse and then gather the remaining vapor into the silhouette of the next scene.

**Implementation**  
Fit wind forces offline against low-resolution target masks and replay at the fitted time step to limit drift.

**Try** [Kiln Breath](Studies.md#kiln-breath)  
**Related looks** Smoke · Line Trace  
**Source** [Keyframe Control of Smoke Simulations](https://grail.cs.washington.edu/projects/control/smokeControl.pdf) · Adrien Treuille, Antoine McNamara, Zoran Popović and Jos Stam · 2003  
*smoke · targets · wind · animation · control*

[Back to contents](#contents)

---

<a id="implicit-surface-particles"></a>

## Moving contour beads

Surface constraints keep particles on moving shapes while local repulsion and adaptive particle counts maintain spacing.

**Artist experiment**  
Cover each expanding color contour in pinpoints that divide as the line stretches and fuse into a strand of pearls as it contracts.

**Implementation**  
Limit position corrections where gradients vanish and crossfade new or retiring particles to prevent visible popping.

**Try** [Pollen Atlas](Studies.md#pollen)  
**Related looks** Phosphor · Soundings · Line Trace  
**Source** [Using Particles to Sample and Control Implicit Surfaces](https://www.cs.cmu.edu/~aw/pdf/particles-reprint.pdf) · Andrew P. Witkin and Paul S. Heckbert · 1994  
*particles · surfaces · contours · spacing · implicit*

[Back to contents](#contents)

---

<a id="soap-film-transport"></a>

## Drifting soap films

Coupling surfactant transport to surface tension generates fine currents in a thin liquid film on a sphere.

**Artist experiment**  
Keep the reflected clouds upright while a faint band of violet and gold curls around the rim and drains into a single bright patch.

**Implementation**  
Track film thickness and surfactant on a spherical grid, then shade thickness separately with a filtered interference lookup to avoid flicker.

**Try** [Sky Mantle](Studies.md#sky-mantle)  
**Related looks** Horizon · Prism  
**Source** [Chemomechanical Simulation of Soap Film Flow on Spherical Bubbles](https://cg.informatik.uni-bonn.de/publications/huang-2020-chemomechanical) · Weizhen Huang et al. · 2020  
*bubble · soap · marangoni · iridescence · surface*

[Back to contents](#contents)

---

<a id="saturated-grains"></a>

## Wet sand and sediment

Coupling a lattice fluid to granular material points lets water retention turn loose sand into sticky clumps as it soaks through.

**Artist experiment**  
Wash a translucent tide across a bright ochre bank, leaving scalloped trails of darker sand that slowly crumble at their edges.

**Implementation**  
Track retained liquid separately from mobile water and check total mass on a small beach cross-section before running a larger coupled grid.

**Try** [Placer](Studies.md#placer)  
**Related looks** Silt · Tidal  
**Source** [Volume-Preserving LBM-MPM Coupling for Air-Water-Sand Mixtures](https://lwkobe.github.io/papers/XWYDL2026/) · Xiaoyu Xiao, Haoxiang Wang, Xiaokang Yang, Mathieu Desbrun and Wei Li · 2026  
*sand · grains · water · erosion · mpm · lbm*

[Back to contents](#contents)

---

<a id="adaptive-phase-field-flip"></a>

## Windblown spray

Adaptive particles and a multiresolution grid transport both air and liquid through turbulent interfaces without an explicit surface reconstruction step.

**Artist experiment**  
Spill a waterfall down a bright seam and let its mist roll back against the falling water in windblown curls.

**Implementation**  
This two-phase solve needs adaptive pressure projection, so bake short velocity volumes for playback and tint the spray from the live artwork.

**Try** [Two Rivers](Studies.md#two-rivers)  
**Related looks** Tidal · Undertow III · Coral Current  
**Source** [Adaptive Phase-Field-FLIP for Very Large Scale Two-Phase Fluid Simulation](https://vci.rwth-aachen.de/publication/0594/) · Bernhard Braun, Jan Bender and Nils Thuerey · 2025  
*spray · air · water · waterfall · flip · particles*

[Back to contents](#contents)

---

<a id="guided-wet-foam"></a>

## Bubbles to sea foam

Submerged bubbles interact with a locally simulated flow and become surface-bound foam particles when they rise into open air.

**Artist experiment**  
Raise a string of bubbles through a dark trough and spread them into a lace collar that thins behind the crest.

**Implementation**  
For a lightweight adaptation, guide bubbles with an existing velocity field and cap the surface population by merging distant foam clusters.

**Try** [Blue Hour](Studies.md#blue-hour)  
**Related looks** Tidal · Horizon · Undulate  
**Build guide** [A sea without marching rows](Experiments.md#ocean)  
**Source** [Guided Bubbles and Wet Foam for Realistic Whitewater Simulation](https://alexey.stomakhin.com/research/whitewater.html) · Joel Wretborn, Sean Flynn and Alexey Stomakhin · 2022  
*whitewater · bubbles · foam · ocean · sph*

[Back to contents](#contents)

---

<a id="dispersive-shallows"></a>

## Shoreline refraction

Separating bulk water motion from dispersive surface waves allows a single height field to connect deep-water ripples to shallow sloshing.

**Artist experiment**  
Send a fan of ripples through a deep blue pool and let the crests bunch up and bend around submerged shapes from the painting.

**Implementation**  
Smooth the depth map before solving and handle dry cells explicitly to keep velocities bounded at the shoreline.

**Try** [Blue Hour](Studies.md#blue-hour)  
**Related looks** Tidal · Ripple · Water Caustics  
**Build guide** [A sea without marching rows](Experiments.md#ocean)  
**Source** [Generalizing Shallow Water Simulations with Dispersive Surface Waves](https://research.nvidia.com/labs/prl/shallow-water-simulation/) · Stefan Jeschke and Chris Wojtan · 2023  
*ocean · depth · shoreline · dispersion · wakes*

[Back to contents](#contents)

---

<a id="gas-discharge-emission"></a>

## Plasma light

A local emission model for electrical glow discharge reproduces the distinct appearance of different gases within a volume renderer.

**Artist experiment**  
Let a pale electric core drift along the drawing, surrounded by a wider violet sheath that narrows at sharp bends.

**Implementation**  
Restrict volume sampling to tubes around the curves and animate the input field separately because the emission model alone supplies no moving arc.

**Try** [Cilia](Studies.md#cilia)  
**Related looks** Lumen Vector · Filaments · Line Trace  
**Source** [Modeling and Rendering Glow Discharge](https://iveevi.github.io/glow/) · Venkataram Sivaram, Ravi Ramamoorthi and Tzu-Mao Li · 2025  
*plasma · neon · emission · volume · gas*

[Back to contents](#contents)

---

<a id="cyclogenesis"></a>

## Spiraling storm fronts

Coupled heat, moisture and airborne water and ice particles produce evolving storm bands at multiple atmospheric scales.

**Artist experiment**  
Turn a circular patch of sky into the still eye of a slow storm, pulling cool outer cloud bands around a softly lit interior.

**Implementation**  
Start with cached wind and moisture slices for interactive playback because a full atmospheric volume must resolve processes at several scales.

**Try** [Sky Mantle](Studies.md#sky-mantle)  
**Related looks** Horizon · Smoke · Aurora  
**Source** [Cyclogenesis: Simulating Hurricanes and Tornadoes](https://www.computationalsciences.org/publications/amador-herrera-2024-cyclogenesis.html) · Jorge A. Amador Herrera et al. · 2024  
*weather · cyclone · wind · clouds · vortex*

[Back to contents](#contents)

---

<a id="divide-and-truncate"></a>

## Sliding contact

Dividing space into local zones and limiting motion toward contact surfaces allows objects to slide while guarding against intersections and inverted elements.

**Artist experiment**  
Slide a chain of glass beads under a gauze sheet so each bead lifts a traveling ridge and leaves the fabric unbroken.

**Implementation**  
Maintain valid starting geometry and update nearby contact candidates when rigid bodies, rods and deformable sheets move together.

**Try** [Bellows](Studies.md#bellows)  
**Related looks** Selvedge · Atelier · Mesh  
**Source** [Divide and Truncate: A Penetration and Inversion Free Framework for Coupled Multi-physics Systems](https://ankachan.github.io/Projects/DAT/) · Anka He Chen, Jerry Hsu, Youssef Ayman and Miles Macklin · 2026  
*contact · collision · cloth · rods · softbody · rigid*

[Back to contents](#contents)

---

<a id="augmented-vertex-block-descent"></a>

## Stacking and hinged motion

An augmented Lagrangian update adds hard constraints to vertex block descent for frictional stacks, articulated joints and contact between stiff and soft bodies.

**Artist experiment**  
Hinge the outlined tiles at their corners, then tip the whole panel just enough for rows to sag, knock and settle against one another.

**Implementation**  
Prototype a few planar bodies with bounded contact counts and test stack drift over a long loop before increasing the number of tiles.

**Try** [Hard Rain](Studies.md#hard-rain)  
**Related looks** White Box · Atelier · Folia  
**Source** [Augmented Vertex Block Descent](https://graphics.cs.utah.edu/research/projects/avbd/) · Chris Giles, Elie Diaz and Cem Yuksel · 2025  
*rigid · joints · friction · collision · stacking*

[Back to contents](#contents)

---

<a id="small-step-constraints"></a>

## Elastic rebound

Several short XPBD steps with one constraint iteration each reduced damping and constraint errors in the tested systems at similar solver effort.

**Artist experiment**  
Suspend a chain of colored beads between two peaks and let a gentle tap travel to the far end and back in diminishing arcs.

**Implementation**  
Benchmark equal iteration budgets across substep counts and account for the extra cost of integration and collision updates on each step.

**Try** [Soft Jade](Studies.md#soft-jade)  
**Related looks** Suture · Filaments · Atelier  
**Build guide** [A soft sculpture from a drawing](Experiments.md#soft-sculpture)  
**Source** [Small Steps in Physics Simulation](https://mmacklin.com/smallsteps.pdf) · Miles Macklin et al. · 2019  
*xpbd · timestep · damping · rebound · cloth*

[Back to contents](#contents)

---

<a id="texture-grid-fluid"></a>

## Swirling dye on a grid

A sequence of GPU texture passes transports fluid, adds forces and subtracts a pressure gradient to reduce velocity divergence.

**Artist experiment**  
Let neighboring pools of pigment trade fine strands as a moving light stirs their border, with quiet areas preserving the original detail.

**Implementation**  
Run velocity and pressure on a coarse grid, carry color at display resolution and measure residual divergence before trimming pressure iterations.

**Try** [Smoke Iris](Studies.md#smoke-iris)  
**Related looks** Marbling · Smoke · Atelier  
**Build guide** [Watercolor that carries the image](Experiments.md#pigment)  
**Source** [Chapter 38. Fast Fluid Dynamics Simulation on the GPU](https://developer.nvidia.com/gpugems/gpugems/part-vi-beyond-triangles/chapter-38-fast-fluid-dynamics-simulation-gpu) · Mark J. Harris · 2004  
*gpu · ink · advection · pressure · smoke · fluid*

[Back to contents](#contents)

---
