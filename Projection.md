[Framespace](README.md)   /   [Studies](Studies.md)   /   [Build guides](Experiments.md)   /   [Index](techniques-v1.json)

# Projection mapping

9 references. **Try** opens a related Studio study. Each experiment describes further work for a renderer.

## Contents

- [Painting-aware bounce](Projection.md#projector-inverse-transport) · 2025
- [Overlapping shadow coverage](Projection.md#synthetic-aperture) · 2026
- [Color on real pigments](Projection.md#spectral-calibration) · 2026
- [Geometry and color together](Projection.md#joint-compensation) · 2019
- [Relief from light patterns](Projection.md#depth-from-projection) · 2020
- [Calibrating many beams](Projection.md#overlap-calibration) · 2026
- [Tracking a folding canvas](Projection.md#deforming-projection) · 2016
- [Closed-loop appearance](Projection.md#appearance-feedback) · 2013
- [Fast moving silhouettes](Projection.md#event-tracking) · 2026

<a id="projector-inverse-transport"></a>

## Painting-aware bounce

Differentiable path tracing models how projected light bounces across a scene and helps solve for projector input and surface properties.

**Artist experiment**  
Keep the warm spill from a gilded ridge while letting the recess beneath it turn a deep blue.

**Implementation**  
Fit the rig offline, account for indirect light and test held-out colors before baking a correction.

**Try** [Daybreak](Studies.md#daybreak)  
**Related looks** Plain · White Box  
**Build guide** [A projection that survives the room](Experiments.md#surface)  
**Source** [DPCS: Path Tracing-Based Differentiable Projector-Camera Systems](https://jijiangli.github.io/DPCS/) · Jijiang Li et al. · 2025  
*shadow · calibration · relief · bounce · color*

[Back to contents](#contents)

---

<a id="synthetic-aperture"></a>

## Overlapping shadow coverage

Spreading the light source over multiple apertures lets other paths reach parts of a tabletop when a hand blocks one path.

**Artist experiment**  
Let an audience member reach into projected shoals without cutting a single black hole in the water.

**Implementation**  
Requires specialized projection optics and blur compensation. Test on a model before scaling up.

**Try** [Borrowed Sun](Studies.md#borrowed-sun)  
**Related looks** Water Caustics  
**Source** [Shadowless Projection Mapping for Tabletop Workspaces with Synthetic Aperture Projector](https://pubmed.ncbi.nlm.nih.gov/41911122/) · Takahiro Okamoto et al. · 2026  
*overlap · shadow · projection · hardware*

[Back to contents](#contents)

---

<a id="spectral-calibration"></a>

## Color on real pigments

A spatially resolved spectrum measures how different patches of the surface change the projected colors.

**Artist experiment**  
Move a peach glow across cobalt and ochre paint and keep its hue continuous through the seam.

**Implementation**  
Use a calibrated imaging spectroradiometer, constrain the target to reachable colors and check under the installation lighting.

**Try** [Daybreak](Studies.md#daybreak)  
**Related looks** Plain · Plain  
**Build guide** [A projection that survives the room](Experiments.md#surface)  
**Source** [Projector radiometric compensation using a 2D spectroradiometer](https://pubmed.ncbi.nlm.nih.gov/42271675/) · Yoshiaki Maeda and Daisuke Iwai · 2026  
*color · pigment · gamut · calibration · spectral*

[Back to contents](#contents)

---

<a id="joint-compensation"></a>

## Geometry and color together

A learned geometric warp and photometric correction work together to compensate for a particular surface.

**Artist experiment**  
Carry one hairline of white water from the canvas onto a raised frame without a visible jump.

**Implementation**  
Collect aligned camera examples and reserve a test sequence. Retrain or recalibrate after moving the projector.

**Try** [Gilt Edge](Studies.md#gilt-edge)  
**Related looks** Line Trace · Plain  
**Build guide** [A projection that survives the room](Experiments.md#surface)  
**Source** [CompenNet++: End-to-end Full Projector Compensation](https://arxiv.org/abs/1908.06246) · Bingyao Huang et al. · 2019  
*warp · geometry · calibration · color*

[Back to contents](#contents)

---

<a id="depth-from-projection"></a>

## Relief from light patterns

Geometric and photometric constraints let a projector and camera estimate surface shape while learning how to relight it.

**Artist experiment**  
Reveal the brush ridges in an otherwise still image with a thin passing band of dawn.

**Implementation**  
Capture controlled projected patterns and compare reconstructed depth against surveyed points. Keep a separate manual alignment.

**Try** [Tidal Glass](Studies.md#tidal-glass)  
**Related looks** Plain · Living Oil  
**Source** [DeProCams: Simultaneous Relighting, Compensation and Shape Reconstruction for Projector-Camera Systems](https://arxiv.org/abs/2003.03040) · Bingyao Huang et al. · 2020  
*depth · geometry · capture · normals*

[Back to contents](#contents)

---

<a id="overlap-calibration"></a>

## Calibrating many beams

Cameras integrated into a multi-projector setup help separate simultaneous calibration patterns using geometric constraints.

**Artist experiment**  
Keep a single strand of silk continuous as it crosses a wall covered by several projectors.

**Implementation**  
Requires an instrumented array, calibrated viewpoints and a check of residual error across each overlap.

**Try** [Linen Observatory](Studies.md#linen)  
**Related looks** Selvedge  
**Source** [Breaking the Scalability Limit of Multi-Projector Calibration with Embedded Cameras](https://openaccess.thecvf.com/content/CVPR2026/papers/Kawano_Breaking_the_Scalability_Limit_of_Multi-Projector_Calibration_with_Embedded_Cameras_CVPR_2026_paper.pdf) · Kawano et al. · 2026  
*projectors · calibration · alignment · overlap*

[Back to contents](#contents)

---

<a id="deforming-projection"></a>

## Tracking a folding canvas

Deformable clusters of infrared markers carry local surface correspondences across a moving sheet.

**Artist experiment**  
Let glowing veins bunch up and relax with a hanging cloth as it catches a breeze.

**Implementation**  
Use synchronized fast capture, suitable markers and a fade to a stable state when tracking fails.

**Try** [Paper Moons](Studies.md#paper-moons)  
**Related looks** Folia · Vellum  
**Source** [Dynamic Projection Mapping onto Deforming Non-rigid Surface using Deformable Dot Cluster Marker](https://ishikawa-vision.org/vision/DPM/index-e.html) · Gaku Narita et al. · 2016  
*tracking · cloth · projection · deformation*

[Back to contents](#contents)

---

<a id="appearance-feedback"></a>

## Closed-loop appearance

A camera feeds the observed appearance back into a projection loop that modifies the visible material.

**Artist experiment**  
Make the brightest ridges of a matte relief gradually acquire the sheen of metal.

**Implementation**  
Lock exposure, bound feedback gain and watch for oscillation after an abrupt lighting change.

**Try** [Daybreak](Studies.md#daybreak)  
**Related looks** Plain · Quicksilver  
**Build guide** [A projection that survives the room](Experiments.md#surface)  
**Source** [Projection Based Real-Time Material Appearance Manipulation](https://openaccess.thecvf.com/content_cvpr_workshops_2013/W18/papers/Amano_Projection_Based_Real-Time_2013_CVPR_paper.pdf) · Toshiyuki Amano · 2013  
*material · camera · feedback · calibration*

[Back to contents](#contents)

---

<a id="event-tracking"></a>

## Fast moving silhouettes

An event camera and moving mirror detect rapid changes for projection onto a moving object.

**Artist experiment**  
Attach fine moving embers to a sliding panel while a softer trail follows behind.

**Implementation**  
Measure motion-to-light latency with the actual sensor and mirror. Check loss of tracking on low-contrast edges.

**Try** [Pollen Atlas](Studies.md#pollen)  
**Related looks** Phosphor · Filaments  
**Source** [Dynamic projection mapping system using event-based camera](https://research.tcu.ac.jp/en/publications/dynamic-projection-mapping-system-using-event-based-camera/) · Aoi Maruyama, Ryotaro Umemoto and Tomohiro Yendo · 2026  
*tracking · latency · events · hardware*

[Back to contents](#contents)

---
