[Framespace](README.md)   /   [Studies](Studies.md)   /   [Build guides](Experiments.md)   /   [Index](techniques-v1.json)

# Translucency, hair and velvet

20 references. **Try** opens a related Studio study. Each experiment describes further work for a renderer.

## Contents

- [Diffusion under marble](Materials.md#dipole-diffusion) · 2001
- [Random walks inside wax](Materials.md#subsurface-random-walk) · 2014
- [Guided light in jade](Materials.md#boundary-guided-scattering) · 2025
- [Jade relief in one pass](Materials.md#curvature-translucency) · 2010
- [Two-pass diffusion](Materials.md#separable-diffusion) · 2015
- [Light through thin skin](Materials.md#thickness-transmittance) · 2010
- [Variegated wax](Materials.md#factored-translucency) · 2006
- [Editable scattering depth](Materials.md#editable-diffusion-basis) · 2008
- [Leaf tissue and cuticle](Materials.md#leaf-tissue-light) · 2005
- [Scattering across silhouettes](Materials.md#reservoir-subsurface) · 2024
- [Crisp and diffuse transmission](Materials.md#hybrid-subsurface) · 2025
- [Learned stone translucency](Materials.md#learned-subsurface) · 2024
- [Melanin and strand roughness](Materials.md#pigmented-curves) · 2023
- [Tilted cuticle glints](Materials.md#elliptical-fibers) · 2022
- [Fine strand coverage](Materials.md#strand-coverage) · 2025
- [Light inside dense fibers](Materials.md#fiber-volume-scattering) · 2026
- [Velvet grazing light](Materials.md#microfacet-sheen) · 2017
- [Soft pile and dust](Materials.md#multiple-scattering-sheen) · 2022
- [Caustics cast by glass](Materials.md#mesh-photon-footprints) · 2020
- [Ripples cast onto walls](Materials.md#cascaded-water-caustics) · 2020

<a id="dipole-diffusion"></a>

## Diffusion under marble

A single-scattering solution and a dipole approximation for repeated scattering carry light from one surface point to another.

**Artist experiment**  
Sweep a broad lamp across white marble and let mineral veins stay visible inside the softened shadow edge.

**Implementation**  
Specify scattering and absorption in consistent distance units and use a thick body with a locally flat surface for the dipole approximation.

**Try** [Quiet Arcade](Studies.md#quiet-arcade)  
**Related looks** White Box · Plain · Folds  
**Source** [A Practical Model for Subsurface Light Transport](https://graphics.stanford.edu/~srm/publications/SG01-subsurf-abstract.html) · Henrik Wann Jensen, Stephen R. Marschner, Marc Levoy and Pat Hanrahan · 2001  
*sss · subsurface · marble · jade · diffusion · bssrdf*

[Back to contents](#contents)

---

<a id="subsurface-random-walk"></a>

## Random walks inside wax

Sampling internal paths with a distribution inspired by zero-variance walks reduces noise in Monte Carlo transport through translucent solids.

**Artist experiment**  
Shine a pin of light into the foot of a milky wax column and watch it diffuse around the curved lip.

**Implementation**  
Trace weighted paths inside a closed volume with known extinction and a phase function, then use the converged result as a reference for faster approximations.

**Try** [Sky Mantle](Studies.md#sky-mantle)  
**Related looks** Orrery · Horizon · Living Light  
**Build guide** [Jade, honey and wax](Experiments.md#jade)  
**Source** [A Zero-variance-based Sampling Scheme for Monte Carlo Subsurface Scattering](https://cgg.mff.cuni.cz/~jaroslav/papers/2014-zerovar/) · Jaroslav Křivánek and Eugene d’Eon · 2014  
*sss · subsurface · wax · volume · monte-carlo · absorption*

[Back to contents](#contents)

---

<a id="boundary-guided-scattering"></a>

## Guided light in jade

A radiance distribution learned at the material boundary steers a Dwivedi sampler toward illuminated regions during internal random walks.

**Artist experiment**  
Send two narrow beams into a carved jade arch and let green light bloom around the inner curve where the beams meet.

**Implementation**  
Train the boundary distribution under the intended lights and monitor variance when the illumination moves away from the fitted configuration.

**Try** [Quiet Arcade](Studies.md#quiet-arcade)  
**Related looks** White Box · Lumen Vector · Prism  
**Source** [A Data-Driven Approach to Dwivedi Guiding](https://cgg.mff.cuni.cz/publications/a-data-driven-approach-to-dwivedi-guiding/) · Darryl Gouder, Jiří Vorba, Marc Droske and Alexander Wilkie · 2025  
*sss · subsurface · jade · transport · guiding · dwivedi*

[Back to contents](#contents)

---

<a id="curvature-translucency"></a>

## Jade relief in one pass

A local reflectance function changes its response with surface curvature to approximate scattering in marble and jade without a diffusion pass.

**Artist experiment**  
Catch pale celadon light along the round shoulders of a carving while broad flat faces retain their dark mineral color.

**Implementation**  
Estimate curvature from smoothed relief normals, clamp spikes at SVG boundaries and reserve deep transmission for a separate model.

**Try** [Soft Jade](Studies.md#soft-jade)  
**Related looks** Atelier · Lumen Vector · Folds  
**Build guide** [Jade, honey and wax](Experiments.md#jade)  
**Source** [Curvature-Dependent Reflectance Function for Rendering Translucent Materials](https://qlab2022.github.io/pubdata/Kubo2010SIGGRAPH/paper.pdf) · Hiroyuki Kubo, Yoshinori Dobashi and Shigeo Morishima · 2010  
*jade · marble · curvature · relief · sss · preview*

[Back to contents](#contents)

---

<a id="separable-diffusion"></a>

## Two-pass diffusion

Relaxing radial symmetry lets two perpendicular one-dimensional filters approximate a light diffusion profile on a surface.

**Artist experiment**  
Soften the terminator of a peach porcelain sphere and leave its pinpoint reflections clear enough to read the glaze.

**Implementation**  
Filter diffuse lighting in linear color, scale radius by projected size and reject samples crossing depth or panel boundaries before adding specular light.

**Try** [Sky Mantle](Studies.md#sky-mantle)  
**Related looks** Horizon · Plain · Living Light  
**Build guide** [Jade, honey and wax](Experiments.md#jade)  
**Source** [Separable Subsurface Scattering](https://iryoku.com/separable-sss/) · Jorge Jimenez et al. · 2015  
*sss · subsurface · skin · wax · diffuse · performance*

[Back to contents](#contents)

---

<a id="thickness-transmittance"></a>

## Light through thin skin

A transmission lookup derived from layered skin scattering adds backlighting through thin geometry to screen-space diffusion.

**Artist experiment**  
Turn a thin folded sheet toward the sunset and let the narrowest edges flush from amber to rose before its face lights up.

**Implementation**  
Use linear light-space depth to estimate thickness, limit self-shadow bias and reject entry samples from unrelated overlapping surfaces.

**Try** [Fault Garden](Studies.md#fault-garden)  
**Related looks** Vellum · Folds · Folia  
**Build guide** [Jade, honey and wax](Experiments.md#jade)  
**Source** [Real-Time Realistic Skin Translucency](https://www.iryoku.com/translucency/) · Jorge Jimenez, David Whelan, Veronica Sundstedt and Diego Gutierrez · 2010  
*skin · sss · backlight · translucency · thickness · wax*

[Back to contents](#contents)

---

<a id="factored-translucency"></a>

## Variegated wax

Matrix factorization compresses spatially varying subsurface responses measured with a projector and camera so the material can be mapped onto other shapes.

**Artist experiment**  
Let a moving window reveal two poured waxes inside one relief, with a clear honey current threading opaque ivory.

**Implementation**  
Requires calibrated measurements or simulated responses, with enough factors to preserve material boundaries and enough spatial samples to resolve narrow veins.

**Try** [Ink Raft](Studies.md#ink-raft)  
**Related looks** Marbling · Vellum · Plain  
**Source** [A Compact Factored Representation of Heterogeneous Subsurface Scattering](https://people.csail.mit.edu/wojciech/CompactBSSRDF/) · Pieter Peers et al. · 2006  
*wax · marble · heterogeneous · sss · capture · projection*

[Back to contents](#contents)

---

<a id="editable-diffusion-basis"></a>

## Editable scattering depth

A compact basis of diffusion profiles and precomputed transport allow interactive edits to a homogeneous translucent material under changing light.

**Artist experiment**  
Move the same shell from dense chalk to glowing alabaster over a minute as a light slowly rises behind it.

**Implementation**  
Precompute transport on fixed geometry and keep material coefficients inside the fitted family so interpolation remains stable.

**Try** [Sky Mantle](Studies.md#sky-mantle)  
**Related looks** Orrery · Horizon · White Box  
**Source** [Real-time Editing and Relighting of Homogeneous Translucent Materials](https://research.nvidia.com/publication/2008-06_real-time-editing-and-relighting-homogeneous-translucent-materials) · Rui Wang et al. · 2008  
*wax · jade · relighting · diffusion · pca · subsurface*

[Back to contents](#contents)

---

<a id="leaf-tissue-light"></a>

## Leaf tissue and cuticle

Spatially varying reflection and transmission functions capture the combination of surface roughness and scattering inside leaf tissue.

**Artist experiment**  
Open a fan of translucent leaves and let warm light travel through the green blades while their raised veins hold cooler shadows.

**Implementation**  
Keep front and back illumination separate and use vein and tissue masks in leaf coordinates so transmitted color follows the moving surface.

**Try** [Paper Moons](Studies.md#paper-moons)  
**Related looks** Folia · Mycelium · Line Trace  
**Source** [Real-Time Rendering of Plant Leaves](https://www.microsoft.com/en-us/research/publication/real-time-rendering-of-plant-leaves/) · Lifeng Wang, Wenle Wang, Julie Dorsey, Xu Yang, Baining Guo and Heung-Yeung Shum · 2005  
*leaf · foliage · veins · transmission · tissue · translucency*

[Back to contents](#contents)

---

<a id="reservoir-subsurface"></a>

## Scattering across silhouettes

Reservoir resampling reuses diffusion paths across pixels and frames to reduce noise in path-traced subsurface illumination.

**Artist experiment**  
Move a pearl crescent across a spotlight and keep its inner curve luminous as the illuminated side slips behind it.

**Implementation**  
Provide scene intersections and surface sample histories, then revalidate candidate paths when silhouettes move or the material changes.

**Try** [Sky Mantle](Studies.md#sky-mantle)  
**Related looks** Orrery · Horizon · Prism  
**Source** [ReSTIR Subsurface Scattering for Real-Time Path Tracing](https://mircowerner.com/publications/restir-sss.html) · Mirco Werner, Vincent Schüßler and Carsten Dachsbacher · 2024  
*sss · restir · bssrdf · diffusion · path-tracing · reuse*

[Back to contents](#contents)

---

<a id="hybrid-subsurface"></a>

## Crisp and diffuse transmission

The hybrid renderer traces the first scattering event and uses a corrected diffusion profile for subsequent events.

**Artist experiment**  
Push a narrow slit of light through rose quartz so a bright core survives inside a much wider coral glow.

**Implementation**  
Separate the first-order contribution from the diffusion profile to avoid double counting light, and budget ray queries before enabling live playback.

**Try** [Meniscus](Studies.md#meniscus)  
**Related looks** Prism · White Box · Living Light  
**Build guide** [Jade, honey and wax](Experiments.md#jade)  
**Source** [Real-Time Subsurface Scattering via Hybrid ReSTIR-Path-Tracing and Diffusion](https://advances.realtimerendering.com/s2025/content/sss-siggraph-2025-advances-published.pdf) · Tianyi Zhang and Eugene d’Eon · 2025  
*sss · wax · skin · hybrid · diffusion · restir*

[Back to contents](#contents)

---

<a id="learned-subsurface"></a>

## Learned stone translucency

A compact neural network represents how light moves between positions and directions in a translucent object with spatially varying scattering.

**Artist experiment**  
Relight a fixed slice of banded agate from different sides so the pale seams diffuse light farther than the rust-colored layers.

**Implementation**  
Fit an object-specific model from transport samples and test held-out lighting directions before trusting the effect on a projection.

**Try** [Ink Raft](Studies.md#ink-raft)  
**Related looks** Marbling · Plain · Prism  
**Source** [Neural SSS: Lightweight Object Appearance Representation](https://onlinelibrary.wiley.com/doi/full/10.1111/cgf.15158) · T. TG, D. M. Tran, H. W. Jensen, R. Ramamoorthi and J. R. Frisvad · 2024  
*sss · neural · bssrdf · light · marble · heterogeneous*

[Back to contents](#contents)

---

<a id="pigmented-curves"></a>

## Melanin and strand roughness

A pigmented core filters transmitted light according to two melanin concentrations while longitudinal and azimuthal roughness shape the highlights around a strand.

**Artist experiment**  
Turn a set of SVG lines into a flowing lock of chestnut hair with warm copper transmission beneath a cool narrow sheen.

**Implementation**  
Supply continuous curve tangents and cross-section coordinates, exposing pigment concentration and the two roughness controls independently.

**Try** [Thistledown](Studies.md#thistledown)  
**Related looks** Filaments · Silk · Selvedge  
**Build guide** [One stroke into a bundle of fibers](Experiments.md#fiber)  
**Source** [Physically Based Rendering, Fourth Edition, Section 9.9. Scattering from Hair](https://www.pbr-book.org/4ed/Reflection_Models/Scattering_from_Hair) · Matt Pharr, Wenzel Jakob and Greg Humphreys · 2023  
*hair · curves · melanin · roughness · fibers · absorption*

[Back to contents](#contents)

---

<a id="elliptical-fibers"></a>

## Tilted cuticle glints

A rough cylinder with tilted cuticle scales and an elliptical cross-section reproduces directional glints in scattered light from hair.

**Artist experiment**  
Thread flattened fibers through a braid and let tiny glints pass from strand to strand whenever a twist faces the sun.

**Implementation**  
Maintain a stable frame and cross-section orientation along every curve and filter narrow highlights when a strand falls below pixel width.

**Try** [Thistledown](Studies.md#thistledown)  
**Related looks** Filaments · Suture · Shimmer  
**Build guide** [One stroke into a bundle of fibers](Experiments.md#fiber)  
**Source** [A Microfacet-based Hair Scattering Model](https://publikationen.bibliothek.kit.edu/en/1000150034) · W. Huang, M. B. Hullin and J. Hanika · 2022  
*hair · glints · microfacet · curves · elliptical · fibers*

[Back to contents](#contents)

---

<a id="strand-coverage"></a>

## Fine strand coverage

A small visibility buffer keeps the nearest strand fragments while accumulated coverage estimates opacity from deeper strands.

**Artist experiment**  
Lay fine luminous threads across a dark field and let crowded crossings become velvet-dense without losing the finest loose ends.

**Implementation**  
Bound fragment storage per pixel, integrate partial coverage and test opacity at both preview and projection resolution.

**Try** [Thistledown](Studies.md#thistledown)  
**Related looks** Filaments · Line Trace · Silk  
**Source** [Strand-based Hair and Fur in Indiana Jones and the Great Circle](https://advances.realtimerendering.com/s2025/content/Strand%20Hair%20in%20IJGC%20-%20Final%20Slides%20%28Post-Conference%29.pdf) · Sergei Kulikov · 2025  
*hair · curves · coverage · visibility · fibers · performance*

[Back to contents](#contents)

---

<a id="fiber-volume-scattering"></a>

## Light inside dense fibers

The renderer keeps explicit strands for direct light and approximates repeated scattering through dense hair as light moving through an anisotropic medium.

**Artist experiment**  
Illuminate a thick field of pale down from behind so the tips flash silver above a softly glowing amber undercoat.

**Implementation**  
Estimate fiber coverage and directional density separately from strand shading, with a lower-cost fallback for sparse regions.

**Try** [Thistledown](Studies.md#thistledown)  
**Related looks** Filaments · Selvedge · Silk  
**Build guide** [One stroke into a bundle of fibers](Experiments.md#fiber)  
**Source** [Efficient Fur and Hair Multiple Scattering Using Volumetric Approximation](https://njucg.github.io/efficient-fur-hair-ms-vol-approx-webpage/) · Ruike Hu et al. · 2026  
*hair · fur · volume · fibers · anisotropy · scattering*

[Back to contents](#contents)

---

<a id="microfacet-sheen"></a>

## Velvet grazing light

A microfacet distribution inspired by cylindrical fibers gives cloth a broad backscattering sheen whose spread changes with roughness.

**Artist experiment**  
Lift a narrow blush of red across dark plum velvet and let its folds disappear into the base color as they turn away.

**Implementation**  
Layer the sheen with a compensated diffuse base and keep the grazing response bounded when the view becomes tangent to the cloth.

**Try** [Velours](Studies.md#velours)  
**Related looks** Selvedge · Folds · Silk  
**Build guide** [One stroke into a bundle of fibers](Experiments.md#fiber)  
**Source** [Production Friendly Microfacet Sheen BRDF](https://blog.selfshadow.com/publications/s2017-shading-course/imageworks/s2017_pbs_imageworks_sheen.pdf) · Alejandro Conty Estevez and Christopher Kulla · 2017  
*velvet · sheen · fabric · microfiber · roughness · charlie*

[Back to contents](#contents)

---

<a id="multiple-scattering-sheen"></a>

## Soft pile and dust

Linearly transformed cosines approximate multiple scattering in a layer of fibers rising away from the underlying surface.

**Artist experiment**  
Let a satin-blue panel acquire a soft silver nap in the light, with bare streaks where fingertips would have brushed the dust away.

**Implementation**  
Use fitted transform coefficients over angle and roughness, mask the layer by pile density and attenuate the underlying surface as coverage rises.

**Try** [Velours](Studies.md#velours)  
**Related looks** Selvedge · Vellum · Plain  
**Source** [Practical Multiple-Scattering Sheen Using Linearly Transformed Cosines](https://www.disneyanimation.com/publications/practical-volumetric-sheen/) · Tizian Zeltner, Brent Burley and Matt Jen-Yuan Chiang · 2022  
*sheen · velvet · dust · pile · fibers · ltc*

[Back to contents](#contents)

---

<a id="mesh-photon-footprints"></a>

## Caustics cast by glass

Ray differentials estimate elliptical photon footprints on receiving surfaces while temporal feedback redistributes sampling toward complex caustics.

**Artist experiment**  
Suspend a clear bead above plaster and let a moving filament of concentrated light travel from the floor up the wall.

**Implementation**  
Trace from the light through the glass to actual receivers and clamp stretched footprints near discontinuities, using a baked pass when ray traversal is too costly.

**Try** [Meniscus](Studies.md#meniscus)  
**Related looks** Prism · White Box · Horizon  
**Build guide** [A moving caustic on plaster](Experiments.md#focus)  
**Source** [Generating Ray-Traced Caustic Effects in Unreal Engine 4, Part 1](https://developer.nvidia.com/blog/generating-ray-traced-caustic-effects-in-unreal-engine-4-part-1/) · Yaobin Ouyang and Xueqing Yang · 2020  
*caustics · glass · refraction · photons · receiver · mesh*

[Back to contents](#contents)

---

<a id="cascaded-water-caustics"></a>

## Ripples cast onto walls

Cascaded caustic maps distribute rays over a moving water surface at several scales and project reflected or refracted light onto nearby geometry.

**Artist experiment**  
Let the tide send broad pools of reflected light up a pale courtyard wall while smaller refracted ribbons drift across the submerged steps.

**Implementation**  
Provide water depth and normals plus receiver geometry, blend cascade overlaps and limit the approximation to a single water interaction.

**Try** [Sea Window](Studies.md#sea-window)  
**Related looks** Water Caustics · Tidal · White Box  
**Build guide** [A moving caustic on plaster](Experiments.md#focus)  
**Source** [Generating Ray-Traced Caustic Effects in Unreal Engine 4, Part 2](https://developer.nvidia.com/blog/generating-ray-traced-caustic-effects-in-unreal-engine-4-part-2/) · Yaobin Ouyang and Xueqing Yang · 2020  
*caustics · water · reflection · refraction · cascade · receiver*

[Back to contents](#contents)

---
