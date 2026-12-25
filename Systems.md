[Framespace](README.md)   /   [Studies](Studies.md)   /   [Build guides](Experiments.md)   /   [Index](techniques-v1.json)

# Real-time systems

18 references. **Try** opens a related Studio study. Each experiment describes further work for a renderer.

## Contents

- [Particles with memory](Systems.md#particle-attributes) · Manual
- [Nearest neighbors](Systems.md#neighbor-lookup) · Manual
- [Forces from a surface](Systems.md#mesh-attractor) · Manual
- [A shared volume](Systems.md#field-volume) · Manual
- [Feedback across passes](Systems.md#persistent-passes) · Manual
- [Many local lights](Systems.md#tile-lighting) · Manual
- [Portable material graphs](Systems.md#material-graphs) · Manual
- [Sparse volume playback](Systems.md#compact-volume) · Manual
- [Custom point rules](Systems.md#attribute-kernels) · Manual
- [Motion as a force](Systems.md#motion-input) · Manual
- [A fading image loop](Systems.md#feedback-image) · Manual
- [Turbulence in a field](Systems.md#curl-affector) · Manual
- [Directing fluid particles](Systems.md#particle-grid-controls) · Manual
- [Scheduling the simulation](Systems.md#gpu-workgroups) · Manual
- [Reconstructing detail](Systems.md#temporal-upscale) · Manual
- [Soft grazing highlights](Systems.md#cloth-sheen) · Manual
- [Preserving sharp corners](Systems.md#sharp-distance-fields) · 2018
- [A consistent display path](Systems.md#display-transform) · Manual

<a id="particle-attributes"></a>

## Particles with memory

A stateful point system evolves particle attributes over successive frames.

**Artist experiment**  
Let a raindrop remember its birth color as it slides across a changing field.

**Implementation**  
Store birth color and age independently and recycle dead slots under a fixed capacity.

**Try** [Wake Lace](Studies.md#wake-lace)  
**Related looks** Phosphor · Atelier  
**Build guide** [Currents that belong to the drawing](Experiments.md#drawn-currents)  
**Source** [Particle POP](https://docs.derivative.ca/Particle_POP) · Derivative · TouchDesigner  
*particles · attributes · feedback · lifetimes*

[Back to contents](#contents)

---

<a id="neighbor-lookup"></a>

## Nearest neighbors

Spatial neighbor lookup associates nearby points with each point in a cloud.

**Artist experiment**  
Turn passing grains into constellations whose threads vanish as the points drift apart.

**Implementation**  
Cap neighbor count, reject missing indices and use two distance thresholds to keep links from flickering.

**Try** [Pollen Atlas](Studies.md#pollen)  
**Related looks** Phosphor · Mesh  
**Source** [Neighbor POP](https://docs.derivative.ca/Neighbor_POP) · Derivative · TouchDesigner  
*particles · neighborhoods · networks · distance*

[Back to contents](#contents)

---

<a id="mesh-attractor"></a>

## Forces from a surface

Sampled mesh positions guide particle attraction and repulsion, with controls for motion of the mesh.

**Artist experiment**  
Let dust roll along the cheek of a sculpted face, then slip away in the direction the face turns.

**Implementation**  
Use surface-area sampling, cap near-field acceleration and keep velocities in the same coordinate system.

**Try** [Placer](Studies.md#placer)  
**Related looks** Silt · Atelier  
**Source** [Mesh Attractor](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/affectors/mesh-attractor/) · Notch Manual  
*particles · attraction · mesh · velocity*

[Back to contents](#contents)

---

<a id="field-volume"></a>

## A shared volume

A common 3D field gives linked emitters, effectors and colliders a shared simulation domain.

**Artist experiment**  
Let one moving membrane carve a pocket in a cloud while a second membrane draws it closed.

**Implementation**  
Halve each grid axis for an eightfold reduction in cell count, then check that thin obstacles remain sealed.

**Try** [Lantern Drift](Studies.md#lantern-drift)  
**Related looks** Atelier · Smoke  
**Source** [Field 3D Root](https://manual.notch.one/2026.1/en/docs/reference/nodes/fields/field-3d-root) · Notch Manual  
*volume · fields · forces · smoke · collision*

[Back to contents](#contents)

---

<a id="persistent-passes"></a>

## Feedback across passes

Named render targets can carry intermediate images between passes and persistent state across frames.

**Artist experiment**  
Leave a fading turquoise echo behind each new stroke without staining the next scene.

**Implementation**  
Separate read and write targets, clear on scene changes and scale decay with elapsed time.

**Try** [Kiln Breath](Studies.md#kiln-breath)  
**Related looks** Smoke · Liquid · Undertow III  
**Build guide** [Watercolor that carries the image](Experiments.md#pigment)  
**Source** [ISF Multi-Pass and Persistent Buffer Reference](https://docs.isf.video/ref_multipass.html) · ISF Documentation  
*feedback · buffers · texture · persistence*

[Back to contents](#contents)

---

<a id="tile-lighting"></a>

## Many local lights

Forward-plus tile shaders restrict which lights each screen tile needs to evaluate.

**Artist experiment**  
Give a swarm of fireflies small pools of light that follow the shape of a relief.

**Implementation**  
Use a native Metal path, cap lists per tile and test a worst case with most lights in one corner.

**Try** [Lantern Drift](Studies.md#lantern-drift)  
**Related looks** Atelier · Living Light  
**Source** [Rendering a scene with forward plus lighting using tile shaders](https://developer.apple.com/documentation/metal/rendering-a-scene-with-forward-plus-lighting-using-tile-shaders) · Apple Developer Documentation  
*metal · lighting · culling · performance*

[Back to contents](#contents)

---

<a id="material-graphs"></a>

## Portable material graphs

Typed nodes and connections describe material graphs in a shared interchange format.

**Artist experiment**  
Keep a family of clay, wax and enamel related by sharing a single procedural grain across all three.

**Implementation**  
Start with a defined subset of nodes and compare color space, units and unsupported features at import.

**Try** [Sky Mantle](Studies.md#sky-mantle)  
**Related looks** Horizon · White Box  
**Source** [MaterialX Developer Reference](https://materialx.org/DeveloperReference.html) · MaterialX Project  
*materials · nodes · interchange · graph*

[Back to contents](#contents)

---

<a id="compact-volume"></a>

## Sparse volume playback

A compact linear representation of a sparse tree lets a renderer or collision query skip empty regions of a volume.

**Artist experiment**  
Carve deep openings in a bank of vapor with the same relief that catches the light.

**Implementation**  
Bake the tree offline for read-only sampling and keep changing simulation fields in separate storage.

**Try** [Lantern Drift](Studies.md#lantern-drift)  
**Related looks** Smoke · Atelier  
**Source** [NanoVDB.h File Reference](https://www.openvdb.org/documentation/doxygen/NanoVDB_8h.html) · OpenVDB Project  
*volume · memory · sparse · collision*

[Back to contents](#contents)

---

<a id="attribute-kernels"></a>

## Custom point rules

A GPU shader can read and write point attributes and run a sequence of passes over the same geometry.

**Artist experiment**  
Give each particle a short memory of the steepest edge it has crossed and let it curve back toward that edge.

**Implementation**  
Define the attribute layout before dispatch. Separate passes when a result depends on neighboring writes.

**Try** [Pollen Atlas](Studies.md#pollen)  
**Related looks** Phosphor · Atelier  
**Source** [Write a GLSL POP](https://docs.derivative.ca/Write_a_GLSL_POP) · Derivative · TouchDesigner  
*glsl · particles · attributes · compute*

[Back to contents](#contents)

---

<a id="motion-input"></a>

## Motion as a force

The operator encodes local movement in a video stream as a two-component velocity texture.

**Artist experiment**  
Use the motion in a film of surf to stir painted pigment while keeping the registration of the painting fixed.

**Implementation**  
The documented operator requires NVIDIA hardware. Supply a Mac-compatible flow estimator and normalize source resolution, axis direction and timing.

**Try** [Two Rivers](Studies.md#two-rivers)  
**Related looks** Undertow III · Brushflow  
**Source** [Optical Flow TOP](https://docs.derivative.ca/Optical_Flow_TOP) · Derivative · TouchDesigner  
*motion · video · optical · tracking · particles*

[Back to contents](#contents)

---

<a id="feedback-image"></a>

## A fading image loop

A downstream texture can re-enter a filter chain on the next frame for controlled visual feedback.

**Artist experiment**  
Let one bright ridge fan into an afterimage that thins as it migrates away from the original edge.

**Implementation**  
Use a separate history per active look, provide a reset and cap accumulated values before display.

**Try** [Placer](Studies.md#placer)  
**Related looks** Silt · Filaments  
**Source** [Feedback TOP](https://docs.derivative.ca/Feedback_TOP) · Derivative · TouchDesigner  
*trail · echo · feedback · history*

[Back to contents](#contents)

---

<a id="curl-affector"></a>

## Turbulence in a field

A curl noise affector perturbs the moving field that carries a simulated medium.

**Artist experiment**  
Move smoke in three bands, from a heavy slow root through rolling folds to quick wisps at the top.

**Implementation**  
Vary frequency smoothly with height and test that velocity stays bounded near walls.

**Try** [Lantern Drift](Studies.md#lantern-drift)  
**Related looks** Atelier · Smoke  
**Source** [Curl Noise Affector](https://manual.notch.one/2026.1/en/docs/reference/nodes/fields/affectors/curl-noise-affector/) · Notch Manual  
*smoke · turbulence · field · noise*

[Back to contents](#contents)

---

<a id="particle-grid-controls"></a>

## Directing fluid particles

A particle system shares a pressure grid in FLIP or PIC mode, with resolution and domain size controlling detail.

**Artist experiment**  
Let a familiar sheet of water become syrupy near the painting and burst into spray as it crosses the frame.

**Implementation**  
Keep the physical domain fixed while comparing grid sizes, then check viscosity and energy loss on an identical release.

**Try** [Estuary at Night](Studies.md#estuary)  
**Related looks** Tidal · Atelier  
**Source** [Fluid FLIP Affector](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/affectors/fluid-flip-affector/) · Notch Manual  
*fluid · particles · pressure · grid*

[Back to contents](#contents)

---

<a id="gpu-workgroups"></a>

## Scheduling the simulation

The compute pipeline exposes its simultaneous execution width for sizing threadgroups.

**Artist experiment**  
Spend saved frame time on a denser spray fringe while keeping the broad, slow movement unchanged.

**Implementation**  
Benchmark several multiples of the runtime width within device limits. Guard the final partial rows.

**Try** [Pollen Atlas](Studies.md#pollen)  
**Related looks** Phosphor · Atelier  
**Source** [threadExecutionWidth](https://developer.apple.com/documentation/metal/mtlcomputepipelinestate/threadexecutionwidth) · Apple Developer Documentation  
*metal · performance · compute · particles*

[Back to contents](#contents)

---

<a id="temporal-upscale"></a>

## Reconstructing detail

MetalFX provides upscaling paths for scenes rendered at a lower spatial resolution.

**Artist experiment**  
Give the sky a lower render budget and reserve sharp output pixels for the SVG and its reflections.

**Implementation**  
Check device support, supply correct motion for temporal reconstruction and composite precision masks at final resolution.

**Try** [Sky Mantle](Studies.md#sky-mantle)  
**Related looks** Horizon · Tidal  
**Source** [MetalFX](https://developer.apple.com/documentation/MetalFX) · Apple Developer Documentation  
*metal · temporal · performance · resolution*

[Back to contents](#contents)

---

<a id="cloth-sheen"></a>

## Soft grazing highlights

A cloth shading model represents the broad soft sheen created by fibers at grazing angles.

**Artist experiment**  
Let a strip of midnight velvet turn rose where its edge rolls past the lamp.

**Implementation**  
Compare flat and steep views, check exposure and limit grazing highlights so the weave remains readable.

**Try** [Velours](Studies.md#velours)  
**Related looks** Selvedge · Mesh  
**Source** [Materials](https://google.github.io/filament/main/materials.html) · Google · Filament  
*material · cloth · velvet · sheen*

[Back to contents](#contents)

---

<a id="sharp-distance-fields"></a>

## Preserving sharp corners

Several distance channels preserve information about intersecting edges that would be lost in a single field.

**Artist experiment**  
Keep an illuminated apex sharp while a wide soft halo blooms from the same corner.

**Implementation**  
Prepare edge coloring offline, sample the field as linear data and test thin cusps at output resolution.

**Try** [Gilt Edge](Studies.md#gilt-edge)  
**Related looks** Line Trace · Lumen Vector  
**Build guide** [Currents that belong to the drawing](Experiments.md#drawn-currents)  
**Source** [Improved Corners with Multi-Channel Signed Distance Fields](https://dcgi.fel.cvut.cz/en/publications/2018/sloup-cgf-msdf/) · Viktor Chlumský, Jaroslav Sloup and Ivan Šimeček · 2018  
*svg · shape · typography · edges · distance*

[Back to contents](#contents)

---

<a id="display-transform"></a>

## A consistent display path

A configurable display and view transform maps working-space values onto the chosen viewing device.

**Artist experiment**  
Preserve the difference between pale coral and copper when a scene moves from the desk to the wall.

**Implementation**  
Specify the working space, apply one final display conversion and compare test patches on the actual surface.

**Try** [Daybreak](Studies.md#daybreak)  
**Related looks** Plain · Plain  
**Build guide** [A projection that survives the room](Experiments.md#surface)  
**Source** [Usage Examples](https://opencolorio.readthedocs.io/en/latest/guides/developing/usage_examples.html) · OpenColorIO  
*color · displays · pipeline · calibration*

[Back to contents](#contents)

---
