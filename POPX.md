[Framespace](README.md)   /   [Studies](Studies.md)   /   [Build guides](Experiments.md)   /   [Index](techniques-v1.json)

# POPX and soft bodies

24 references. **Try** opens a related Studio study. Each experiment describes further work for a renderer.

Mini UV’s [installation notes](https://popx.tools/learn/installation) distinguish the tools available for TouchDesigner from the Windows and NVIDIA RTX requirements of Aura. These entries refer to the [1.5.3 documentation](https://popx.tools/changelog). No POPX operators or renderer ship in this library.

## Choose by input

| Input | First approach | Test |
| --- | --- | --- |
| Closed volume | [Turn a solid into a soft body](POPX.md#volume-cage) | Thin parts survive an impact |
| Dense decorative mesh | [Drive a dense skin cheaply](POPX.md#bind-once) | Neighboring pieces stay independent |
| Flat SVG region | [Give a surface physical structure](POPX.md#build-constraints) | An inflated shell holds its border |
| Grain-filled membrane | [Couple particles and meshes](POPX.md#nexus-contacts) | Grains remain inside as it flexes |
| Open stroke | [Direct wax, hair and velvet](POPX.md#material-attributes) | Fibers keep their tangent at sharp turns |

Start with [A soft sculpture from a drawing](Experiments.md#soft-sculpture) or [Jade, honey and wax](Experiments.md#jade).

## Contents

- [Turn a solid into a soft body](POPX.md#volume-cage) · 2026
- [Make a light collision proxy](POPX.md#sim-remesh) · 2026
- [Drive a dense skin cheaply](POPX.md#bind-once) · 2026
- [Give a surface physical structure](POPX.md#build-constraints) · 2026
- [Paint the stiffness](POPX.md#paint-stiffness) · 2026
- [Different objects in one solve](POPX.md#combine-constraints) · 2026
- [Couple particles and meshes](POPX.md#nexus-contacts) · 2026
- [Fill closed shapes with particles](POPX.md#particle-fill) · 2026
- [Finish the deformed surface](POPX.md#display-skin) · 2026
- [Test small scenes before scaling](POPX.md#soft-body-examples) · 2026
- [One obstacle for several effects](POPX.md#shared-distance) · 2026
- [A changing particle packing](POPX.md#fill-by-distance) · 2026
- [Particle liquid without a full grid](POPX.md#local-density) · 2026
- [Two-way velocity transfer](POPX.md#velocity-exchange) · 2026
- [Smoke that expands with the plume](POPX.md#moving-smoke-bricks) · 2026
- [Light a volume around solids](POPX.md#depth-smoke) · 2026
- [Direct wax, hair and velvet](POPX.md#material-attributes) · 2026
- [One point stream, many finishes](POPX.md#point-geometry) · 2026
- [Direct lamps by material](POPX.md#separate-contributions) · 2026
- [Focus light onto a receiver](POPX.md#aura-transport) · 2026
- [Keep moving filaments clean](POPX.md#strand-history) · 2026
- [Elasticity from a point cloud](POPX.md#shape-matching) · 2005
- [Separate simulation and skin](POPX.md#tet-embedding) · Manual
- [Choose shell or solid](POPX.md#deformable-authoring) · Manual

<a id="volume-cage"></a>

## Turn a solid into a soft body

Flesh embeds each connected body in an internal tetrahedral lattice and solves a Neo-Hookean elastic solid while preserving the display mesh.

**Artist experiment**  
Let a jade sculpture land on its side. The belly settles first and the thin tips wobble a moment longer.

**Implementation**  
Check for interior volume and disconnected parts. Resolve thin features in the cage, then tune stiffness, volume response, damping and contact radius separately.

**Try** [Soft Jade](Studies.md#soft-jade)  
**Related looks** Atelier · White Box  
**Build guide** [A soft sculpture from a drawing](Experiments.md#soft-sculpture)  
**Source** [POPX · Flesh](https://popx.tools/docs/simulations/flesh) · Mini UV · 2026  
*solid · elastic · tetrahedra · collisions · skinning*

[Back to contents](#contents)

---

<a id="sim-remesh"></a>

## Make a light collision proxy

Uniform or curvature-dependent remeshing redistributes triangle size and transfers surface attributes.

**Artist experiment**  
Simplify a carved figure for contact while preserving the exact profile of its visible curls.

**Implementation**  
Preserve component IDs and boundaries. Check narrow gaps against target edge length and inspect lost features before binding.

**Try** [Soft Jade](Studies.md#soft-jade)  
**Related looks** Vellum · Atelier  
**Build guide** [A soft sculpture from a drawing](Experiments.md#soft-sculpture)  
**Source** [POPX · Remesh](https://www.popx.tools/docs/tools/remesh) · Mini UV · 2026  
*mesh · sampling · triangles · proxy · shape*

[Back to contents](#contents)

---

<a id="bind-once"></a>

## Drive a dense skin cheaply

A one-time capture binds vertices to nearby rest points, then blends local transformations from the moving lattice.

**Artist experiment**  
Move a densely stitched sleeve with a handful of flexing guides while its embroidery follows.

**Implementation**  
Cap influences, normalize weights, isolate pieces and recapture when rest positions or topology change.

**Try** [Soft Jade](Studies.md#soft-jade)  
**Related looks** Selvedge · Atelier  
**Build guide** [A soft sculpture from a drawing](Experiments.md#soft-sculpture)  
**Source** [POPX · Point Deform](https://popx.tools/docs/tools/point-deform) · Mini UV · 2026  
*lattice · capture · geometry · performance · binding*

[Back to contents](#contents)

---

<a id="build-constraints"></a>

## Give a surface physical structure

Constraints creates a point stream with mass and thickness and separate constraint records for stretch, bend, pressure, pins and other relationships.

**Artist experiment**  
Pin the gold rim of a painted panel and let the middle inflate into a translucent pillow.

**Implementation**  
Use closed oriented surfaces for volume pressure. Treat open strokes as rods and open sheets as cloth.

**Try** [Bellows](Studies.md#bellows)  
**Related looks** Folia · Atelier  
**Build guide** [A stitched skin full of grains](Experiments.md#breathing-cloth)  
**Source** [POPX · Constraints](https://www.popx.tools/docs/tools/constraints) · Mini UV · 2026  
*elastic · pressure · pins · cloth · strings*

[Back to contents](#contents)

---

<a id="paint-stiffness"></a>

## Paint the stiffness

A spatial attribute map can modify per-constraint properties using values from the points involved.

**Artist experiment**  
Let ochre paint behave like firm wax and blue paint like jelly, with a gradual transition across the same piece.

**Implementation**  
Smooth the control map before translating values to physical units. Keep anchors separate from stiffness.

**Try** [Soft Jade](Studies.md#soft-jade)  
**Related looks** Atelier · Vellum  
**Build guide** [A stitched skin full of grains](Experiments.md#breathing-cloth)  
**Source** [POPX · Constraint Property](https://popx.tools/docs/tools/constraint-property) · Mini UV · 2026  
*attributes · maps · softness · rest · shape*

[Back to contents](#contents)

---

<a id="combine-constraints"></a>

## Different objects in one solve

The merge stage renumbers references when combining multiple object streams, retaining each part’s original constraints.

**Artist experiment**  
Drop polished stones onto a suspended sheet threaded with loose strands. Let each object disturb the others.

**Implementation**  
Preserve group and piece identity across remapping and test each component on its own before introducing contacts.

**Try** [Felt Room](Studies.md#felt-room)  
**Related looks** White Box · Atelier  
**Build guide** [A stitched skin full of grains](Experiments.md#breathing-cloth)  
**Source** [POPX · Constraints Merge](https://popx.tools/docs/tools/constraints-merge) · Mini UV · 2026  
*coupling · cloth · hair · rigid · constraints*

[Back to contents](#contents)

---

<a id="nexus-contacts"></a>

## Couple particles and meshes

Nexus combines constraints with mesh and field contacts, particle interactions and adaptive time subdivision.

**Artist experiment**  
Roll grains down a sagging membrane, gathering them in depressions that deepen as the pile shifts.

**Implementation**  
Measure maximum displacement per step against contact radius, track overflowing neighbor lists and budget separate passes for self-contact.

**Try** [Soft Jade](Studies.md#soft-jade)  
**Related looks** Atelier · White Box · Silt  
**Build guide** [A soft sculpture from a drawing](Experiments.md#soft-sculpture) · [A stitched skin full of grains](Experiments.md#breathing-cloth)  
**Source** [POPX · Nexus](https://popx.tools/docs/simulations/nexus) · Mini UV · 2026  
*collisions · substeps · self-contact · fluid · grains*

[Back to contents](#contents)

---

<a id="particle-fill"></a>

## Fill closed shapes with particles

A solid can be seeded on a lattice, or selected points can become grains or fluid particles with contact attributes.

**Artist experiment**  
Fill a letter with sand and let one seam release a thin stream into the letter below.

**Implementation**  
Require a closed shell for interior seeding. Check initial overlaps, radius and mass when reducing spacing.

**Try** [Placer](Studies.md#placer)  
**Related looks** Silt · Phosphor · Atelier  
**Build guide** [A stitched skin full of grains](Experiments.md#breathing-cloth)  
**Source** [POPX · Particle Source](https://www.popx.tools/docs/generators/particle-source) · Mini UV · 2026  
*packing · grains · particle · friction · geometry*

[Back to contents](#contents)

---

<a id="display-skin"></a>

## Finish the deformed surface

The solver output can be welded, smoothed and subdivided for display with control over visible creases.

**Artist experiment**  
Join the edges of two sheets into one softly quilted cushion while keeping its stitched channels crisp.

**Implementation**  
Run after the solve and preserve the lower-resolution contact surface. Inspect seams under backlighting.

**Try** [Felt Room](Studies.md#felt-room)  
**Related looks** White Box · Folia  
**Build guide** [A stitched skin full of grains](Experiments.md#breathing-cloth)  
**Source** [POPX · Nexus Postprocess](https://popx.tools/docs/tools/nexus-postprocess) · Mini UV · 2026  
*surface · seams · weld · subdivision · cloth*

[Back to contents](#contents)

---

<a id="soft-body-examples"></a>

## Test small scenes before scaling

Published examples isolate interactions including a grabbable elastic object, a pressure-inflated shell and a detailed surface driven by a much simpler mesh.

**Artist experiment**  
Test one bead, one pillow and one trembling petal together under a single passing light.

**Implementation**  
Compare identical drops at two proxy sizes and check contact, rest-shape recovery and loss of decorative detail.

**Try** [Felt Room](Studies.md#felt-room)  
**Related looks** White Box · Atelier  
**Source** [POPX · Examples](https://popx.tools/learn/examples) · Mini UV · 2026  
*examples · cloth · pressure · grab · lattice*

[Back to contents](#contents)

---

<a id="shared-distance"></a>

## One obstacle for several effects

A voxel field may carry distance, gradient, velocity, weight and color together and combine signed-distance shapes.

**Artist experiment**  
Make sparks rebound, fog part and light pool at exactly the same boundary.

**Implementation**  
Specify sign, coordinate units and outward normal direction. Check thin strokes survive resampling.

**Try** [Starling](Studies.md#starling)  
**Related looks** Atelier · Smoke · Phosphor  
**Build guide** [Currents that belong to the drawing](Experiments.md#drawn-currents)  
**Source** [POPX · Field](https://www.popx.tools/docs/fields/field) · Mini UV · 2026  
*distance · velocity · collisions · field · sdf*

[Back to contents](#contents)

---

<a id="fill-by-distance"></a>

## A changing particle packing

Seeds follow a distance gradient in the space left to fill and clear a neighborhood as they move.

**Artist experiment**  
Let small pearls find the unoccupied spaces between larger ones, then slowly reopen the gaps.

**Implementation**  
Set the clearance radius against the voxel scale and cap the number of births as space fills.

**Try** [Understory](Studies.md#understory)  
**Related looks** Mycelium · Phosphor  
**Source** [POPX · Field Fill](https://popx.tools/docs/simulations/field-fill) · Mini UV · 2026  
*particles · gradients · seeds · packing · growth*

[Back to contents](#contents)

---

<a id="local-density"></a>

## Particle liquid without a full grid

Point neighbors supply local density and viscosity interactions in a particle fluid solver.

**Artist experiment**  
Send a syrupy stream over the top of a painted ridge and let drops break free at its tip.

**Implementation**  
Match neighbor support to spacing and test density loss around the obstacle boundary.

**Try** [Enamel](Studies.md#enamel)  
**Related looks** Liquid · Tidal  
**Source** [POPX · SPH](https://popx.tools/docs/simulations/sph) · Mini UV · 2026  
*density · viscosity · particles · fluid · gravity*

[Back to contents](#contents)

---

<a id="velocity-exchange"></a>

## Two-way velocity transfer

The operator transfers velocity between particles and a grid that handles pressure, vorticity, viscosity and surface tension.

**Artist experiment**  
Let a transparent pool pick up small strands of dense pigment and carry them down the panel.

**Implementation**  
Compare pressure residuals and particle loss at several grid sizes before adding foam and spray.

**Try** [Enamel](Studies.md#enamel)  
**Related looks** Liquid · Tidal  
**Source** [POPX · FLIP](https://popx.tools/docs/simulations/flip) · Mini UV · 2026  
*surface · tension · viscosity · pressure · particles*

[Back to contents](#contents)

---

<a id="moving-smoke-bricks"></a>

## Smoke that expands with the plume

The operator allocates voxel bricks near active smoke and provides field data, advected particles and a lit render.

**Artist experiment**  
Let a ribbon of pale smoke rise from the brightest line, with copper sparks moving in the very same eddies.

**Implementation**  
Give each active brick a halo for transport, maintain a memory ceiling and retire empty bricks gradually.

**Try** [Patina](Studies.md#patina)  
**Related looks** Smoke · Atelier  
**Build guide** [Smoke with an illuminated interior](Experiments.md#plume)  
**Source** [POPX · Flow](https://www.popx.tools/docs/simulations/flow) · Mini UV · 2026  
*volume · bricks · smoke · fire · trails*

[Back to contents](#contents)

---

<a id="depth-smoke"></a>

## Light a volume around solids

Field Render marches a density field with illumination and can composite it against depth from scene geometry.

**Artist experiment**  
Hide the back half of a plume behind a dark form while a narrow lip of light catches the front.

**Implementation**  
Use common depth units, stop integration at opaque surfaces and compare scattering with absorption under a moving backlight.

**Try** [Kiln Breath](Studies.md#kiln-breath)  
**Related looks** Smoke · Horizon  
**Build guide** [Smoke with an illuminated interior](Experiments.md#plume)  
**Source** [POPX · Field Render](https://popx.tools/docs/fields/field-render) · Mini UV · 2026  
*smoke · volume · depth · anisotropy · scattering*

[Back to contents](#contents)

---

<a id="material-attributes"></a>

## Direct wax, hair and velvet

Material attributes specify scattering amount and color-dependent distance, separate roughness along and around fibers, pigmentation and a sheen lobe.

**Artist experiment**  
Let thin jade tips glow against a dense green core. Keep a hard glint on the polish and a soft rim on adjacent velvet.

**Implementation**  
Calibrate scattering distances to thickness, derive strand tangents from curves and keep surface specular separate from diffuse transport.

**Try** [Velours](Studies.md#velours)  
**Related looks** White Box · Selvedge · Filaments  
**Build guide** [Jade, honey and wax](Experiments.md#jade) · [One stroke into a bundle of fibers](Experiments.md#fiber)  
**Source** [POPX · Material](https://popx.tools/docs/tools/material) · Mini UV · 2026  
*subsurface · jade · hair · sheen · melanin · scattering*

[Back to contents](#contents)

---

<a id="point-geometry"></a>

## One point stream, many finishes

Geometry slots associate materials with instances and can size rendered point spheres using per-point attributes.

**Artist experiment**  
Turn the same cluster into a scatter of polished seeds, from small dark grains to luminous pearls.

**Implementation**  
Keep stable instance IDs and distinguish the visible particle size from its solver radius.

**Try** [Pollen Atlas](Studies.md#pollen)  
**Related looks** Phosphor · Atelier  
**Source** [POPX · Geo](https://popx.tools/docs/tools/geometry) · Mini UV · 2026  
*instances · materials · sprites · radius · hair*

[Back to contents](#contents)

---

<a id="separate-contributions"></a>

## Direct lamps by material

Each light can target selected geometry and control its diffuse, specular and fog contributions independently.

**Artist experiment**  
Light only the edges of the beads while a separate broad amber pool appears in the haze below.

**Implementation**  
Group lights by purpose, inspect contributions in isolation and cap per-pixel work as overlaps grow.

**Try** [Quiet Arcade](Studies.md#quiet-arcade)  
**Related looks** White Box · Horizon  
**Build guide** [Jade, honey and wax](Experiments.md#jade)  
**Source** [POPX · Light](https://popx.tools/docs/tools/light) · Mini UV · 2026  
*lighting · fog · softness · specular · linking*

[Back to contents](#contents)

---

<a id="aura-transport"></a>

## Focus light onto a receiver

Aura offers path-traced and hybrid rendering and a photon budget for focused light landing on diffuse surfaces.

**Artist experiment**  
Let a moving glass bead throw a shrinking amber crescent onto the plaster below, independent of its own highlight.

**Implementation**  
The reference renderer needs Windows and RTX. For a portable prototype, project refracted samples onto a receiver buffer and normalize energy.

**Try** [Gold Split](Studies.md#gold-split)  
**Related looks** Water Caustics · Horizon · Atelier  
**Build guide** [A moving caustic on plaster](Experiments.md#focus)  
**Source** [POPX · Aura](https://popx.tools/docs/tools/aura) · Mini UV · 2026  
*raytracing · caustics · photons · lighting · glass*

[Back to contents](#contents)

---

<a id="strand-history"></a>

## Keep moving filaments clean

The release notes describe correcting temporal artifacts by accounting for individual point motion in animated lines, strands and sprites.

**Artist experiment**  
Keep the tip of a moving copper thread sharply lit without a second ghost thread hanging behind it.

**Implementation**  
Carry previous positions by stable ID, reject history at births and clear reprojected values after large depth changes.

**Try** [Thistledown](Studies.md#thistledown)  
**Related looks** Filaments · Phosphor  
**Build guide** [Currents that belong to the drawing](Experiments.md#drawn-currents) · [One stroke into a bundle of fibers](Experiments.md#fiber)  
**Source** [POPX · Changelog · 1.5.3](https://popx.tools/changelog) · Mini UV · 2026  
*temporal · motion · hair · particles · denoise*

[Back to contents](#contents)

---

<a id="shape-matching"></a>

## Elasticity from a point cloud

Fitting a moving cloud of points to its reference shape supplies goals that restore the body after deformation.

**Artist experiment**  
Let a mass of airborne beads condense into a recognizable shape after every impact.

**Implementation**  
Solve in mass-weighted local groups, stabilize nearly flat neighborhoods and test rotational recovery after an off-axis impact.

**Try** [Soft Jade](Studies.md#soft-jade)  
**Related looks** Atelier · White Box  
**Build guide** [A soft sculpture from a drawing](Experiments.md#soft-sculpture)  
**Source** [Meshless Deformations Based on Shape Matching](https://graphics.stanford.edu/courses/cs468-05-fall/Papers/p471-muller.pdf) · Matthias Müller et al. · 2005  
*shape · matching · elasticity · particles · goal*

[Back to contents](#contents)

---

<a id="tet-embedding"></a>

## Separate simulation and skin

Embedding fine surface vertices in a coarser tetrahedral mesh lets the solver work on far fewer elements.

**Artist experiment**  
Use one broad elastic jelly core to drive a finely carved outer surface with a visible grain.

**Implementation**  
Precompute element IDs and barycentric weights, flag extrapolated vertices and compare silhouette error against a denser reference.

**Try** [Soft Jade](Studies.md#soft-jade)  
**Related looks** Atelier · White Box  
**Build guide** [A soft sculpture from a drawing](Experiments.md#soft-sculpture)  
**Source** [100 x Simulation Speedup with Mesh Embedding](https://matthias-research.github.io/pages/tenMinutePhysics/12-softBodySkinning.pdf) · Matthias Müller · Ten Minute Physics  
*embedding · volume · tetrahedra · skinning · performance*

[Back to contents](#contents)

---

<a id="deformable-authoring"></a>

## Choose shell or solid

A surface and a volumetric deformable use distinct simulation meshes and material descriptions, with state carried by mesh nodes.

**Artist experiment**  
Build a page that flutters around a weighty soft seal, with different mass and compliance for each.

**Implementation**  
Route thin sheets to a surface model and closed solids to volume meshing. Validate overly thin features and total mass.

**Try** [Soft Jade](Studies.md#soft-jade)  
**Related looks** Folia · Atelier  
**Build guide** [A soft sculpture from a drawing](Experiments.md#soft-sculpture)  
**Source** [Deformables](https://docs.nvidia.com/isaaclab/concepts/deformables) · NVIDIA Isaac Lab  
*solid · shell · simulation · topology · mesh*

[Back to contents](#contents)

---
