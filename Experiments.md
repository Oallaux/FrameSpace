[Framespace](README.md)   /   [Studies](Studies.md)   /   [Build guides](Experiments.md)   /   [Index](techniques-v1.json)

# Fourteen experiments for new renderers

These are engineering proposals. Each starts with studies that run today, then lays out an experiment beyond those studies. The performance numbers below are proposed workloads or budgets.

## Contents

- [A soft sculpture from a drawing](Experiments.md#soft-sculpture)
- [A stitched skin full of grains](Experiments.md#breathing-cloth)
- [A million-point target](Experiments.md#particle-budget)
- [Currents that belong to the drawing](Experiments.md#drawn-currents)
- [Smoke with an illuminated interior](Experiments.md#plume)
- [Jade, honey and wax](Experiments.md#jade)
- [One stroke into a bundle of fibers](Experiments.md#fiber)
- [A moving caustic on plaster](Experiments.md#focus)
- [A sea without marching rows](Experiments.md#ocean)
- [Watercolor that carries the image](Experiments.md#pigment)
- [Paper with a hidden lamp](Experiments.md#folds)
- [A projection that survives the room](Experiments.md#surface)
- [A river that turns into smoke](Experiments.md#phase-change)
- [A studio for judging smoke and glass](Experiments.md#trace-room)

## Test setup

Use fixed camera, seed and output size for comparisons. Warm up before recording. Capture frame-time percentiles, peak memory, draw count and any neighbor-list overflows. At 60 fps the entire frame has 16.67 ms. At 30 fps it has 33.33 ms. Include compositing, mapping and preview in that budget. Test both dark and bright artwork. Keep the final warp separate and repeat the shot on the target hardware before setting a client default.

<a id="soft-sculpture"></a>

## A soft sculpture from a drawing

Turn an imported silhouette into a soft form with a detailed skin and a predictable landing.

**Try today**  
[Soft Jade](Studies.md#soft-jade) · [Pomelo](Studies.md#pomelo) · [Felt Room](Studies.md#felt-room)

### Proposed implementation

1. Keep the original drawing and UVs for display. Split connected components. Offer a rod for open strokes, a sheet for open triangles, and an inflated closed shell for filled SVG regions. Ask for thickness before inventing a volume.
2. Build a low-resolution rest mesh for each component. For a watertight solid, tetrahedralize its interior and store each display vertex’s element and four rest weights. Flag points outside the cage and thin features that collapse.
3. For a rapid preview, fit overlapping particle clusters to rest shapes. For the solid version, solve elastic distortion and volume separately. Anchor selected points and move only the simulation proxy.
4. Gather contacts in a grid, skip directly connected neighbors during self-contact and resolve normal separation before friction. Update the skin from the solved cage, recompute normals and clip to the original projection mask.

**Check the result**  
Drop one body on its side, drag the tip and release, then stack eight. Watch for inversion, trapped energy, visibly detached skin and shrinkage after settling.

**Cost and quality**  
Start with collisions between separate pieces. Increase substeps before proxy resolution during a fast impact. Keep thin, fragile sections at finer resolution.

**Technique notes**  
[Make a light collision proxy](POPX.md#sim-remesh) · [Turn a solid into a soft body](POPX.md#volume-cage) · [Drive a dense skin cheaply](POPX.md#bind-once) · [Separate simulation and skin](POPX.md#tet-embedding) · [Elasticity from a point cloud](POPX.md#shape-matching) · [Choose shell or solid](POPX.md#deformable-authoring) · [Couple particles and meshes](POPX.md#nexus-contacts) · [Elastic rebound](Simulation.md#small-step-constraints)

[Contents](#contents)

---

<a id="breathing-cloth"></a>

## A stitched skin full of grains

Let pressure, granular motion and a seam pattern shape one object together.

**Try today**  
[Felt Room](Studies.md#felt-room) · [Hard Rain](Studies.md#hard-rain) · [Placer](Studies.md#placer)

### Proposed implementation

1. Weld two copies of a closed border, reverse the back winding and form interior quilt seams. Verify manifold orientation before enabling volume pressure.
2. Paint stretch and bend compliance separately. Pin the rim and distribute interior mass by rest area. Seed nonoverlapping grains with matching length units.
3. Resolve cloth constraints and grain contacts in shared substeps, returning equal opposing impulses to the skin. Rebuild the visible seam normals after deformation.

**Check the result**  
Invert the bag slowly. The lowest pocket should change, the seam should hold and grains should stay inside even at a fast turn.

**Cost and quality**  
Watch maximum neighbors and contact thickness. Subdivide only the display mesh and turn on extra self-contact passes at folds.

**Technique notes**  
[Give a surface physical structure](POPX.md#build-constraints) · [Paint the stiffness](POPX.md#paint-stiffness) · [Different objects in one solve](POPX.md#combine-constraints) · [Couple particles and meshes](POPX.md#nexus-contacts) · [Fill closed shapes with particles](POPX.md#particle-fill) · [Finish the deformed surface](POPX.md#display-skin) · [Fluid and obstacle feedback](Particles.md#two-way-distance-coupling)

[Contents](#contents)

---

<a id="particle-budget"></a>

## A million-point target

Increase the visible particle population while keeping contact work and pixel overdraw measurable.

**Try today**  
[Starling](Studies.md#starling) · [Downpour](Studies.md#downpour) · [Wake Lace](Studies.md#wake-lace)

### Proposed implementation

1. Allocate fixed-capacity particle arrays with position, velocity, age and stable ID. Recycle dead slots. Use a small interacting population to drive a larger population of tracers without pairwise contacts.
2. Bin interacting particles by cell key. For a cell as wide as the interaction radius, inspect adjacent cells and verify actual distance. Record overflows and maximum cell occupancy rather than silently discarding contacts.
3. Cull clusters against the calibrated mask, compact visible ranges and generate draw counts on the GPU. Align stretched footprints with velocity and conserve brightness as a trail grows.
4. Use additive accumulation for sparks, weighted blending for diffuse mist and a bounded depth list for near transparent beads. Compare against sorted reference frames in the densest tile.

**Check the result**  
Sweep 65,536 through 262,144 to 1,048,576 live points as test targets. Record GPU simulation and draw time separately for uniform and tightly clustered cases. Check for holes, flicker, clipping and sudden loss of opacity.

**Cost and quality**  
A million 32-byte records in two buffers occupy 64 MiB before sorting, history or rendering. Reduce tracer overdraw and footprint before degrading contact accuracy.

**Technique notes**  
[Reusable particle pools](Particles.md#gpu-particle-pool) · [Sorted cell collisions](Particles.md#sorted-cell-contact) · [Sparse collision hashing](Particles.md#sparse-collision-hash) · [Compressed neighbor clusters](Particles.md#compressed-neighbor-clusters) · [GPU-driven draw batches](Particles.md#metal-indirect-batches) · [Twist-resistant trails](Particles.md#elliptical-trail-ribbons) · [Layered transparency on Metal](Particles.md#metal-tile-transparency) · [Weighted particle transparency](Particles.md#weighted-particle-transparency)

[Contents](#contents)

---

<a id="drawn-currents"></a>

## Currents that belong to the drawing

Make wave crests both follow and depart from irregular painted boundaries.

**Try today**  
[Wake Lace](Studies.md#wake-lace) · [Two Rivers](Studies.md#two-rivers) · [Starling](Studies.md#starling)

### Proposed implementation

1. Build a signed field for closed regions and an unsigned distance plus tangent for open strokes. Keep a separate exact edge for compositing.
2. Launch a crest using distance from its seed line. Advect its phase in a curl field shaped by local hue, then blend velocity toward the stroke tangent near the wall.
3. Let a small fraction detach into the wake. Preserve stable birth colors, reject expired history and vary age so the whole frame never restarts together.

**Check the result**  
Rotate and mirror the input. Emission should rotate with it, opposite regions should sustain independent currents and the physical mask should remain fixed.

**Cost and quality**  
Cache the static field. Recompute only changing hue and velocity at reduced resolution. Use the final display resolution for point footprints.

**Technique notes**  
[Contour currents](Simulation.md#boundary-curl-noise) · [Preserving sharp corners](Systems.md#sharp-distance-fields) · [One obstacle for several effects](POPX.md#shared-distance) · [Contour-following flocks](Particles.md#contour-flocking) · [Particles with memory](Systems.md#particle-attributes) · [Keep moving filaments clean](POPX.md#strand-history)

[Contents](#contents)

---

<a id="plume"></a>

## Smoke with an illuminated interior

Separate the motion of heavy smoke from wisps and the light that travels through them.

**Try today**  
[Patina](Studies.md#patina) · [Smoke Iris](Studies.md#smoke-iris) · [Kiln Breath](Studies.md#kiln-breath) · [Bellows](Studies.md#bellows)

### Proposed implementation

1. Use independent density, temperature, velocity and pigment fields. Inject along bright SVG strokes, with a short burst at contacts. Set wall velocity from moving obstacles.
2. Advect velocity, apply buoyancy and masked vorticity, then project to a divergence-controlled field. Move density and heat with bounded error correction, falling back near solids. Compare higher-order alternatives on the same plume.
3. Allocate active tiles with a transport margin. Add fine advected detail to the visible density while preserving large curls and the low-resolution collision field.
4. March toward opaque depth, accumulate optical depth and stop when transmittance is negligible. Cache low-frequency in-scattering separately from sharp direct shadows. Advect sparks with the same velocity.

**Check the result**  
Run a cold plume, a hot plume and a moving obstacle. Look for a trailing wake, dark interior, bright rim, believable dissipation and absence of grid boundaries. Cut the emitter and verify the field clears.

**Cost and quality**  
Begin with a 2D velocity slice and layered depth. Compare a sparse 3D version at equal frame time. Trim empty-space work and scatter resolution before reducing pressure quality.

**Technique notes**  
[Smoke that expands with the plume](POPX.md#moving-smoke-bricks) · [Wakes behind silhouettes](Smoke.md#moving-smoke-obstacles) · [Low-diffusion dye transport](Smoke.md#maccormack-smoke) · [Selective turbulence](Smoke.md#masked-vorticity) · [Long-lived wisps](Smoke.md#lanczos-advection) · [Pressure in narrow passages](Smoke.md#irregular-pressure-projection) · [Turbulent detail synthesis](Smoke.md#wavelet-smoke-detail) · [Glow inside dense smoke](Smoke.md#pyro-scatter-cache) · [Light a volume around solids](POPX.md#depth-smoke)

[Contents](#contents)

---

<a id="jade"></a>

## Jade, honey and wax

Make thin features glow from within while the dense center keeps its color.

**Try today**  
[Soft Jade](Studies.md#soft-jade) · [Pomelo](Studies.md#pomelo)

### Proposed implementation

1. Render diffuse irradiance, depth, normals, material ID and specular separately. Estimate thickness along the light path from front and back surfaces, with an artist thickness map for open geometry.
2. Diffuse only the diffuse component with a channel-dependent, depth-aware profile. Set radius in scene units and convert to pixels per view. Reject taps across different pieces and sharp depth discontinuities.
3. Give transmitted light a share of the energy budget and attenuate it with thickness. Use one short warm profile for amber and a green-biased profile for jade. Composite the sharp surface reflection last.

**Check the result**  
Compare a wedge, a sphere and a thin petal at three scales under a moving backlight. Thin tips should transmit more light. Highlights must stay crisp and dark gaps should stay dark.

**Cost and quality**  
Use a separable profile for preview. Compare against an offline reference before adding longer transport paths. Never brighten a silhouette by blurring the final frame.

**Technique notes**  
[Direct wax, hair and velvet](POPX.md#material-attributes) · [Jade relief in one pass](Materials.md#curvature-translucency) · [Two-pass diffusion](Materials.md#separable-diffusion) · [Light through thin skin](Materials.md#thickness-transmittance) · [Crisp and diffuse transmission](Materials.md#hybrid-subsurface) · [Random walks inside wax](Materials.md#subsurface-random-walk) · [Direct lamps by material](POPX.md#separate-contributions)

[Contents](#contents)

---

<a id="fiber"></a>

## One stroke into a bundle of fibers

Transform a drawn curve into a soft moving fringe with clean highlights.

**Try today**  
[Thistledown](Studies.md#thistledown) · [Velours](Studies.md#velours) · [Reed Loom](Studies.md#reed-loom)

### Proposed implementation

1. Resample curves by arc length. Keep roots fixed and simulate a subset of guide strands. Interpolate child strands in a smoothly transported frame.
2. Assign strand radius, pigment concentration, redness and distinct longitudinal and azimuthal widths. Use a broad sheen model on cloth backing.
3. Use explicit ribbons in the foreground and aggregate coverage farther away. Preserve previous positions per point and reject temporal history on regenerated hairs.

**Check the result**  
Turn the key lamp through a half-circle. Glints should follow tangent direction without popping at inflections. Check for missing tips and ghosting after a sudden stop.

**Cost and quality**  
Reduce the child count with distance while preserving total coverage. Keep explicit geometry only where it changes the silhouette.

**Technique notes**  
[Direct wax, hair and velvet](POPX.md#material-attributes) · [Melanin and strand roughness](Materials.md#pigmented-curves) · [Tilted cuticle glints](Materials.md#elliptical-fibers) · [Light inside dense fibers](Materials.md#fiber-volume-scattering) · [Velvet grazing light](Materials.md#microfacet-sheen) · [Procedural strand geometry](Particles.md#metal-procedural-strands) · [Keep moving filaments clean](POPX.md#strand-history)

[Contents](#contents)

---

<a id="focus"></a>

## A moving caustic on plaster

Make a glass object cast focused light onto a separate wall or floor.

**Try today**  
[Sea Window](Studies.md#sea-window) · [Gold Split](Studies.md#gold-split) · [Meniscus](Studies.md#meniscus)

### Proposed implementation

1. Sample an emitter over a refracting surface. Send refracted directions to a separate receiver plane or depth representation. Discard paths behind the light or outside the receiver.
2. Estimate the footprint from neighboring hits. Spread energy over that area, limit unstable spikes near folds and conserve total flux as density changes.
3. Apply receiver reflectance and visibility before tone mapping. Keep artistic upright cloud refraction inside the glass separate from the focused pattern landing behind it.

**Check the result**  
Move the lamp, then the glass, then the receiving surface independently. The caustic must follow the geometry and vanish on an occluded receiver.

**Cost and quality**  
Use a half-resolution receiver for preview and reserve fine samples for high curvature. Compare a static reference against a moving sequence for boiling highlights.

**Technique notes**  
[Focus light onto a receiver](POPX.md#aura-transport) · [Depth-aware glass](Light.md#newton-refraction) · [Caustics cast by glass](Materials.md#mesh-photon-footprints) · [Ripples cast onto walls](Materials.md#cascaded-water-caustics) · [Sculpted caustics](Light.md#goal-based-caustics) · [Soap-film iridescence](Light.md#thin-film-interference)

[Contents](#contents)

---

<a id="ocean"></a>

## A sea without marching rows

Make irregular groups of swell, spray and illumination move independently.

**Try today**  
[Sky Mantle](Studies.md#sky-mantle) · [Blue Hour](Studies.md#blue-hour) · [Backwash](Studies.md#backwash)

### Proposed implementation

1. Cross a long swell with a shorter independent wind sea. Give wave packets different directions, bands and group speeds, and use a common timebase for geometry and normals.
2. Spawn foam from local breaking cues, then advect and decay it. Fade subpixel normals into roughness toward the horizon.
3. Drive shafts from a cloud visibility mask that also accounts for objects in front of the sun. Keep the projection outline and horizon fixed.

**Check the result**  
Watch a five-minute shot and a sped-up replay. Reject evenly repeated ridges, a crawling horizon, stationary foam or rays painted across the front of opaque forms.

**Cost and quality**  
Evaluate low-frequency displacement sparsely. Reserve fine normals and expensive shadow integration for visible areas.

**Technique notes**  
[Crossing swells](Simulation.md#water-wave-packets) · [Shoreline refraction](Simulation.md#dispersive-shallows) · [Ocean horizon lighting](Light.md#ocean-surface-detail) · [Whitecap coverage](Light.md#whitecap-coverage) · [Bubbles to sea foam](Simulation.md#guided-wet-foam) · [Cloud interiors](Light.md#cloud-distance-skipping) · [Crepuscular rays](Light.md#radial-light-shafts)

[Contents](#contents)

---

<a id="pigment"></a>

## Watercolor that carries the image

Make pigment, water and the paper react on different timescales.

**Try today**  
[Lake Stain](Studies.md#lake-stain) · [Salt Garden](Studies.md#salt-garden) · [Cold Wax](Studies.md#cold-wax)

### Proposed implementation

1. Seed color from the chosen underlayer in registered painting coordinates. Store mobile pigment, settled pigment, water depth and paper capacity separately.
2. Transport wet pigment with bounded outflow, letting capillary uptake and gravity compete. Deposit pigment where the wet edge recedes and reuse dry color on later passes.
3. Model absorption in pigment space, then add paper grain and a narrow wet reflection. Preserve the original value structure at low effect strength.

**Check the result**  
Use an asymmetric color chart with a horizontal line. A droplet must pick up the correct local hue and leave a stain. At zero strength the registered source must survive unchanged.

**Cost and quality**  
Evolve water and pigment at a lower resolution with edge-aware reconstruction. Keep paper grain fixed to the final UVs.

**Technique notes**  
[Wet pigment drips](Simulation.md#dripping-thin-films) · [Layered watercolor glazes](Design.md#watercolor-glazes) · [Pigment-aware color mixing](Design.md#latent-pigment-mixing) · [Swirling dye on a grid](Simulation.md#texture-grid-fluid) · [Feedback across passes](Systems.md#persistent-passes)

[Contents](#contents)

---

<a id="folds"></a>

## Paper with a hidden lamp

Link a pattern of cuts to the path of a moving light.

**Try today**  
[Nacre](Studies.md#nacre) · [Slip Fault](Studies.md#slip-fault) · [Paper Moons](Studies.md#paper-moons)

### Proposed implementation

1. Triangulate panels once, reserve hinge edges and decide where gaps may open. Keep cuts away from the projection border.
2. Propagate small delayed hinge rotations from several independent origins, limit them before intersection and drive seam intensity from aperture.
3. Keep shadows anchored to the receiving surface. Vary penumbra with blocker separation and preserve sharp contact.

**Check the result**  
Pause at the deepest opening and inspect backfaces, seam leakage and panel overlap. Change the seed and confirm that motion can originate away from corners.

**Cost and quality**  
Precompute adjacency and hinge weights. Share lighting between panels where the depth is smooth.

**Technique notes**  
[Hinged kirigami](Design.md#hinged-kirigami) · [Curved crease mechanics](Design.md#curved-crease-materials) · [Interlocking tile deformation](Design.md#interlocking-tile-warp) · [Contact-hardening shadows](Light.md#contact-soft-shadows)

[Contents](#contents)

---

<a id="surface"></a>

## A projection that survives the room

Keep the artwork aligned and preserve subtle color on a painted surface.

**Try today**  
[Daybreak](Studies.md#daybreak) · [Gilt Edge](Studies.md#gilt-edge)

### Proposed implementation

1. Keep the manual warp, physical silhouette and scene simulation in separate coordinate systems. Capture a reference grid and color chart under the actual room lighting.
2. Measure the darkest reachable black and local color range. Fit bounded correction on a subset of samples and hold out other samples for validation.
3. Apply the measured display transform once at the output and store it per installation. Never move a physical mask to follow a visual effect.

**Check the result**  
Compare corner locations, central landmarks, neutral ramps and warm-to-cool crossfades before and after. Revert to the saved calibration if color improves at the cost of registration.

**Cost and quality**  
Bake static correction into bounded textures. Require explicit operator approval for calibration changes and keep camera captures local.

**Technique notes**  
[Geometry and color together](Projection.md#joint-compensation) · [Color on real pigments](Projection.md#spectral-calibration) · [Closed-loop appearance](Projection.md#appearance-feedback) · [Painting-aware bounce](Projection.md#projector-inverse-transport) · [A consistent display path](Systems.md#display-transform)

[Contents](#contents)

---

<a id="phase-change"></a>

## A river that turns into smoke

Give a painting three related states, from falling beads through a continuous liquid skin into a glowing plume.

**Try today**  
[Downpour](Studies.md#downpour) · [Blue Hour](Studies.md#blue-hour) · [Smoke Iris](Studies.md#smoke-iris) · [Starling](Studies.md#starling)

### Proposed implementation

1. Convert the source into one field with padded bounds. Use separate coordinates for simulation, artwork and projector. Test a marked upper-left corner and an off-center obstacle before applying any force.
2. Use local particle density and pressure to gather drops. Set slip by material. Splat mass into a scalar volume using the same transform and reconstruct a surface at a controlled threshold. Stabilize the threshold before animating it.
3. Select only fast, exposed particles as plume sources. Transfer a controlled fraction into smoke and heat. Use a separate projected gas velocity and seed fine tracers in that field. This phase change is an artistic coupling rule.
4. Render sparse drops as particles, the connected core as a surface and airborne density as a volume. Blend by normalized ownership weights so a droplet cannot remain fully visible in all three passes.

**Check the result**  
Freeze a frame and switch representation. The same crest must occupy the same place in each pass. Double particle count at fixed total mass, then verify the silhouette and average brightness.

**Cost and quality**  
Cache static obstacles. Budget SPH for a small interacting core and sample cheaper tracers from its velocity. Reduce 3D depth before reducing the resolution of the physical mask.

**Technique notes**  
[Particle-borne water](Pelz.md#pelz-sph) · [Slip, grip and scale](Pelz.md#pelz-contact) · [From droplets to one skin](Pelz.md#density-bridge) · [Geometry into a collision field](Pelz.md#pelz-voxelize) · [Points into vapor](Pelz.md#pelz-cloud) · [Buoyancy, fire and dye](Pelz.md#pelz-fire) · [Sparks with a shared current](Pelz.md#pelz-tracers) · [Backlight and flame color](Pelz.md#pelz-volume) · [One texture, two renderings](Pelz.md#pelz-density-mode)

[Contents](#contents)

---

<a id="trace-room"></a>

## A studio for judging smoke and glass

Build a matched fast preview and converged reference for one volume, one reflective form and a receiving wall.

**Try today**  
[Sea Window](Studies.md#sea-window) · [Soft Jade](Studies.md#soft-jade) · [Patina](Studies.md#patina)

### Proposed implementation

1. Lock the camera, exposure, source bounds and seed. Use a neutral receiver, a narrow side emitter and one moving backlight. Keep each lamp contribution inspectable.
2. For the moving pass, integrate front to back with depth termination. Estimate transmittance through each step from extinction times step length. Keep emission separate from scattered light, and attenuate the background once.
3. For the reference, freeze every moving input and progressively accumulate independent paths in linear space. Reset after any edit. Retain depth, normal and material views next to the beauty image.
4. Inspect the difference at identical exposure. Adjust density first, then anisotropy, then indirect fill, then the coat and receiver caustic. Allow a separate static reference tier when live tracing cannot meet the display budget.

**Check the result**  
Double the march step count at a fixed viewing distance. Average attenuation should stay similar. Move the lamp and check for stale illumination, then reopen the full scene and inspect the shadow of the camera-hidden front wall.

**Cost and quality**  
On an M1-class target start with half-resolution light integration and full-resolution composition. Measure frame time and capture noise at equal sampling budgets. Keep vendor-specific acceleration optional.

**Technique notes**  
[Still reference and moving preview](Pelz.md#pelz-accumulate) · [Points, strands and faces](Pelz.md#pelz-geometry) · [A clear finish above a rough body](Pelz.md#pelz-coat) · [Lighting from a shape](Pelz.md#pelz-emitter) · [Haze, soot and hot cores](Pelz.md#pelz-phase) · [A reference for soft volume light](Pelz.md#pelz-voltrace) · [Trim unused light paths](Pelz.md#pelz-specialize) · [Inspect what the renderer sees](Pelz.md#pelz-passes) · [Open a wall for the camera](Pelz.md#pelz-visibility)

[Contents](#contents)

---
