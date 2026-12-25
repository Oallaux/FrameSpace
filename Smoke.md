[Framespace](README.md)   /   [Studies](Studies.md)   /   [Build guides](Experiments.md)   /   [Index](techniques-v1.json)

# Smoke and fire

20 references. **Try** opens a related Studio study. Each experiment describes further work for a renderer.

## Contents

- [Rolling plume edges](Smoke.md#smoke-vorticity-confinement) · 2001
- [Selective turbulence](Smoke.md#masked-vorticity) · Manual
- [Low-diffusion dye transport](Smoke.md#maccormack-smoke) · 2007
- [Long-lived wisps](Smoke.md#lanczos-advection) · 2026
- [Pressure in narrow passages](Smoke.md#irregular-pressure-projection) · 2010
- [Wakes behind silhouettes](Smoke.md#moving-smoke-obstacles) · Manual
- [Sparse smoke grids](Smoke.md#sparse-pyro-tiles) · Manual
- [Fine wakes on adaptive grids](Smoke.md#cirrus-adaptive-flow-maps) · 2025
- [Turbulent detail synthesis](Smoke.md#wavelet-smoke-detail) · 2008
- [Smoke drawn by hand](Smoke.md#sketch-guided-plumes) · 2025
- [Pigment in moving smoke](Smoke.md#neural-smoke-texture) · 2025
- [Captured smoke motion](Smoke.md#gausmoke-reconstruction) · 2026
- [Relightable smoke playback](Smoke.md#relightable-smoke-cache) · Manual
- [Flame to vapor](Smoke.md#flame-extinction) · 2025
- [Traveling ember fronts](Smoke.md#ember-fronts) · 2026
- [Backlit haze](Smoke.md#directional-volume-scattering) · 2023
- [Layered smoke shadows](Smoke.md#deep-smoke-shadows) · 2000
- [Glow inside dense smoke](Smoke.md#pyro-scatter-cache) · Manual
- [Compact relightable clouds](Smoke.md#scattering-volume-primitives) · 2024
- [Reused volume lighting paths](Smoke.md#volume-path-resampling) · 2021

<a id="smoke-vorticity-confinement"></a>

## Rolling plume edges

A confinement force restores small rolls that a coarse velocity grid loses as it transports smoke.

**Artist experiment**  
Let a slender column of pearl smoke rise from one painted highlight and roll outward into two unequal curls at its crown.

**Implementation**  
Scale the force to cell size, cap the velocity it adds per step and compare against a force-free run to catch runaway spin.

**Try** [Smoke Iris](Studies.md#smoke-iris)  
**Related looks** Smoke · Atelier  
**Source** [Visual Simulation of Smoke](https://www.graphics.stanford.edu/papers/smoke/) · Ronald Fedkiw, Jos Stam and Henrik Wann Jensen · 2001  
*smoke · vorticity · confinement · curls · fluid*

[Back to contents](#contents)

---

<a id="masked-vorticity"></a>

## Selective turbulence

EmberGen can restrict vorticity amplification to selected ranges of temperature or smoke density.

**Artist experiment**  
Keep the young flame smooth and make tiny curls appear only where its hot rim cools into a pale veil.

**Implementation**  
Smooth the mask thresholds and inspect the unlit density field to catch abrupt rings as the plume cools.

**Try** [Kiln Breath](Studies.md#kiln-breath)  
**Related looks** Smoke · Atelier · Phosphor  
**Build guide** [Smoke with an illuminated interior](Experiments.md#plume)  
**Source** [Node List](https://docs.jangafx.com/embergen/pages/references/node_list.html) · JangaFX  
*embergen · smoke · fire · temperature · mask · vorticity*

[Back to contents](#contents)

---

<a id="maccormack-smoke"></a>

## Low-diffusion dye transport

A forward transport pass and a reverse pass estimate interpolation error so the next correction can preserve thin smoke detail.

**Artist experiment**  
Carry a narrow coral thread up through a blue plume and keep the two colors legible as they twist around one another.

**Implementation**  
Clamp corrected density to the donor neighborhood and fall back to first-order transport when a trace crosses a wall.

**Try** [Kiln Breath](Studies.md#kiln-breath)  
**Related looks** Smoke · Marbling · Filaments  
**Build guide** [Smoke with an illuminated interior](Experiments.md#plume)  
**Source** [Chapter 30. Real-Time Simulation and Rendering of 3D Fluids](https://developer.nvidia.com/gpugems/gpugems3/part-v-physics-simulation/chapter-30-real-time-simulation-and-rendering-3d-fluids) · Keenan Crane, Ignacio Llamas and Sarah Tariq · 2007  
*smoke · advection · maccormack · gpu · dye*

[Back to contents](#contents)

---

<a id="lanczos-advection"></a>

## Long-lived wisps

A dimension-split windowed sinc reconstruction reduces energy loss from repeated semi-Lagrangian interpolation.

**Artist experiment**  
Let a single exhale draw a lace fan across a dark panel, keeping little scallops alive long after the source closes.

**Implementation**  
Budget the extra texture reads and test a sharp density edge for ringing or negative values before replacing linear interpolation.

**Try** [Kiln Breath](Studies.md#kiln-breath)  
**Related looks** Smoke · Undertow III  
**Build guide** [Smoke with an illuminated interior](Experiments.md#plume)  
**Source** [Lanczos Advection: Near-Orthogonal Semi-Lagrangian Reconstruction for Fluid Simulation](https://rtg.hufs.ac.kr/publications/SIGRAPHASIA26_lowres.pdf) · Seung-wook Kim and Kiwon Um · 2026  
*lanczos · advection · turbulence · smoke · dissipation*

[Back to contents](#contents)

---

<a id="irregular-pressure-projection"></a>

## Pressure in narrow passages

A multigrid preconditioner accelerates the conjugate gradient solution of the pressure equation on irregular grids with mixed boundary conditions.

**Artist experiment**  
Push a warm breath through the tiny spaces between dark painted leaves and let it widen into still air above them.

**Implementation**  
Preserve narrow channels on coarse levels, handle the pressure null space of sealed cavities and monitor divergence after projection.

**Try** [Kiln Breath](Studies.md#kiln-breath)  
**Related looks** Smoke · Atelier  
**Build guide** [Smoke with an illuminated interior](Experiments.md#plume)  
**Source** [A parallel multigrid Poisson solver for fluids simulation on large grids](https://graphics.cs.wisc.edu/Papers/2010/MST10/) · Aleka McAdams, Eftychios Sifakis and Joseph Teran · 2010  
*pressure · multigrid · projection · boundaries · smoke*

[Back to contents](#contents)

---

<a id="moving-smoke-obstacles"></a>

## Wakes behind silhouettes

Houdini Pyro accepts a signed distance field for solid boundaries and velocity data to describe moving colliders.

**Artist experiment**  
Ease a silhouette through a curtain of mist so its leading edge parts the fog and two soft streams meet in its wake.

**Implementation**  
Compute wall velocity in simulation units, align the distance field to the painting and test for leakage at thin strokes.

**Try** [Bellows](Studies.md#bellows)  
**Related looks** Smoke · Atelier · Folia  
**Build guide** [Smoke with an illuminated interior](Experiments.md#plume)  
**Source** [Pyro Solver geometry node](https://www.sidefx.com/docs/houdini/nodes/sop/pyrosolver.html) · SideFX  
*houdini · smoke · svg · obstacles · collision · sdf*

[Back to contents](#contents)

---

<a id="sparse-pyro-tiles"></a>

## Sparse smoke grids

The sparse Pyro solver limits computation to active tiles around reference fields and expands the region by a configurable margin.

**Artist experiment**  
Let smoke emerge from widely separated pinpricks of gold and build slowly into one canopy above the painting.

**Implementation**  
Pad by the fastest expected travel plus the sampling radius and measure active tile occupancy since a full frame of fog can erase the savings.

**Try** [Kiln Breath](Studies.md#kiln-breath)  
**Related looks** Smoke · Atelier  
**Source** [Sparse vs dense simulations](https://www.sidefx.com/docs/houdini/pyro/sparsity.html) · SideFX  
*houdini · pyro · memory · sparse · tiles · gpu*

[Back to contents](#contents)

---

<a id="cirrus-adaptive-flow-maps"></a>

## Fine wakes on adaptive grids

Cirrus combines long-range grid trajectories with finer particle trajectories that transport impulse and guide local grid refinement.

**Artist experiment**  
Curl two plumes around a moving ring and keep the narrow corkscrew wakes detailed as they trail into open space.

**Implementation**  
Budget particle state and adaptive pressure solves together, then compare wake continuity and peak memory against a fixed grid.

**Try** [Lantern Drift](Studies.md#lantern-drift)  
**Related looks** Smoke · Atelier · Undertow III  
**Source** [Cirrus: Adaptive Hybrid Particle-Grid Flow Maps on GPU](https://wang-mengdi.github.io/proj/25-cirrus/) · Mengdi Wang, Fan Feng, Junlin Li and Bo Zhu · 2025  
*gpu · smoke · adaptive · particles · flow · vortices*

[Back to contents](#contents)

---

<a id="wavelet-smoke-detail"></a>

## Turbulent detail synthesis

Wavelet analysis of a coarse flow estimates where unresolved eddies belong and how much energy to give them.

**Artist experiment**  
Keep the large plume calm while the narrow seam where two currents meet unravels into fine smoke fibers.

**Implementation**  
Carry detail coordinates with the flow, blend resets to hide stretching and suppress frequencies finer than a projected pixel.

**Try** [Kiln Breath](Studies.md#kiln-breath)  
**Related looks** Smoke · Filaments  
**Build guide** [Smoke with an illuminated interior](Experiments.md#plume)  
**Source** [Wavelet Turbulence for Fluid Simulation](https://www.cs.cornell.edu/~tedkim/WTURB/) · Theodore Kim, Nils Thürey, Doug James and Markus Gross · 2008  
*wavelets · smoke · detail · turbulence · upsampling*

[Back to contents](#contents)

---

<a id="sketch-guided-plumes"></a>

## Smoke drawn by hand

The two-stage model uses a sketch to guide a stream function and then generates a velocity field for the smoke simulation.

**Artist experiment**  
Trace one drawn stem with a silver plume, let it divide at the branches and release the tips into free curls.

**Implementation**  
The learned route needs trained models, while a smaller 2D approximation can fit a smooth stream function to sampled stroke tangents.

**Try** [Gilt Edge](Studies.md#gilt-edge)  
**Related looks** Line Trace · Smoke · Lumen Vector  
**Source** [Two-Stage Sketch-Based Smoke Illustration Generation using Stream Function](https://arxiv.org/abs/2510.15873) · Hengyuan Chang, Xiaoxuan Xie, Syuhei Sato and Haoran Xie · 2025  
*sketch · streamlines · smoke · svg · guidance · diffusion*

[Back to contents](#contents)

---

<a id="neural-smoke-texture"></a>

## Pigment in moving smoke

A volumetric neural cellular automaton aligns evolving color and density patterns with the simulated motion of a plume.

**Artist experiment**  
Carry the painting’s dry-brush grain up through a transparent cloud so fine ochre flecks stretch into ribbons and slowly disappear.

**Implementation**  
Budget the learned state per voxel and test temporal drift on a long loop before deploying trained weights.

**Try** [Kiln Breath](Studies.md#kiln-breath)  
**Related looks** Smoke · Brushflow · Watercolor  
**Source** [Volumetric Temporal Texture Synthesis for Smoke Stylization using Neural Cellular Automata](https://arxiv.org/abs/2502.09631) · Dongqing Wang et al. · 2025  
*smoke · neural · texture · pigment · volume · stylization*

[Back to contents](#contents)

---

<a id="gausmoke-reconstruction"></a>

## Captured smoke motion

GauSmoke fits Gaussian primitives to sparse camera views while enforcing physical consistency between smoke density and motion.

**Artist experiment**  
Borrow the irregular rise of a recorded plume and recolor each fold with the local hues of a painted sunrise.

**Implementation**  
Use synchronized views of the same event and fit offline, checking held-out views before converting the result to a playback cache.

**Try** [Kiln Breath](Studies.md#kiln-breath)  
**Related looks** Smoke  
**Source** [GauSmoke: Hybrid Physics-Optical Gaussian Splatting for Sparse Smoke Reconstruction](https://s2026.conference-schedule.org/presentation/?id=papers_868&sess=sess135) · Wenran Zhang et al. · 2026  
*gaussian · smoke · reconstruction · video · density · motion*

[Back to contents](#contents)

---

<a id="relightable-smoke-cache"></a>

## Relightable smoke playback

EmberGen exports processed volume fields to VDB before applying the final shading and lighting.

**Artist experiment**  
Replay one slow rising cloud while the painting’s moving light changes it from moonlit silver to sunlit amber.

**Implementation**  
Convert the cache offline into supported textures, verify orientation and voxel scale and stream a bounded window of frames.

**Try** [Kiln Breath](Studies.md#kiln-breath)  
**Related looks** Smoke · Lumen Vector  
**Source** [VDB Export](https://docs.jangafx.com/embergen/pages/references/How-To%20Guides/exportVDB.html) · JangaFX  
*embergen · vdb · volume · cache · lighting · smoke*

[Back to contents](#contents)

---

<a id="flame-extinction"></a>

## Flame to vapor

Fire-X couples transported gas species to heat release so a simulated flame can fade into smoke and vapor as conditions change.

**Artist experiment**  
Let a fine ember-red stroke cool under a passing wash of blue, leaving a luminous ribbon of steam behind.

**Implementation**  
For a lightweight visual approximation, evolve separate heat and vapor fields and crossfade emission over a cooling interval.

**Try** [Kiln Breath](Studies.md#kiln-breath)  
**Related looks** Smoke · Aura · Atelier  
**Source** [Fire-X: Extinguishing Fire with Stoichiometric Heat Release](https://helgewrede.github.io/firex/) · Helge Wrede et al. · 2025  
*fire · flame · smoke · vapor · cooling*

[Back to contents](#contents)

---

<a id="ember-fronts"></a>

## Traveling ember fronts

Flamescapes combines material-dependent flame fronts with radiant heating and transport of airborne embers.

**Artist experiment**  
Send a quiet line of gold along a painted vein, with a few drifting motes that kindle distant strokes before fading to ash.

**Implementation**  
Use an art-directed arrival-time field along the SVG graph and cap secondary particle births to keep the effect sparse.

**Try** [Kiln Breath](Studies.md#kiln-breath)  
**Related looks** Phosphor · Line Trace · Smoke  
**Source** [Flamescapes: Simulating the Wildlandfire Urban Interface](https://helgewrede.github.io/flamescapes/) · Helge Wrede, Anton R. Wagner et al. · 2026  
*flame · embers · particles · material · smoke*

[Back to contents](#contents)

---

<a id="directional-volume-scattering"></a>

## Backlit haze

The Henyey–Greenstein phase function uses one asymmetry parameter to distribute scattered light between forward and backward directions.

**Artist experiment**  
Pass a low sun behind an ink-dark arch and let the haze brighten most where the viewer looks toward the hidden light.

**Implementation**  
Check the direction convention with frontlit and backlit test views and keep anisotropy away from singular extremes.

**Try** [Kiln Breath](Studies.md#kiln-breath)  
**Related looks** Horizon · Smoke · Aura  
**Source** [Physically Based Rendering, Fourth Edition, 11.3 Phase Functions](https://pbr-book.org/4ed/Volume_Scattering/Phase_Functions) · Matt Pharr, Wenzel Jakob and Greg Humphreys · 2023  
*phase · anisotropy · scattering · smoke · lighting*

[Back to contents](#contents)

---

<a id="deep-smoke-shadows"></a>

## Layered smoke shadows

A deep shadow map stores fractional visibility along each light ray at many depths so translucent layers can shadow one another.

**Artist experiment**  
Place a cool blue fold of smoke behind a thin copper veil and let its shadow deepen only where the folds overlap.

**Implementation**  
For a compact approximation, store cumulative optical depth in light-space slices and test for banding as a narrow plume crosses them.

**Try** [Kiln Breath](Studies.md#kiln-breath)  
**Related looks** Smoke · Horizon  
**Source** [Deep Shadow Maps](https://graphics.stanford.edu/papers/deepshadows/) · Tom Lokovic and Eric Veach · 2000  
*shadow · transmittance · lighting · volume · smoke*

[Back to contents](#contents)

---

<a id="pyro-scatter-cache"></a>

## Glow inside dense smoke

Karma Pyro separates smoke density and flame emission from a baked scatter field that approximates light spreading through the volume.

**Artist experiment**  
Bury a small apricot glow in a dark billow so the core stays hidden and its light rolls gently over nearby folds.

**Implementation**  
Keep emission and extinction separate, refresh the scatter cache when the source moves and compare against a reference to avoid counting light twice.

**Try** [Kiln Breath](Studies.md#kiln-breath)  
**Related looks** Smoke · Aura  
**Build guide** [Smoke with an illuminated interior](Experiments.md#plume)  
**Source** [Karma Pyro Shader VOP node](https://www.sidefx.com/docs/houdini/nodes/vop/kma_pyroshader.html) · SideFX  
*houdini · fire · emission · scattering · pyro · volume*

[Back to contents](#contents)

---

<a id="scattering-volume-primitives"></a>

## Compact relightable clouds

Ray-traced volumetric kernels represent scattering and emitting media with analytic transmission estimates and sampling.

**Artist experiment**  
Suspend a loose bank of luminous cloud above the outline and let a wandering light reveal deep pockets between its layers.

**Implementation**  
Fit primitives offline, accelerate ray intersections and compare thin tendrils against a voxel reference before reducing the kernel count.

**Try** [Sky Mantle](Studies.md#sky-mantle)  
**Related looks** Horizon · Smoke  
**Source** [Don’t Splat your Gaussians: Volumetric Ray-Traced Primitives for Modeling and Rendering Scattering and Emissive Media](https://arcanous98.github.io/projectPages/gaussianVolumes.html) · Jorge Condor et al. · 2024  
*gaussian · scattering · emission · volume · raytracing*

[Back to contents](#contents)

---

<a id="volume-path-resampling"></a>

## Reused volume lighting paths

Spatiotemporal reservoir resampling selects promising light paths through participating media using information from neighboring pixels and earlier frames.

**Artist experiment**  
Let tiny drifting lights illuminate the inside of a broad violet cloud, with soft pools of brightness that follow each light.

**Implementation**  
Track sample weights and discard incompatible history after changes in density or lighting, checking for ghost trails on fast wisps.

**Try** [Kiln Breath](Studies.md#kiln-breath)  
**Related looks** Smoke · Phosphor  
**Source** [Fast Volume Rendering with Spatiotemporal Reservoir Resampling](https://research.nvidia.com/publication/2021-11_fast-volume-rendering-spatiotemporal-reservoir-resampling) · Daqi Lin, Chris Wyman and Cem Yuksel · 2021  
*volume · scattering · lighting · reservoir · restir · smoke*

[Back to contents](#contents)

---
