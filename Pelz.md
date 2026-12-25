[Framespace](README.md)   /   [Studies](Studies.md)   /   [Build guides](Experiments.md)   /   [Index](techniques-v1.json)

# Josef Pelz · SPH, T3D and Pathtracer

20 references. **Try** opens a related Studio study. Each experiment describes further work for a renderer.

## How the three systems connect

The particle solver supplies discrete positions and a density field. A volume workflow can treat this density as a surface or use selected events to emit smoke. A separate renderer decides how the resulting volume, curves and solids receive light.

| Stage | Read first | Keep fixed |
|---|---|---|
| SPH 1.2.5 | [From droplets to one skin](Pelz.md#density-bridge) and [Slip, grip and scale](Pelz.md#pelz-contact) | Smoothing radius, contact scale, grid bounds |
| T3D 1.14.1 | [Buoyancy, fire and dye](Pelz.md#pelz-fire) and [Backlight and flame color](Pelz.md#pelz-volume) | Obstacle and velocity transforms, channel meanings |
| Pathtracer 3.1 | [One texture, two renderings](Pelz.md#pelz-density-mode) and [Still reference and moving preview](Pelz.md#pelz-accumulate) | Camera, material response, exposure |

See the [Mac setup notes](https://pathtracer.josefpelz.com/getting-started/) for Pelz’s software tracing path. The optional DLSS implementation has separate hardware requirements. The [3.1.3 release notes](https://pathtracer.josefpelz.com/release-notes/3.1.3/) describe a later release. The sources below are outside tools. Studio studies use the renderers installed on the Mac.

## Try the engineering sequence

1. [A river that turns into smoke](Experiments.md#phase-change) collects the density, velocity and obstacle interfaces.
2. [A studio for judging smoke and glass](Experiments.md#trace-room) compares moving previews against an accumulated reference.

Reference posts on Patreon may require access. The operator manuals are public.

## Contents

- [Particle-borne water](Pelz.md#pelz-sph) · 2025
- [Slip, grip and scale](Pelz.md#pelz-contact) · 2026
- [From droplets to one skin](Pelz.md#density-bridge) · 2026
- [Geometry into a collision field](Pelz.md#pelz-voxelize) · Manual
- [Feathering in three dimensions](Pelz.md#pelz-distance) · Manual
- [Points into vapor](Pelz.md#pelz-cloud) · Manual
- [Buoyancy, fire and dye](Pelz.md#pelz-fire) · Manual
- [Extract motion from volume frames](Pelz.md#pelz-flow) · Manual
- [Sparks with a shared current](Pelz.md#pelz-tracers) · Manual
- [Backlight and flame color](Pelz.md#pelz-volume) · Manual
- [A reference for soft volume light](Pelz.md#pelz-voltrace) · Manual
- [One texture, two renderings](Pelz.md#pelz-density-mode) · Manual
- [Haze, soot and hot cores](Pelz.md#pelz-phase) · Manual
- [Points, strands and faces](Pelz.md#pelz-geometry) · Manual
- [A clear finish above a rough body](Pelz.md#pelz-coat) · Manual
- [Lighting from a shape](Pelz.md#pelz-emitter) · Manual
- [Still reference and moving preview](Pelz.md#pelz-accumulate) · Manual
- [Trim unused light paths](Pelz.md#pelz-specialize) · Manual
- [Inspect what the renderer sees](Pelz.md#pelz-passes) · Manual
- [Open a wall for the camera](Pelz.md#pelz-visibility) · 2026

<a id="pelz-sph"></a>

## Particle-borne water

Pelz uses local particle density to drive water motion and offers multiple representations for a boundary, including distance fields.

**Artist experiment**  
Pour a sheet of pearlescent particles down a painted ridge, letting a small group detach from its crest.

**Implementation**  
Match the interaction radius to point spacing and validate occupancy in the densest cell. Check support for the selected collision method on each platform.

**Try** [Smoke Iris](Studies.md#smoke-iris)  
**Related looks** Atelier · Tidal  
**Build guide** [A river that turns into smoke](Experiments.md#phase-change)  
**Source** [SPH · A Tool for Particle Bases Fluid Dynamics](https://www.patreon.com/JosefPelz/posts/sph-tool-for-144909292) · Josef Pelz · 2025  
*fluid · pressure · neighbors · collisions · gravity*

[Back to contents](#contents)

---

<a id="pelz-contact"></a>

## Slip, grip and scale

The update connects contact behavior to surface friction and addresses geometry collisions under uneven scale.

**Artist experiment**  
Let rain slide over polished metal and cling to a rough painted strip beside it.

**Implementation**  
Separate normal damping from tangential friction. Test a stretched sphere, acute seams and fast glancing impacts for leaks.

**Try** [Smoke Iris](Studies.md#smoke-iris)  
**Related looks** Atelier · Phosphor  
**Build guide** [A river that turns into smoke](Experiments.md#phase-change)  
**Source** [SPH · Version 1.2.5 Bug Fix and Friction](https://www.patreon.com/JosefPelz/posts/sph-version-1-2-151969012) · Josef Pelz · 2026  
*collision · friction · geometry · scale · boundaries*

[Back to contents](#contents)

---

<a id="density-bridge"></a>

## From droplets to one skin

SPH can export its particle density into a 3D texture for reconstructing a connected liquid surface.

**Artist experiment**  
Bring a cloud of tiny beads together until their silhouettes merge into a single wobbling lens.

**Implementation**  
Preserve bounds, axis order and units from the particle domain. Test a fixed density threshold at two grid resolutions.

**Try** [Blue Hour](Studies.md#blue-hour)  
**Related looks** Tidal · Liquid  
**Build guide** [A river that turns into smoke](Experiments.md#phase-change)  
**Source** [SPH · Version 1.2 – T3D Output](https://www.patreon.com/JosefPelz/posts/sph-version-1-2-150927566) · Josef Pelz · 2026  
*sph · density · surface · volume · field*

[Back to contents](#contents)

---

<a id="pelz-voxelize"></a>

## Geometry into a collision field

Geometry can be voxelized as a surface, filled region or signed distance field in chosen bounds.

**Artist experiment**  
Build one invisible ridge that interrupts the falling rain and shapes the lower edge of a drifting cloud.

**Implementation**  
Check watertightness and field sign, pad the domain and freeze the conversion until static geometry changes.

**Try** [Smoke Iris](Studies.md#smoke-iris)  
**Related looks** Atelier · Smoke  
**Build guide** [A river that turns into smoke](Experiments.md#phase-change)  
**Source** [Geo To T3D](https://t3d.josefpelz.com/operators/geo_to/) · Josef Pelz  
*sdf · geometry · occupancy · collision · volume*

[Back to contents](#contents)

---

<a id="pelz-distance"></a>

## Feathering in three dimensions

A thresholded volume supplies the occupied cells for computing distance to the nearest filled voxel.

**Artist experiment**  
Suspend a dim halo in the air immediately outside a sculpted contour.

**Implementation**  
Treat distance to occupied cells as unsigned. Retain a separate inside mask or signed field for contact.

**Try** [Pollen Atlas](Studies.md#pollen)  
**Related looks** Phosphor · Line Trace  
**Source** [Distance T3D](https://t3d.josefpelz.com/operators/distance/) · Josef Pelz  
*distance · masks · falloff · volume · threshold*

[Back to contents](#contents)

---

<a id="pelz-cloud"></a>

## Points into vapor

A point cloud contributes to a density texture placed within a reference transform.

**Artist experiment**  
Keep a handful of sharp grains in front of a cloud made from the same points.

**Implementation**  
Normalize density against point count and voxel size. Match the volume transform to the sharp particle draw.

**Try** [Placer](Studies.md#placer)  
**Related looks** Silt · Smoke  
**Build guide** [A river that turns into smoke](Experiments.md#phase-change)  
**Source** [Point Cloud T3D](https://t3d.josefpelz.com/operators/point_cloud/) · Josef Pelz  
*points · fog · voxel · density · particles*

[Back to contents](#contents)

---

<a id="pelz-fire"></a>

## Buoyancy, fire and dye

The solver carries substances through a velocity field with obstacles and forces, with an additional combustion model and a separate rendering output.

**Artist experiment**  
Let a cool ink stream turn into a curling ember plume where it touches a gold stroke.

**Implementation**  
Track simulation channels separately from display channels. Test open boundaries and monitor pressure error when heat expansion increases.

**Try** [Smoke Iris](Studies.md#smoke-iris)  
**Related looks** Smoke · Atelier  
**Build guide** [A river that turns into smoke](Experiments.md#phase-change)  
**Source** [Fluid T3D](https://t3d.josefpelz.com/operators/fluid/) · Josef Pelz  
*fluid · velocity · fire · pressure · buoyancy · smoke*

[Back to contents](#contents)

---

<a id="pelz-flow"></a>

## Extract motion from volume frames

Differences between successive 3D textures can produce a three-axis motion estimate.

**Artist experiment**  
Send an incoming puff through the crest of a moving relief, then let the next puff keep the old direction.

**Implementation**  
Retain the previous transform, clamp unreliable motion and clear history after a camera cut or grid reset.

**Try** [Two Rivers](Studies.md#two-rivers)  
**Related looks** Undertow III · Smoke  
**Source** [Optical Flow T3D](https://t3d.josefpelz.com/operators/optical_flow/) · Josef Pelz  
*motion · velocity · optical · flow · volume*

[Back to contents](#contents)

---

<a id="pelz-tracers"></a>

## Sparks with a shared current

A velocity texture transports particles through the same flow used for the underlying volume.

**Artist experiment**  
Lift a few copper sparks through a blue plume, giving the brightest flecks a little extra inertia.

**Implementation**  
Transform sample positions and velocity vectors separately. Keep units consistent with timestep and substep rapid changes.

**Try** [Starling](Studies.md#starling)  
**Related looks** Atelier · Phosphor  
**Build guide** [A river that turns into smoke](Experiments.md#phase-change)  
**Source** [Advect T3D](https://t3d.josefpelz.com/operators/advect/) · Josef Pelz  
*particles · transport · sparks · advection · trails*

[Back to contents](#contents)

---

<a id="pelz-volume"></a>

## Backlight and flame color

Volume T3D separates density, scattering, directional response and heat-driven emission in its lit smoke render.

**Artist experiment**  
Keep a dark rolling heart in a cloud and draw a luminous orange edge where the lamp passes behind it.

**Implementation**  
Compare a fixed density slice with emission off and on. Match heat to the intended display channel and control the light-map resolution independently.

**Try** [Smoke Iris](Studies.md#smoke-iris)  
**Related looks** Smoke · Atelier  
**Build guide** [A river that turns into smoke](Experiments.md#phase-change)  
**Source** [Volume T3D](https://t3d.josefpelz.com/operators/volume/) · Josef Pelz  
*smoke · backlight · scattering · blackbody · emission*

[Back to contents](#contents)

---

<a id="pelz-voltrace"></a>

## A reference for soft volume light

Voltrace integrates light paths through a volume with environment illumination and rectangular emitters.

**Artist experiment**  
Reveal the scale of a floating plume with the soft reflection of a single long studio window.

**Implementation**  
Freeze emitter, camera and simulation for accumulation. Match exposure when comparing the faster preview.

**Try** [Patina](Studies.md#patina)  
**Related looks** Smoke · Atelier  
**Build guide** [A studio for judging smoke and glass](Experiments.md#trace-room)  
**Source** [Voltrace T3D](https://t3d.josefpelz.com/operators/voltrace/) · Josef Pelz  
*reference · volume · pathtracing · softbox · indirect*

[Back to contents](#contents)

---

<a id="pelz-density-mode"></a>

## One texture, two renderings

A 3D texture can represent a participating medium or an extracted surface with its own material.

**Artist experiment**  
Let a floating cloud of dust acquire a polished shell only at its densest knots.

**Implementation**  
Choose the threshold sign for density versus distance. Limit triangles when the surface changes and mask out any volume counted twice.

**Try** [Smoke Iris](Studies.md#smoke-iris)  
**Related looks** Atelier · Undulate  
**Build guide** [A river that turns into smoke](Experiments.md#phase-change)  
**Source** [PT T3D](https://pathtracer.josefpelz.com/components/pt_t3d/) · Josef Pelz  
*volume · surface · threshold · pathtracing · density*

[Back to contents](#contents)

---

<a id="pelz-phase"></a>

## Haze, soot and hot cores

The volume guide separates local scattering and emission from scene-wide haze, with independent sampling channels.

**Artist experiment**  
Keep an ember bright deep inside the smoke while cool blue air fills the space between it and the viewer.

**Implementation**  
Compare density, scattering color and emission independently. Prevent scene haze from duplicating attenuation already applied in the local volume.

**Try** [Patina](Studies.md#patina)  
**Related looks** Smoke · Horizon  
**Build guide** [A studio for judging smoke and glass](Experiments.md#trace-room)  
**Source** [Smoke, fire and surfaces](https://pathtracer.josefpelz.com/guide/volumes/) · Josef Pelz  
*absorption · haze · fire · emission · scattering*

[Back to contents](#contents)

---

<a id="pelz-geometry"></a>

## Points, strands and faces

Primitive type determines whether a source is rendered as a surface, a sphere cloud or round strands.

**Artist experiment**  
Turn the same contour samples into a procession of pearls followed by a continuous thread.

**Implementation**  
Preserve stable positions and IDs. Isolate independently moving groups and supply velocity in the expected coordinate system.

**Try** [Cilia](Studies.md#cilia)  
**Related looks** Filaments · Phosphor  
**Build guide** [A studio for judging smoke and glass](Experiments.md#trace-room)  
**Source** [PT GEO](https://pathtracer.josefpelz.com/components/pt_geo/) · Josef Pelz  
*geometry · particles · tubes · curves · motion*

[Back to contents](#contents)

---

<a id="pelz-coat"></a>

## A clear finish above a rough body

A coat can carry a narrow reflection above a much softer base, alongside controls for transmission and surface response.

**Artist experiment**  
Keep a crisp white lamp reflection above a smoky purple ceramic glaze.

**Implementation**  
Use a consistent normal convention, check grazing angles and separate surface roughness from coating roughness.

**Try** [Opal Scar](Studies.md#opal-scar)  
**Related looks** Suture · White Box  
**Build guide** [A studio for judging smoke and glass](Experiments.md#trace-room)  
**Source** [Pathtracer · Materials](https://pathtracer.josefpelz.com/guide/materials/) · Josef Pelz  
*surface · glass · coat · thinfilm · sheen*

[Back to contents](#contents)

---

<a id="pelz-emitter"></a>

## Lighting from a shape

Area or mesh emitters can cast light while the camera visibility of the source is controlled independently.

**Artist experiment**  
Light an object from the shape of an invisible arch, so the arch appears only in the highlight.

**Implementation**  
Verify surface orientation and exposure as emitter size changes. Test separately whether the light affects the surrounding haze.

**Try** [Felt Room](Studies.md#felt-room)  
**Related looks** White Box · Horizon  
**Build guide** [A studio for judging smoke and glass](Experiments.md#trace-room)  
**Source** [PT LIGHT](https://pathtracer.josefpelz.com/components/pt_light/) · Josef Pelz  
*emitter · area · shape · shadow · haze*

[Back to contents](#contents)

---

<a id="pelz-accumulate"></a>

## Still reference and moving preview

The guide distinguishes progressive sampling for a stationary scene from hardware-specific denoising during animation.

**Artist experiment**  
Freeze a single swirl into a polished still beside its live moving counterpart.

**Implementation**  
Invalidate accumulation when scene state changes. Use a compatible motion-aware solution on the target GPU or keep the moving preview separate.

**Try** [Sea Window](Studies.md#sea-window)  
**Related looks** Water Caustics · Horizon  
**Build guide** [A studio for judging smoke and glass](Experiments.md#trace-room)  
**Source** [Denoising](https://pathtracer.josefpelz.com/guide/denoising/) · Josef Pelz  
*noise · convergence · temporal · motion · platform*

[Back to contents](#contents)

---

<a id="pelz-specialize"></a>

## Trim unused light paths

Render size, sample count, bounces and shader specialization affect different parts of the tracing budget.

**Artist experiment**  
Reserve multiple bounces for the glass room and let an opaque paper scene spend its budget on finer folds.

**Implementation**  
Warm each specialized pipeline outside playback, invalidate it after relevant setting changes and keep a general fallback.

**Try** [Paper Moons](Studies.md#paper-moons)  
**Related looks** Folia · White Box  
**Build guide** [A studio for judging smoke and glass](Experiments.md#trace-room)  
**Source** [Speed and Optimize](https://pathtracer.josefpelz.com/guide/optimize/) · Josef Pelz  
*performance · pathtracing · sampling · specialization*

[Back to contents](#contents)

---

<a id="pelz-passes"></a>

## Inspect what the renderer sees

Aligned diagnostic outputs make it possible to inspect the rendered surface, depth and lighting separately.

**Artist experiment**  
Compare the final smoke silhouette with a clean depth view to find where it slips in front of a ridge.

**Implementation**  
Save diagnostic buffers in a common coordinate frame. Use linear values for compositing and encode the display image once.

**Try** [Iso Tide](Studies.md#iso-tide)  
**Related looks** Soundings · Horizon  
**Build guide** [A studio for judging smoke and glass](Experiments.md#trace-room)  
**Source** [Outputs](https://pathtracer.josefpelz.com/guide/outputs/) · Josef Pelz  
*depth · normals · debugging · masks · linear*

[Back to contents](#contents)

---

<a id="pelz-visibility"></a>

## Open a wall for the camera

The later release describes selective camera culling that leaves hidden faces present for secondary illumination and reflection.

**Artist experiment**  
Look through the front of a luminous box while the hidden wall keeps warm bounce light inside.

**Implementation**  
Give camera, shadow and secondary rays separate visibility rules. Check geometry orientation and compare the mirror under a rotating light.

**Try** [Soft Jade](Studies.md#soft-jade)  
**Related looks** White Box · Atelier  
**Build guide** [A studio for judging smoke and glass](Experiments.md#trace-room)  
**Source** [Pathtracer release notes 3.1.3](https://pathtracer.josefpelz.com/release-notes/3.1.3/) · Josef Pelz · 2026  
*visibility · shadows · mirror · camera · tubes*

[Back to contents](#contents)

---
