[Framespace](README.md)   /   [Studies](Studies.md)   /   [Build guides](Experiments.md)   /   [Index](techniques-v1.json)

# Light, atmosphere and caustics

27 references. **Try** opens a related Studio study. Each experiment describes further work for a renderer.

## Contents

- [Depth-aware glass](Light.md#newton-refraction) · 2026
- [Sunlight through water](Light.md#inverse-water-caustics) · 2004
- [Sculpted caustics](Light.md#goal-based-caustics) · 2011
- [Bidirectional caustics](Light.md#bidirectional-restir) · 2025
- [Focused glints](Light.md#specular-manifold) · 2020
- [Soap-film iridescence](Light.md#thin-film-interference) · 2017
- [Woven diffraction](Light.md#ray-wave-cloth) · 2025
- [Environmental glints](Light.md#environment-glints) · 2025
- [Rough metal reflections](Light.md#ggx-visible-normals) · 2018
- [Crepuscular rays](Light.md#radial-light-shafts) · 2007
- [Contact-hardening shadows](Light.md#contact-soft-shadows) · 2005
- [Sunlit cloud scattering](Light.md#droplet-scattering) · 2023
- [Directional volume detail](Light.md#gabor-volumes) · 2026
- [Indirect light reuse](Light.md#restir-gi) · 2021
- [Light behind moving objects](Light.md#layered-reservoirs) · 2026
- [Stable indirect light](Light.md#variance-guided-filtering) · 2017
- [Blue noise through time](Light.md#spatiotemporal-blue-noise) · 2022
- [Atmospheric perspective](Light.md#sky-aerial-perspective) · 2020
- [Ocean horizon lighting](Light.md#ocean-surface-detail) · 2010
- [Whitecap coverage](Light.md#whitecap-coverage) · 2012
- [Cloud interiors](Light.md#cloud-distance-skipping) · 2023
- [Full-range sky lighting](Light.md#icarus-sky) · 2026
- [Tiled caustic search](Light.md#partitioned-specular-paths) · 2025
- [Broad-source caustics](Light.md#area-emitter-caustics) · 2026
- [Light around corners](Light.md#edge-diffraction) · 2024
- [Fitted indirect light](Light.md#gaussian-light-transport) · 2026
- [Light across flat shapes](Light.md#holographic-radiance-cascades) · 2025

<a id="newton-refraction"></a>

## Depth-aware glass

Newton iterations refine where a bent ray crosses a visible surface by comparing ray depth with the depth buffer.

**Artist experiment**  
Keep clouds upright inside a glass sphere and let their edges bend gently toward a luminous rim.

**Implementation**  
Supply background depth and normals, bound the offset and fade back to the original sample at failed intersections or screen edges.

**Try** [Sea Window](Studies.md#sea-window)  
**Related looks** Horizon · Water Caustics · Prism  
**Build guide** [A moving caustic on plaster](Experiments.md#focus)  
**Source** [Ultrafast Screen-Space Refractions and Caustics via Newton’s Method](https://jcgt.org/published/0015/01/03/paper-lowres.pdf) · Chase Mayer, Ulf Assarsson and Erik Sintorn · 2026  
*refraction · glass · caustics · bubble · depth · newton*

[Back to contents](#contents)

---

<a id="inverse-water-caustics"></a>

## Sunlight through water

Tracing selected rays back from a pool floor through moving surface normals approximates how much light arrives from the sun overhead.

**Artist experiment**  
Send pale ribbons of light across the painting and let broad surface swells stretch them into broken lace.

**Implementation**  
Use a normal field and receiver depth, damp steep slopes and keep the light high enough for the overhead approximation.

**Try** [Borrowed Sun](Studies.md#borrowed-sun)  
**Related looks** Water Caustics · Caustics · Tidal  
**Source** [GPU Gems, Chapter 2. Rendering Water Caustics](https://developer.nvidia.com/gpugems/gpugems/part-i-natural-effects/chapter-2-rendering-water-caustics) · Juan Guardado and Daniel Sánchez-Crespo · 2004  
*water · caustics · pool · refraction · sunlight · waves*

[Back to contents](#contents)

---

<a id="goal-based-caustics"></a>

## Sculpted caustics

The method breaks a target image into elongated Gaussian spots and designs optical patches that concentrate incident light onto those spots.

**Artist experiment**  
Let fragments of pool light briefly assemble into the silhouette of an SVG leaf before drifting apart again.

**Implementation**  
Solve the target offline for a fixed light and receiver, then interpolate toward the fitted patch directions during playback.

**Try** [Sea Window](Studies.md#sea-window)  
**Related looks** Water Caustics · Folia · Lumen Vector  
**Build guide** [A moving caustic on plaster](Experiments.md#focus)  
**Source** [Goal-Based Caustics](https://studios.disneyresearch.com/2011/04/11/goal-based-caustics/) · Marios Papas et al. · 2011  
*caustics · optics · focus · silhouette · inverse*

[Back to contents](#contents)

---

<a id="bidirectional-restir"></a>

## Bidirectional caustics

Bidirectional path resampling connects light and camera paths and reuses promising samples to recover difficult caustic contributions.

**Artist experiment**  
Rock a suspended prism so its brightest caustic slips around a corner and pools in the shadow of the next panel.

**Implementation**  
Use a ray-traceable scene and reservoirs for path reuse, with an offline bake if connections exceed the frame budget.

**Try** [Gold Split](Studies.md#gold-split)  
**Related looks** Prism · White Box · Water Caustics  
**Source** [ReSTIR BDPT: Bidirectional ReSTIR Path Tracing with Caustics](https://research.nvidia.com/labs/rtr/publication/hedstrom2025restir/) · Trevor Hedstrom, Markus Kettunen, Daqi Lin, Chris Wyman and Tzu-Mao Li · 2025  
*restir · caustics · reflections · transport · glass*

[Back to contents](#contents)

---

<a id="specular-manifold"></a>

## Focused glints

Solving mirror and refraction constraints along a path lets a renderer find narrow caustics and glints from fine surface detail.

**Artist experiment**  
Draw a narrow light over hammered copper so only a few tiny dents catch fire together.

**Implementation**  
Requires differentiable surface information and a robust iterative path solver, so start with a baked sweep and check for missing glints.

**Try** [Meniscus](Studies.md#meniscus)  
**Related looks** Shimmer · Quicksilver · Prism  
**Source** [Specular Manifold Sampling for Rendering High-Frequency Caustics and Glints](https://rgl.epfl.ch/publications/Zeltner2020Specular) · Tizian Zeltner, Iliyan Georgiev and Wenzel Jakob · 2020  
*caustics · glints · sparkle · normal-map · specular*

[Back to contents](#contents)

---

<a id="thin-film-interference"></a>

## Soap-film iridescence

The model integrates thin-film interference into microfacet shading to produce angle-dependent RGB reflections across varying film thickness.

**Artist experiment**  
Let a pearl rim drift between rose, celadon and violet while the clouds stay clear through the center of the bubble.

**Implementation**  
For fixed refractive indices, bake a lookup by angle and thickness, filter the thickness field and limit the reflected contribution.

**Try** [Meniscus](Studies.md#meniscus)  
**Related looks** Horizon · Prism · Dispersion  
**Build guide** [A moving caustic on plaster](Experiments.md#focus)  
**Source** [A Practical Extension to Microfacet Theory for the Modeling of Varying Iridescence](https://belcour.github.io/blog/research/publication/2017/05/01/brdf-thin-film.html) · Laurent Belcour and Pascal Barla · 2017  
*iridescence · interference · rainbow · bubble · spectral · glass*

[Back to contents](#contents)

---

<a id="ray-wave-cloth"></a>

## Woven diffraction

A hybrid model combines ray and wave optics to describe reflection and transmission by the twisted strands in woven yarn.

**Artist experiment**  
Rake a window of light across translucent silk and let the weave flash a different color along each fold.

**Implementation**  
A faithful fit needs ply scattering data and yarn orientations, with directional filtering when a pixel spans many threads.

**Try** [Velours](Studies.md#velours)  
**Related looks** Selvedge · Silk · Folds  
**Source** [Realistic Cloth Rendering with a Ray-Wave Hybrid Shading Model](https://research.nvidia.com/labs/rtr/publication/yu2025realistic/) · Blaire Yu, Bruce Walter, Steve Marschner and Andrea Weidlich · 2025  
*cloth · silk · weave · diffraction · sheen · light*

[Back to contents](#contents)

---

<a id="environment-glints"></a>

## Environmental glints

Filtering a small set of lighting regions estimates how many tiny facets in a pixel reflect each part of the environment.

**Artist experiment**  
Scatter flecks of gold leaf over the painting and let a passing strip of sky awaken them in small constellations.

**Implementation**  
Reduce the environment to a few near-uniform regions, filter their masks by roughness and keep facet seeds fixed on the artwork.

**Try** [Cold Wax](Studies.md#cold-wax)  
**Related looks** Shimmer · Living Oil · Quicksilver  
**Source** [Real-time Image-based Lighting of Glints](https://cg.cs.uni-bonn.de/publications/kneiphof-2025-real) · Tom Kneiphof and Reinhard Klein · 2025  
*glitter · metallic · glints · reflections · microfacets*

[Back to contents](#contents)

---

<a id="ggx-visible-normals"></a>

## Rough metal reflections

Mapping a projected ellipsoid onto a hemisphere allows direct sampling of the GGX microfacet normals visible from a given viewpoint.

**Artist experiment**  
Move a long softbox across brushed silver so the reflection widens where the painting turns granular.

**Implementation**  
Use a tangent frame, roughness in both axes and matching sampling weights, with a lower roughness bound for numerical stability.

**Try** [Sky Mantle](Studies.md#sky-mantle)  
**Related looks** Quicksilver · Horizon · Shimmer  
**Source** [Sampling the GGX Distribution of Visible Normals](https://jcgt.org/published/0007/04/01/paper.pdf) · Eric Heitz · 2018  
*ggx · metal · roughness · microfacet · sampling*

[Back to contents](#contents)

---

<a id="radial-light-shafts"></a>

## Crepuscular rays

Accumulating light along screen-space lines toward a bright source turns gaps in an occlusion mask into shafts of light.

**Artist experiment**  
Fan warm sunbeams through breaks in a cloud bank, letting each shaft widen behind the dark faces of the pyramids.

**Implementation**  
Sample a separate sun visibility mask, fade near screen boundaries and composite behind opaque silhouettes to prevent light leaks.

**Try** [Sky Mantle](Studies.md#sky-mantle)  
**Related looks** Horizon · Living Light · White Box  
**Build guide** [A sea without marching rows](Experiments.md#ocean)  
**Source** [GPU Gems 3, Chapter 13. Volumetric Light Scattering as a Post-Process](https://developer.nvidia.com/gpugems/gpugems3/part-ii-light-and-shadows/chapter-13-volumetric-light-scattering-post-process) · Kenny Mitchell · 2007  
*sunbeams · rays · shafts · clouds · occlusion*

[Back to contents](#contents)

---

<a id="contact-soft-shadows"></a>

## Contact-hardening shadows

Estimating the distance to blockers in a shadow map lets the filter radius grow as the shadow moves away from contact.

**Artist experiment**  
Anchor a raised paper fold with a hairline shadow that opens into a soft wash as the fold lifts.

**Implementation**  
Requires light-space depth, a tuned depth bias and a bounded blocker search to control cost and avoid detached shadows.

**Try** [Slip Fault](Studies.md#slip-fault)  
**Related looks** Plain · Vellum · White Box  
**Build guide** [Paper with a hidden lamp](Experiments.md#folds)  
**Source** [Percentage-Closer Soft Shadows](https://developer.download.nvidia.com/shaderlibrary/docs/shadow_PCSS.pdf) · Randima Fernando · 2005  
*shadows · soft · penumbra · relief · pcss*

[Back to contents](#contents)

---

<a id="droplet-scattering"></a>

## Sunlit cloud scattering

Blending a forward Henyey–Greenstein peak with a Draine phase function approximates how water droplets scatter light at different angles.

**Artist experiment**  
Allow a cool bank of fog to catch a bright apricot edge only as it passes in front of the sun.

**Implementation**  
Needs a density field, view and light directions and a droplet size within the fitted range, with optical depth limiting the glow.

**Try** [Sky Mantle](Studies.md#sky-mantle)  
**Related looks** Horizon · Smoke · Christmas  
**Source** [An Approximate Mie Scattering Function for Fog and Cloud Rendering](https://research.nvidia.com/labs/rtr/approximate-mie/) · Johannes Jendersie and Eugene d’Eon · 2023  
*fog · clouds · mie · sun · haze · droplets*

[Back to contents](#contents)

---

<a id="gabor-volumes"></a>

## Directional volume detail

Gabor primitives separate density detail by orientation and spatial frequency so renderers can progressively omit selected bands.

**Artist experiment**  
Carry fine combed mist along the engraved lines of the artwork while distant vapor softens into broad curls.

**Implementation**  
Fit the volume to oriented primitives ahead of time and test that changing detail preserves apparent density without popping.

**Try** [Patina](Studies.md#patina)  
**Related looks** Smoke · Filaments · Aurora  
**Source** [Gabor Fields: Orientation-Selective Level-of-Detail for Volume Rendering](https://arcanous98.github.io/projectPages/gaborVolumes.html) · Jorge Condor, Nicolai Hermann, Mehmet Ata Yurtsever and Piotr Didyk · 2026  
*volume · fog · smoke · gabor · frequency · lod*

[Back to contents](#contents)

---

<a id="restir-gi"></a>

## Indirect light reuse

Resampling promising indirect paths from nearby pixels and previous frames reduces noise in multi-bounce lighting.

**Artist experiment**  
Let a moving amber panel softly color the ivory walls across from it, then cool them as it closes.

**Implementation**  
Requires a ray-traceable scene, per-pixel sample history and visibility checks, with a reset when a look changes.

**Try** [Quiet Arcade](Studies.md#quiet-arcade)  
**Related looks** White Box · Living Light · Horizon  
**Source** [ReSTIR GI: Path Resampling for Real-Time Path Tracing](https://research.nvidia.com/publication/2021-06_restir-gi-path-resampling-real-time-path-tracing) · Yaobin Ouyang, Shiqiu Liu, Markus Kettunen, Matt Pharr and Jacopo Pantaleoni · 2021  
*bounce · restir · gi · indirect · lighting · paths*

[Back to contents](#contents)

---

<a id="layered-reservoirs"></a>

## Light behind moving objects

Moving samples between depth layers lets a renderer reuse lighting on surfaces that emerge from behind an occluder.

**Artist experiment**  
Sweep dark shutters across a glowing room so the light behind each slat returns smoothly as it opens.

**Implementation**  
Keep several depth ranges and sample reservoirs per pixel, cap memory use and discard histories after geometry or camera cuts.

**Try** [Quiet Arcade](Studies.md#quiet-arcade)  
**Related looks** White Box · Folia · Orrery  
**Source** [Multi-Layer Reservoir Splatting for Temporal Reuse under Disocclusion](https://research.nvidia.com/labs/rtr/publication/hong2026multilayer/) · Pengpei Hong, Song Zhang, Daqi Lin, Markus Kettunen, Chris Wyman and Cem Yuksel · 2026  
*disocclusion · restir · temporal · lighting · noise · layers*

[Back to contents](#contents)

---

<a id="variance-guided-filtering"></a>

## Stable indirect light

Temporal accumulation provides luminance variance estimates that guide a multiscale wavelet filter on sparse path-traced light.

**Artist experiment**  
Settle grain in the reflected light beneath a floating lantern while retaining the bright points on the water.

**Implementation**  
Provide motion vectors, depth and normals, reject mismatched history and keep intentional glints separate from diffuse filtering.

**Try** [Sky Mantle](Studies.md#sky-mantle)  
**Related looks** Living Light · Horizon · White Box  
**Source** [Spatiotemporal Variance-Guided Filtering: Real-Time Reconstruction for Path-Traced Global Illumination](https://research.nvidia.com/publication/2017-07_spatiotemporal-variance-guided-filtering-real-time-reconstruction-path-traced) · Christoph Schied et al. · 2017  
*denoise · temporal · variance · svgf · wavelet · lighting*

[Back to contents](#contents)

---

<a id="spatiotemporal-blue-noise"></a>

## Blue noise through time

Optimizing sample masks in space and time shapes stochastic error so individual frames and accumulated sequences can both retain blue-noise characteristics.

**Artist experiment**  
Let fine mist fade smoothly to black over a night sky without crawling speckles in the darkest bands.

**Implementation**  
Use a precomputed mask sequence keyed to presented frames, then check for tiling and temporal beats at the projector refresh rate.

**Try** [Patina](Studies.md#patina)  
**Related looks** Smoke · Horizon · Aurora  
**Source** [Spatiotemporal Blue Noise Masks](https://research.nvidia.com/publication/2022-07_spatiotemporal-blue-noise-masks) · Alan Wolfe, Nathan Morrical, Tomas Akenine-Möller and Ravi Ramamoorthi · 2022  
*sampling · dithering · temporal · noise · fog · performance*

[Back to contents](#contents)

---

<a id="sky-aerial-perspective"></a>

## Atmospheric perspective

Small lookup tables and a multiple-scattering approximation let changing atmospheric conditions influence both the sky and the haze over distant surfaces.

**Artist experiment**  
Ease from a clear peach horizon into a smoky lilac dusk, letting distant pyramids lose contrast before those in front.

**Implementation**  
Provide sun direction and distance estimates, refresh scattering tables when the atmosphere changes and composite before tone mapping.

**Try** [Sky Mantle](Studies.md#sky-mantle)  
**Related looks** Horizon · Orrery · Christmas  
**Source** [A Scalable and Production Ready Sky and Atmosphere Rendering Technique](https://onlinelibrary.wiley.com/doi/full/10.1111/cgf.14050) · Sébastien Hillaire · 2020  
*sky · sunset · haze · atmosphere · daylight · scattering*

[Back to contents](#contents)

---

<a id="ocean-surface-detail"></a>

## Ocean horizon lighting

As waves shrink in the projected image, their detail moves from surface geometry to normals and finally into the distribution of reflected light.

**Artist experiment**  
Break the nearby moon path into separate moving shards that merge into a narrow satin strip at the horizon.

**Implementation**  
Estimate wave footprint per pixel and account for unresolved slope variance only once when blending normals into roughness.

**Try** [Blue Hour](Studies.md#blue-hour)  
**Related looks** Horizon · Tidal · Undertow  
**Build guide** [A sea without marching rows](Experiments.md#ocean)  
**Source** [Real-time Realistic Ocean Lighting using Seamless Transitions from Geometry to BRDF](https://onlinelibrary.wiley.com/doi/10.1111/j.1467-8659.2009.01618.x/full) · Eric Bruneton, Fabrice Neyret and Nicolas Holzschuch · 2010  
*ocean · reflections · waves · roughness · horizon · aliasing*

[Back to contents](#contents)

---

<a id="whitecap-coverage"></a>

## Whitecap coverage

A filterable measure of wave deformation estimates whitecap coverage across different viewing distances.

**Artist experiment**  
Feather only the folding crests with sea glass green, allowing distant flecks to blend into a faint band of light.

**Implementation**  
Use horizontal displacement derivatives and filtered deformation statistics, leaving individual flying spray droplets to a separate pass.

**Try** [Blue Hour](Studies.md#blue-hour)  
**Related looks** Horizon · Tidal · Undertow III  
**Build guide** [A sea without marching rows](Experiments.md#ocean)  
**Source** [Real-time Animation and Rendering of Ocean Whitecaps](https://liris.cnrs.fr/Documents/Liris-5812.pdf) · Jonathan Dupuy and Eric Bruneton · 2012  
*ocean · waves · whitecaps · foam · distance · filtering*

[Back to contents](#contents)

---

<a id="cloud-distance-skipping"></a>

## Cloud interiors

Compressed distance fields accelerate marching through empty space in a voxel cloud renderer with separate approximations for edge shading and interior glow.

**Artist experiment**  
Set a slow pulse of cream light inside a dense bank of clouds and let a ragged blue edge pass over the sun.

**Implementation**  
Keep distance bounds conservative after density edits and clamp long steps near wisps so thin strands survive at preview resolution.

**Try** [Sky Mantle](Studies.md#sky-mantle)  
**Related looks** Horizon · Smoke · Christmas  
**Build guide** [A sea without marching rows](Experiments.md#ocean)  
**Source** [Nubis³](https://www.guerrilla-games.com/read/nubis-cubed) · Andrew Schneider · 2023  
*clouds · volume · voxels · sky · lighting · performance*

[Back to contents](#contents)

---

<a id="icarus-sky"></a>

## Full-range sky lighting

The Icarus preprint describes a learned sky model that places the sun and cloud formations in an environment map with a wide exposure range.

**Artist experiment**  
Move a fine break in an overcast sky across polished metal and let a single sharp reflection cross its broad gray surface.

**Implementation**  
Requires a compatible trained model or prepared sky maps, with a check that sun intensity survives the lighting pass before display compression.

**Try** [Sky Mantle](Studies.md#sky-mantle)  
**Related looks** Horizon · Quicksilver · Prism  
**Source** [Full Dynamic Range Sky-Modelling For Image Based Lighting](https://arxiv.org/abs/2603.05758) · Ian J. Maquignaz · 2026  
*sky · sun · cloud · exposure · environment · hdr*

[Back to contents](#contents)

---

<a id="partitioned-specular-paths"></a>

## Tiled caustic search

Partitioning the search into tiles limits each specular path solve to a local region and builds a distribution for better starting guesses.

**Artist experiment**  
Track small knots of light beneath a turning cut-glass pendant as separate facets catch the window.

**Implementation**  
Retain separate candidate distributions per tile and test path validity after motion before recycling caustic samples.

**Try** [Borrowed Sun](Studies.md#borrowed-sun)  
**Related looks** Prism · Water Caustics · Orrery  
**Source** [Sample Space Partitioning and Spatiotemporal Resampling for Specular Manifold Sampling](https://research.nvidia.com/labs/rtr/publication/hong2025partition/) · Pengpei Hong, Meng Duan, Beibei Wang, Cem Yuksel, Tizian Zeltner and Daqi Lin · 2025  
*caustics · refraction · manifold · restir · sampling*

[Back to contents](#contents)

---

<a id="area-emitter-caustics"></a>

## Broad-source caustics

An optimized set of point emitters approximates a real area light for designing freeform surfaces that redirect its illumination.

**Artist experiment**  
Give a luminous window a frosted lens that gathers its broad glow into a soft petal pattern over the floor.

**Implementation**  
Fit the emitter from measured illumination and optimize the lens offline, then verify blur with the full source width.

**Try** [Quiet Arcade](Studies.md#quiet-arcade)  
**Related looks** Caustics · White Box · Folia  
**Source** [Computational Caustic Design for Surface Light Source](https://orca.cardiff.ac.uk/id/eprint/182369/) · Sizhuo Zhou, Yuou Sun, Bailin Deng and Juyong Zhang · 2026  
*caustics · lamp · emitter · optics · lens · inverse*

[Back to contents](#contents)

---

<a id="edge-diffraction"></a>

## Light around corners

An edge formulation of Fraunhofer diffraction models light spreading around corners of polygonal geometry.

**Artist experiment**  
Let a hairline of spectral light escape from a nearly closed paper slit, with the widest fringe at the narrowest opening.

**Implementation**  
Use finite aperture geometry and wavelength samples, with a precomputed profile for fixed shapes and filtering for subpixel fringes.

**Try** [Fault Garden](Studies.md#fault-garden)  
**Related looks** Vellum · Prism · Lumen Vector  
**Source** [A Free-Space Diffraction BSDF](https://www.shlomisteinberg.com/2024/04/05/free_space_diffractions_bsdf/) · Shlomi Steinberg et al. · 2024  
*diffraction · edges · spectrum · aperture · shadow*

[Back to contents](#contents)

---

<a id="gaussian-light-transport"></a>

## Fitted indirect light

A Gaussian mixture fitted to the rendering equation encodes light transport across position, direction, normal and material attributes.

**Artist experiment**  
Slide the viewpoint past an ivory recess and let indirect color travel along the bevels of its copper inlay.

**Implementation**  
Fit scene lighting offline and cull Gaussians at playback, checking the fit again before changing geometry, materials or illumination.

**Try** [Quiet Arcade](Studies.md#quiet-arcade)  
**Related looks** White Box · Folds · Plain  
**Source** [Gaussian Light Transport](https://patrick-attimont.com/projects/gaussian-light-transport/) · Patrick Attimont, Kartic Subr and Cyril Soler · 2026  
*lighting · transport · gaussian · indirect · fitting · radiance*

[Back to contents](#contents)

---

<a id="holographic-radiance-cascades"></a>

## Light across flat shapes

The Holographic Radiance Cascades preprint combines short ray intervals across multiple probe levels to estimate light transfer in two dimensions.

**Artist experiment**  
Carry light from a moving ink stroke into the neighboring open chambers of an SVG and let closed contours cut crisp shadows.

**Implementation**  
Rasterize emitter and opacity masks in painting space, test on a reduced grid and check thin walls for leakage before upscaling.

**Try** [Gilt Edge](Studies.md#gilt-edge)  
**Related looks** Lumen Vector · Line Trace · Folia  
**Source** [Holographic Radiance Cascades for 2D Global Illumination](https://arxiv.org/abs/2505.02041) · Rouli Freeman, Alexander Sannikov and Adrian Margel · 2025  
*lighting · cascades · radiance · svg · glow · occlusion*

[Back to contents](#contents)

---
