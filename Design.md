[Framespace](README.md)   /   [Studies](Studies.md)   /   [Build guides](Experiments.md)   /   [Index](techniques-v1.json)

# Computational design

27 references. **Try** opens a related Studio study. Each experiment describes further work for a renderer.

## Contents

- [Directional reaction and diffusion](Design.md#guided-reaction-diffusion) · 1991
- [Hinged kirigami](Design.md#hinged-kirigami) · 2026
- [Curved crease mechanics](Design.md#curved-crease-materials) · 2026
- [Palette-constrained mosaics](Design.md#palette-mesh) · 2026
- [Occlusion-aware vector regions](Design.md#occlusion-planar-maps) · 2026
- [Branching by space colonization](Design.md#branch-space-colonization) · 2008
- [Growth sequences for trees](Design.md#growing-tree-sequences) · 2025
- [Self-growing surface textures](Design.md#coarse-cell-decoding) · 2026
- [Self-organizing particle colonies](Design.md#neural-particle-growth) · 2026
- [Pigment-aware color mixing](Design.md#latent-pigment-mixing) · 2021
- [Layered watercolor glazes](Design.md#watercolor-glazes) · 1997
- [Coherent strokes across video](Design.md#stroke-surfaces) · 2005
- [Procedural wave noise](Design.md#spectral-wave-noise) · 2025
- [Periodic yarn patches](Design.md#periodic-yarn-patches) · 2018
- [Tonal stippling](Design.md#weighted-voronoi-dots) · 2002
- [Kinetic letterforms](Design.md#modal-letterforms) · 2026
- [Motion fitting for editable SVG](Design.md#motion-fitted-svg) · 2026
- [Interlocking tile deformation](Design.md#interlocking-tile-warp) · 2025
- [Nonperiodic tile fields](Design.md#wang-tile-fields) · 2003
- [Illustrated halftones](Design.md#artistic-halftone) · 1995
- [Coherent engraved shading](Design.md#tonal-hatch-maps) · 2001
- [Layered line animation](Design.md#layered-line-inbetweens) · 2026
- [Sculptural embroidery](Design.md#shrink-stitch-fields) · 2026
- [Pictorial letterforms](Design.md#pictorial-letterforms) · 2023
- [Prompted vector lettering](Design.md#prompted-vector-glyphs) · 2026
- [Ornamental path brush](Design.md#example-ornament-brush) · 2014
- [Two readings of one drawing](Design.md#progressive-ink-illusion) · 2026

<a id="guided-reaction-diffusion"></a>

## Directional reaction and diffusion

Two reacting fields can produce spots and stripes whose orientations follow locally varying diffusion directions.

**Artist experiment**  
Let coral markings grow along the drawn ridges, then turn into small pearl islands where the brushwork fades.

**Implementation**  
Build a smooth direction field from the drawing, constrain diffusion at panel edges and substep the grid to avoid instability.

**Try** [Salt Garden](Studies.md#salt-garden)  
**Related looks** Mycelium · Suture · Coral Current  
**Source** [Reaction-diffusion textures](https://publications.ri.cmu.edu/reaction-diffusion-textures) · Andrew Witkin and Michael Kass · 1991  
*growth · spots · stripes · coral · texture · svg*

[Back to contents](#contents)

---

<a id="hinged-kirigami"></a>

## Hinged kirigami

IsoGami searches tile shapes and joint layouts for repeating cut sheets that deploy through one coordinated motion.

**Artist experiment**  
Open a field of ivory tiles just enough to show copper light underneath, then let the narrow gaps breathe.

**Implementation**  
Solve a compatible repeating linkage offline and sample its motion at runtime. Independent hinge timing can tear shared edges.

**Try** [Slip Fault](Studies.md#slip-fault)  
**Related looks** Vellum · Folia  
**Build guide** [Paper with a hidden lamp](Experiments.md#folds)  
**Source** [IsoGami: Rigid-Deployable Kirigami Materials From Isohedral Tilings](https://thomaszewski.com/projects/isogami/index.html) · Guo Han et al. · 2026  
*paper · geometry · hinges · folding · tiles · fabrication*

[Back to contents](#contents)

---

<a id="curved-crease-materials"></a>

## Curved crease mechanics

Simulating a representative crease pattern lets a larger sheet inherit its effective resistance to bending and stretching.

**Artist experiment**  
Let a single broad swell cross a pleated paper sky, bending easily along the horizon and stiffening at the peaks.

**Implementation**  
Precompute a response for each crease family. Keep the fine visible folds aligned to the coarse sheet during deformation.

**Try** [Paper Moons](Studies.md#paper-moons)  
**Related looks** Folia · Folds  
**Build guide** [Paper with a hidden lamp](Experiments.md#folds)  
**Source** [A Unified Homogenization Framework for Straight- and Curved-Crease Origami Materials](https://thomaszewski.com/projects/origami-materials/index.html) · Mingjie Li et al. · 2026  
*origami · paper · creases · bending · relief*

[Back to contents](#contents)

---

<a id="palette-mesh"></a>

## Palette-constrained mosaics

ALPS optimizes a planar polygon mesh and its colors under geometric constraints, including the option of a fixed palette.

**Artist experiment**  
Reduce the painting to a small family of stained-glass colors, then pass narrow light through one tessera at a time.

**Implementation**  
Generate the mesh once per painting and check for crossed edges. Preserve the mask and animate only the lighting after mapping.

**Try** [Fault Garden](Studies.md#fault-garden)  
**Related looks** Vellum · Prism  
**Source** [Gradient Descent in the ALPS: Abstracted Low-Poly Stylization and Fabrication](https://igl.ethz.ch/projects/alps/) · Ruben Wiersma, Alexandre Binninger et al. · 2026  
*mosaic · stained-glass · geometry · fabrication · tessellation · palette*

[Back to contents](#contents)

---

<a id="occlusion-planar-maps"></a>

## Occlusion-aware vector regions

A spatial hierarchy partitions projected curves into shaded regions while keeping track of which surfaces are visible.

**Artist experiment**  
Trace the ridges of a relief in silver and let each line vanish precisely where the nearer surface covers it.

**Implementation**  
Extract curves and depth from a relief mesh. Cache a planar map for the fixed projector view and rebuild after geometry changes.

**Try** [Gilt Edge](Studies.md#gilt-edge)  
**Related looks** Line Trace · Lumen Vector · Soundings  
**Source** [Robust Planar Maps for 3D Vectorization](https://www.cs.cmu.edu/~kmcrane/Projects/RobustPlanarMaps/index.html) · Robert Fuchs and Keenan Crane · 2026  
*vector · svg · contour · geometry · occlusion · relief*

[Back to contents](#contents)

---

<a id="branch-space-colonization"></a>

## Branching by space colonization

Branches compete for nearby markers of empty space, allowing a common growth rule to form tree crowns and networks of veins.

**Artist experiment**  
Seed the darkest ink with pale shoots that divide toward unoccupied flecks of color and leave the sky open.

**Implementation**  
Use spatial bins for neighbor searches, remove reached markers and cap the number of segments. Keep roots attached to the SVG.

**Try** [Understory](Studies.md#understory)  
**Related looks** Mycelium · Filaments  
**Source** [Modeling Biological Patterns using the Space Colonization Algorithm](https://www.algorithmicbotany.org/papers/runionsa.th2008.html) · Adam Runions · 2008  
*botany · growth · branching · veins · forest · svg*

[Back to contents](#contents)

---

<a id="growing-tree-sequences"></a>

## Growth sequences for trees

A multiresolution transformer generates tree structures over time and can also condition tree generation on images or point clouds.

**Artist experiment**  
Grow a slender grove inside a painted arch and carry warm light from the trunks into the newest twigs.

**Implementation**  
Prepare branch sequences offline with a suitable model. Preserve branch identity between growth stages and limit fine geometry at projector distance.

**Try** [Understory](Studies.md#understory)  
**Related looks** Mycelium · Christmas  
**Source** [Autoregressive Generation of Static and Growing Trees](https://arxiv.org/abs/2502.04762) · Hanxiao Wang et al. · 2025  
*botany · tree · branches · generative · seasonal*

[Back to contents](#contents)

---

<a id="coarse-cell-decoding"></a>

## Self-growing surface textures

A neural cellular automaton evolves a coarse field while a local decoder reconstructs fine appearance from cell states and sample coordinates.

**Artist experiment**  
Grow a field of pale lichen from a few brush marks, briefly erase a path through it and watch the gaps heal.

**Implementation**  
Train the update rule and decoder together offline. Benchmark inference on the target Mac and filter texture detail below the projected pixel size.

**Try** [Understory](Studies.md#understory)  
**Related looks** Mycelium · Living Light  
**Source** [Neural Cellular Automata: From Cells to Pixels](https://cells2pixels.github.io/) · Ehsan Pajouheshgar et al. · 2026  
*neural · texture · growth · regeneration · pattern*

[Back to contents](#contents)

---

<a id="neural-particle-growth"></a>

## Self-organizing particle colonies

Particles share a learned rule that updates both position and internal state from changing local neighborhoods.

**Artist experiment**  
Let drifting flecks assemble into tiny rosettes around the painting, break apart and reform with slightly different petals.

**Implementation**  
Train offline and port neighborhood evaluation to a supported GPU backend. Bound local density to limit frame time in crowded regions.

**Try** [Lantern Drift](Studies.md#lantern-drift)  
**Related looks** Atelier · Phosphor  
**Source** [Neural Particle Automata: Learning Self-Organizing Particle Dynamics](https://cgv.kaist.ac.kr/research/neural_particle_automata/) · Hyunsoo Kim et al. · 2026  
*neural · particles · growth · swarm · regeneration*

[Back to contents](#contents)

---

<a id="latent-pigment-mixing"></a>

## Pigment-aware color mixing

RGB colors are represented as pigment mixtures plus residual color so digital blends can approximate the optical behavior of physical paint.

**Artist experiment**  
Pull a yellow glaze through a blue wash and let a narrow seam of living green gather between them.

**Implementation**  
Use a calibrated pigment basis or licensed implementation. Check the resulting gamut on the actual wall and projector.

**Try** [Lake Stain](Studies.md#lake-stain)  
**Related looks** Watercolor · Living Oil · Marbling  
**Build guide** [Watercolor that carries the image](Experiments.md#pigment)  
**Source** [Practical Pigment Mixing for Digital Painting](https://dcgi.fel.cvut.cz/publications/2021/sochorova-tog-pigments/) · Šárka Sochorová and Ondřej Jamriška · 2021  
*paint · pigment · mixing · watercolor · oil · palette*

[Back to contents](#contents)

---

<a id="watercolor-glazes"></a>

## Layered watercolor glazes

The method simulates water movement independently for translucent washes and models how their stacked pigments absorb and scatter light.

**Artist experiment**  
Leave a thin blush of dried pigment behind each retreating wash while the next color travels around the original brush marks.

**Implementation**  
Track wetness and settled pigment separately. Limit the number of live washes and bake older layers into the dry ground.

**Try** [Lake Stain](Studies.md#lake-stain)  
**Related looks** Watercolor · Coral Current · Undulate  
**Build guide** [Watercolor that carries the image](Experiments.md#pigment)  
**Source** [Computer-Generated Watercolor](https://grail.cs.washington.edu/projects/watercolor/) · Cassidy Curtis et al. · 1997  
*paint · watercolor · pigment · wet · paper · wash*

[Back to contents](#contents)

---

<a id="stroke-surfaces"></a>

## Coherent strokes across video

Treating video frames as slices through a volume allows painted region boundaries to evolve coherently over time.

**Artist experiment**  
Carry each palette-knife mark around a turning current and let its edge soften as the underlying color changes.

**Implementation**  
Preprocess clips into tracked regions and keep stroke identities stable. A live approximation needs a bounded history and a reset at scene cuts.

**Try** [Cold Wax](Studies.md#cold-wax)  
**Related looks** Living Oil · Brushflow  
**Source** [Stroke Surfaces: Temporally Coherent Artistic Animations from Video](https://collomosse.com/pubs/Collomosse-TVCG-2005.pdf) · John P. Collomosse, David Rowntree and Peter M. Hall · 2005  
*brush · temporal · oil · ink · video · painting*

[Back to contents](#contents)

---

<a id="spectral-wave-noise"></a>

## Procedural wave noise

A sum of precomputed wave profiles in varied directions efficiently approximates a chosen spectrum in multiple dimensions.

**Artist experiment**  
Let a broad grain of light travel through carved stone while a finer countercurrent shimmers only on the exposed ridges.

**Implementation**  
Build a small profile table and sample several stable directions. Limit high frequencies to prevent flicker as the projected image changes scale.

**Try** [Mineral Bloom](Studies.md#mineral-bloom)  
**Related looks** Shimmer · Silk · Undulate  
**Source** [Multi-Dimensional Procedural Wave Noise](https://pascalguehl.github.io/siggraph2025-wave-noise/) · Pascal Guehl et al. · 2025  
*noise · grain · waves · directional · texture*

[Back to contents](#contents)

---

<a id="periodic-yarn-patches"></a>

## Periodic yarn patches

Periodic boundary conditions let a small patch of interacting yarns represent a larger knitted or woven cloth pattern.

**Artist experiment**  
Weave two colors across the drawing, tighten the threads at its corners and let each crossing catch a passing light.

**Implementation**  
Prepare a seamless periodic patch for each weave, then vary tension slowly over the larger cloth. Filter individual fibers at a distance.

**Try** [Linen Observatory](Studies.md#linen)  
**Related looks** Mesh · Selvedge · Silk  
**Source** [Interactive Design of Periodic Yarn-Level Cloth Patterns](https://graphics.stanford.edu/projects/yarnsim/) · Jonathan Leaf et al. · 2018  
*textile · weave · knit · threads · fiber · cloth*

[Back to contents](#contents)

---

<a id="weighted-voronoi-dots"></a>

## Tonal stippling

Iteratively moving dots toward the darkness-weighted centers of their Voronoi cells makes point density reproduce image tones.

**Artist experiment**  
Reveal the painting in a constellation of copper dots that gather in shadows and leave tiny pools of open light.

**Implementation**  
Cache the initial distribution, preserve dot identities and limit travel per frame. Use a minimum spacing suited to projector resolution.

**Try** [Pollen Atlas](Studies.md#pollen)  
**Related looks** Phosphor · Silt  
**Source** [Weighted Voronoi Stippling](https://adriansecord.com/stippling) · Adrian Secord · 2002  
*dots · stipple · particles · voronoi · density*

[Back to contents](#contents)

---

<a id="modal-letterforms"></a>

## Kinetic letterforms

A finite-element model derives natural bending modes from a glyph outline, allowing a small number of smooth motion controls to animate the letter.

**Artist experiment**  
Give each letter a gentle pulse that travels from the stem to the tip, keeping its inner spaces legible.

**Implementation**  
Prepare a mesh and basis per glyph. Limit mode amplitudes to prevent strokes crossing and keep the mapped silhouette fixed where necessary.

**Try** [Gilt Edge](Studies.md#gilt-edge)  
**Related looks** Line Trace · Folds  
**Source** [Strike a Chord! Modal Kinetic Typography](https://strikeachordkt.github.io/strikeachord/) · Maham Tanveer, Jiyeon Han, Nanxuan Zhao and Hao Zhang · 2026  
*typography · vector · glyph · vibration · lettering · motion*

[Back to contents](#contents)

---

<a id="motion-fitted-svg"></a>

## Motion fitting for editable SVG

LiveSVG first generates a target video, then fits the original SVG paths to that movement using differentiable rendering.

**Artist experiment**  
Let the interior lines of a painted flower unfurl as if in a breeze while its outer silhouette stays registered to the wall.

**Implementation**  
Generate and fit motion offline with authorized assets. Lock boundary anchors, check path crossings and cache editable control-point curves for playback.

**Try** [Gilt Edge](Studies.md#gilt-edge)  
**Related looks** Lumen Vector · Line Trace  
**Source** [LiveSVG: Zero-Shot SVG Animation via Video Generation](https://matanlevy.com/LiveSVG/) · Matan Levy et al. · 2026  
*svg · vector · animation · paths · motion · fitting*

[Back to contents](#contents)

---

<a id="interlocking-tile-warp"></a>

## Interlocking tile deformation

A periodic displacement field moves the edges and interiors of interlocking shapes together while preserving the symmetry of the tiling.

**Artist experiment**  
Let a wall of little folded birds stretch into silver leaves as a single point travels along the painted horizon.

**Implementation**  
Construct an interlocking tile and its symmetry transforms first. Animate a shared deformation and check extreme poses for thin folds.

**Try** [Bias Weave](Studies.md#bias-weave)  
**Related looks** Mesh · Folds  
**Build guide** [Paper with a hidden lamp](Experiments.md#folds)  
**Source** [Escher Tile Deformation via Closed-Form Solution](https://cranehechen.com/proj_escher_tile.html) · Crane He Chen and Vladimir G. Kim · 2025  
*tessellation · symmetry · tiles · warp · pattern*

[Back to contents](#contents)

---

<a id="wang-tile-fields"></a>

## Nonperiodic tile fields

Choosing tiles whose shared edges have matching labels lets a small set of prepared textures cover a large area without a fixed repeat.

**Artist experiment**  
Fill the water with strands of foam that join across tile boundaries, leaving patches of still water between the eddies.

**Implementation**  
Prepare compatible borders for every allowed connection, hold the tile selection fixed over time and match flow speeds along seams.

**Try** [Sky Mantle](Studies.md#sky-mantle)  
**Related looks** Horizon · Tidal  
**Source** [Wang Tiles for Image and Texture Generation](https://graphics.uni-konstanz.de/publikationen/Cohen2003WangTilesImage/index.html) · M. Cohen, J. Shade, S. Hiller and O. Deussen · 2003  
*wang · tiling · texture · stochastic · seamless*

[Back to contents](#contents)

---

<a id="artistic-halftone"></a>

## Illustrated halftones

Interpolating between hand-designed dot outlines at selected tones gives each halftone mark its own shape as the image darkens.

**Artist experiment**  
Let crescent-shaped ink marks thicken into a midnight garden, then shrink to pinpricks as a pool of light passes over them.

**Implementation**  
Match contour samples between tone levels, measure ink coverage and filter cells near the projector pixel size to avoid moiré.

**Try** [Placer](Studies.md#placer)  
**Related looks** Silt · Plain  
**Source** [Artistic Screening](https://perso.liris.cnrs.fr/victor.ostromoukhov/publications/pdf/SIGGRAPH95_ArtisticScreening.pdf) · Victor Ostromoukhov and Roger D. Hersch · 1995  
*printmaking · halftone · screening · stippling · tone*

[Back to contents](#contents)

---

<a id="tonal-hatch-maps"></a>

## Coherent engraved shading

Organizing nested stroke textures across brightness levels and resolutions keeps hatch marks consistent as a shaded surface moves.

**Artist experiment**  
Draw the relief in dry sepia lines and bring out a second direction of crosshatching only in the deepest moving shadows.

**Implementation**  
Precompute aligned tone maps at several resolutions. Anchor their coordinates to the surface and blend across lighting levels.

**Try** [Gilt Edge](Studies.md#gilt-edge)  
**Related looks** Line Trace · Vellum  
**Source** [Real-Time Hatching](https://hhoppe.com/proj/hatching/) · Emil Praun, Hugues Hoppe, Matthew Webb and Adam Finkelstein · 2001  
*hatching · engraving · ink · lighting · linework*

[Back to contents](#contents)

---

<a id="layered-line-inbetweens"></a>

## Layered line animation

Estimating stroke correspondence and layer order from two drawings makes it possible to interpolate lines even while parts pass behind other objects.

**Artist experiment**  
Slide a ribbon of ink behind a painted stem and let its tip emerge on the other side without breaking the stroke.

**Implementation**  
Match the two drawings offline and review the order at crossings. Store curve control points and clip them against foreground masks at playback.

**Try** [Gilt Edge](Studies.md#gilt-edge)  
**Related looks** Line Trace · Filaments  
**Source** [LayerInbetween: Occlusion-Aware Stroke Correspondence and Inbetweening with Automatic Layering](https://mo-haoran.com/LayerInbetween/) · Haoran Mo, Zhongyue Guan, Yixin Hu and Zeyu Wang · 2026  
*linework · animation · occlusion · strokes · keyframes*

[Back to contents](#contents)

---

<a id="shrink-stitch-fields"></a>

## Sculptural embroidery

Optimizing stitch directions and a flat layout together turns thread contraction into controlled curvature on an embroidered sheet.

**Artist experiment**  
Draw a field of fine satin stitches across the painting and slowly gather the cloth into raised petals by shortening selected threads.

**Implementation**  
For a visual approximation, bake a series of cloth poses with fixed outer anchors and interpolate the stitched mesh with seam checks.

**Try** [Linen Observatory](Studies.md#linen)  
**Related looks** Selvedge · Silk · Suture  
**Source** [Fabricating 3D Shapes by Shrinking-Thread Embroidery](https://segaviv.github.io/papers/shrink_thread/) · Annika Oehri, Aviv Segall, Amir Vaxman and Olga Sorkine-Hornung · 2026  
*embroidery · fabric · textile · stitches · relief*

[Back to contents](#contents)

---

<a id="pictorial-letterforms"></a>

## Pictorial letterforms

A visual language model guides changes to individual letter outlines so the shapes can suggest a word’s meaning while keeping it readable.

**Artist experiment**  
Let the final letter of a short dedication unfold into the shape of a fern, then quietly settle back into the line.

**Implementation**  
Prepare paired outlines offline from a permitted typeface. Match contour order, preserve interior holes and check readability at wall distance.

**Try** [Paper Moons](Studies.md#paper-moons)  
**Related looks** Folia · Line Trace  
**Source** [Word-As-Image for Semantic Typography](https://wordasimage.github.io/Word-As-Image-Page/) · Shir Iluz et al. · 2023  
*typography · lettering · glyphs · outline · illustration*

[Back to contents](#contents)

---

<a id="prompted-vector-glyphs"></a>

## Prompted vector lettering

VecGlypher predicts editable SVG paths for a requested character from a style description or sample glyphs.

**Artist experiment**  
Give a guest’s initials the long tapered strokes of the painting, then trace their silhouettes with light before the letters dissolve.

**Implementation**  
Run a compatible model during design, validate closed paths and spacing, and cache the approved glyphs before projection.

**Try** [Gilt Edge](Studies.md#gilt-edge)  
**Related looks** Lumen Vector · Line Trace  
**Source** [VecGlypher: Unified Vector Glyph Generation with Language Models](https://arxiv.org/abs/2602.21461) · Xiaoke Huang et al. · 2026  
*typography · font · svg · lettering · glyphs*

[Back to contents](#contents)

---

<a id="example-ornament-brush"></a>

## Ornamental path brush

A library of examples guides the synthesis of decorative structures along an artist’s rough path, with local edits for refinement.

**Artist experiment**  
Grow an ornate border along one chosen contour, turning each wide curve into a spray of leaves and each tight bend into a bud.

**Implementation**  
Prepare a small set of original motifs. Fit their spacing to curvature and clip or prune overlaps before animating their reveal.

**Try** [Gilt Edge](Studies.md#gilt-edge)  
**Related looks** Folia · Line Trace  
**Source** [DecoBrush: Drawing Structured Decorative Patterns by Example](https://research.adobe.com/publication/decobrush-drawing-structured-decorative-patterns-by-example/) · Jingwan Lu et al. · 2014  
*ornament · brush · pattern · flourishes · drawing*

[Back to contents](#contents)

---

<a id="progressive-ink-illusion"></a>

## Two readings of one drawing

Jointly optimizing the first strokes and the completed drawing lets a sketch change meaning through the addition of lines alone.

**Artist experiment**  
Draw a crescent moon, hold it for a breath, then add just enough ink to reveal the moon as the folded wing of a sleeping bird.

**Implementation**  
Design or optimize both readings together offline. Preserve the first paths exactly during playback and test each pause at projection scale.

**Try** [Gilt Edge](Studies.md#gilt-edge)  
**Related looks** Line Trace · Atelier  
**Source** [Stroke of Surprise: Progressive Semantic Illusions in Vector Sketching](https://stroke-of-surprise.github.io/index.html) · Huai-Hsun Cheng, Siang-Ling Zhang and Yu-Lun Liu · 2026  
*illustration · illusion · vector · reveal · sketch*

[Back to contents](#contents)

---
