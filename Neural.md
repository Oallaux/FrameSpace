[Framespace](README.md)   /   [Studies](Studies.md)   /   [Build guides](Experiments.md)   /   [Index](techniques-v1.json)

# Neural rendering

12 references. **Try** opens a related Studio study. Each experiment describes further work for a renderer.

## Contents

- [Photographs into space](Neural.md#spatial-splats) · 2023
- [Captured motion in depth](Neural.md#deforming-splats) · 2024
- [Stochastic splat rasterization](Neural.md#opaque-splats) · 2026
- [A sliver of parallax](Neural.md#single-view-splats) · 2025
- [Depth without shimmer](Neural.md#temporal-depth) · 2026
- [Relightable objects](Neural.md#relightable-gaussians) · 2026
- [Motion beyond a single view](Neural.md#persistent-video-world) · 2026
- [Relighting captured rooms](Neural.md#traced-neural-renderer) · 2026
- [Extracting material from motion](Neural.md#material-from-video) · 2026
- [Richer material examples](Neural.md#layered-training) · 2026
- [Long paths through fibers](Neural.md#neural-transport) · 2026
- [Decoding on demand](Neural.md#neural-textures) · 2023

<a id="spatial-splats"></a>

## Photographs into space

Optimized oriented Gaussians represent radiance and opacity, with a tiled renderer for novel views.

**Artist experiment**  
Let flecks of gold float a fraction above a photographed relief when the viewer moves.

**Implementation**  
Use calibrated views, reject floaters and trim primitives outside a measured support volume.

**Try** [Placer](Studies.md#placer)  
**Related looks** Silt  
**Source** [3D Gaussian Splatting for Real-Time Radiance Field Rendering](https://repo-sam.inria.fr/fungraph/3d-gaussian-splatting/) · Bernhard Kerbl et al. · 2023  
*capture · parallax · gaussian · radiance*

[Back to contents](#contents)

---

<a id="deforming-splats"></a>

## Captured motion in depth

A time-conditioned deformation field animates a canonical set of Gaussians.

**Artist experiment**  
Capture silk billowing once and let a virtual camera skim its folds through a cutout in the painting.

**Implementation**  
Use synchronized footage, validate occluded folds and budget for deformation as well as rendering.

**Try** [Linen Observatory](Studies.md#linen)  
**Related looks** Selvedge  
**Source** [4D Gaussian Splatting for Real-Time Dynamic Scene Rendering](https://guanjunwu.github.io/4dgs/) · Guanjun Wu et al. · 2024  
*motion · capture · deformation · gaussian*

[Back to contents](#contents)

---

<a id="opaque-splats"></a>

## Stochastic splat rasterization

Sampling opaque pixel-sized points from Gaussians lets a depth test resolve visibility in dense scenes.

**Artist experiment**  
Reveal a distant landscape as grains that coalesce into a continuous image from across the room.

**Implementation**  
Test noise when still and in motion, compare temporal accumulation with direct blending and budget point count by area.

**Try** [Placer](Studies.md#placer)  
**Related looks** Silt · Phosphor  
**Source** [Gaussian Point Splatting](https://momentsingraphics.de/Siggraph2026.html) · Joris Rijsdijk et al. · 2026  
*stochastic · performance · gaussian · particles*

[Back to contents](#contents)

---

<a id="single-view-splats"></a>

## A sliver of parallax

SHARP predicts a 3D Gaussian representation from one photograph to synthesize nearby views.

**Artist experiment**  
Pin the outer drawing in place and let only the painted air between its lines breathe in depth.

**Implementation**  
Use a small baseline, inspect disocclusions and preserve measured geometry for alignment.

**Try** [Iso Tide](Studies.md#iso-tide)  
**Related looks** Undulate · Soundings  
**Source** [Sharp Monocular View Synthesis in Less Than a Second](https://machinelearning.apple.com/research/sharp-monocular-view) · Lars Mescheder et al. · 2025  
*parallax · depth · single-image · gaussian*

[Back to contents](#contents)

---

<a id="temporal-depth"></a>

## Depth without shimmer

Joint training on stills and sequences predicts sharp video depth while improving consistency across frames.

**Artist experiment**  
Pass a raking beam over a filmed face without letting the silhouette crawl between frames.

**Implementation**  
Precompute per-frame depth, check shot cuts and store exact crop and frame timing with the clip.

**Try** [Iso Tide](Studies.md#iso-tide)  
**Related looks** Soundings · Plain  
**Source** [Depth Pro 2: Sharp and Temporally Consistent Metric Monocular Depth](https://machinelearning.apple.com/research/depth-pro-2-monocular) · Peiyun Hu et al. · 2026  
*video · temporal · depth · edges*

[Back to contents](#contents)

---

<a id="relightable-gaussians"></a>

## Relightable objects

A multimodal Gaussian representation links geometry to material properties including normals, albedo and roughness.

**Artist experiment**  
Rotate a warm window reflection over a chalk-white object while the background remains still.

**Implementation**  
Prepare assets offline and validate normal orientation, material scales and unseen surfaces under several lights.

**Try** [Quiet Arcade](Studies.md#quiet-arcade)  
**Related looks** White Box · Horizon  
**Source** [Luce: Relightable Gaussians for 3D Asset Generation](https://machinelearning.apple.com/research/relightable-gaussians-3d-generation) · Mayank Singh et al. · 2026  
*material · roughness · gaussian · relighting*

[Back to contents](#contents)

---

<a id="persistent-video-world"></a>

## Motion beyond a single view

A video generator conditioned on persistent 4D structure helps reconstruct a dynamic scene from a single video.

**Artist experiment**  
See behind drifting fabric through different apertures of the same drawing.

**Implementation**  
Treat inferred areas as artwork, inspect temporal drift and keep the physical outline on its own fixed mask.

**Try** [Fault Garden](Studies.md#fault-garden)  
**Related looks** Vellum  
**Source** [World from Motion: Generative Dynamic Gaussian Reconstruction from Monocular Video](https://research.nvidia.com/labs/amri/projects/world-from-motion/) · Liyuan Zhu et al. · 2026  
*motion · generation · reconstruction · video*

[Back to contents](#contents)

---

<a id="traced-neural-renderer"></a>

## Relighting captured rooms

Ray-traced cues guide a neural renderer derived from video diffusion to change illumination in a reconstructed space.

**Artist experiment**  
Send one cool window of light around a room while soft reflected warmth lingers on the floor.

**Implementation**  
Prototype with a fixed camera path offline and check for changes in geometry as illumination varies.

**Try** [Quiet Arcade](Studies.md#quiet-arcade)  
**Related looks** White Box  
**Source** [TRON: Tracing Rays to Orchestrate a Neural Renderer for 3D Gaussian Reconstructions](https://research.nvidia.com/labs/sil/projects/tron/) · Or Perel et al. · 2026  
*reconstruction · lighting · gaussian · neural*

[Back to contents](#contents)

---

<a id="material-from-video"></a>

## Extracting material from motion

Controlled moving illumination and viewpoints in generated video supply observations for fitting a reusable neural material.

**Artist experiment**  
Ask for glazed porcelain and discover how its highlights move when one narrow beam crosses it.

**Implementation**  
Validate on held-out light paths and assess the cost of evaluating the material before considering live use.

**Try** [Opal Scar](Studies.md#opal-scar)  
**Related looks** Quicksilver · Suture  
**Source** [VideoNeuMat: Neural Material Extraction from Generative Video Models](https://research.nvidia.com/labs/rtr/publication/xue2026videoneumat/) · Bowen Xue et al. · 2026  
*materials · video · lighting · generation*

[Back to contents](#contents)

---

<a id="layered-training"></a>

## Richer material examples

Procedural augmentation expands simple reflectance examples into richer layered material training data.

**Artist experiment**  
Give one brushstroke two lives, a dry body beneath a translucent glint that travels along its grain.

**Implementation**  
Keep explicit layer labels, test under glancing light and verify training rights for every input.

**Try** [Cold Wax](Studies.md#cold-wax)  
**Related looks** Living Oil  
**Source** [Toward Richer Material Generation via Procedural Data Enhancement](https://research.nvidia.com/labs/rtr/publication/yu2026toward/) · Blaire Yu et al. · 2026  
*material · training · layers · procedural*

[Back to contents](#contents)

---

<a id="neural-transport"></a>

## Long paths through fibers

Learned light transport distributions capture complex scattering inside individual assets, including through fibers.

**Artist experiment**  
Backlight a strip of woven cloth so that light emerges in the folds far from its point of entry.

**Implementation**  
Bake a reference asset offline and compare against path-traced views under unseen illumination.

**Try** [Velours](Studies.md#velours)  
**Related looks** Selvedge · Mesh  
**Source** [8DNA: 8D Neural Asset Light Transport by Distribution Learning](https://research.nvidia.com/labs/rtr/publication/wu20268dna/) · Liwen Wu et al. · 2026  
*scattering · asset · fibers · lighting*

[Back to contents](#contents)

---

<a id="neural-textures"></a>

## Decoding on demand

Joint encoding of material channels and resolution levels permits local reconstruction of texture samples.

**Artist experiment**  
Hold fine paper tooth up close without loading every full-resolution surface at once.

**Implementation**  
Measure memory savings against decoder cost on the target GPU and compare distant mip transitions.

**Try** [Last Orchard](Studies.md#last-orchard)  
**Related looks** Watercolor · Folia  
**Source** [Random-Access Neural Compression of Material Textures](https://research.nvidia.com/publication/2023-08_random-access-neural-compression-material-textures) · Karthik Vaidyanathan et al. · 2023  
*textures · compression · performance · memory*

[Back to contents](#contents)

---
