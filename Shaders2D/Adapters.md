# From a shader study to a Studio tool

## Use a single pass

Each [ISF file](ISF/) has a JSON header, image declarations and named controls. Choose a source with zero image inputs, a one-image treatment, or a two-image refraction pass. Start with [polygons](ISF/polygons.fs) and [flutes](ISF/flutes.fs) as independent generators. Send polygons to `inputImage` and flutes to `surfaceImage` on [spectrum](ISF/spectrum.fs). Set the spectrum amount to .84. Use larger flutes when the window becomes too busy.

Each [GLSL ES 3.00 fragment](GLSL/) can run on a full-screen triangle in WebGL 2. Bind `RENDERSIZE` as a two-component pixel size, `TIME` in seconds and parameters from [index.json](index.json). Set all defaults before drawing. Use linear sampling, clamp to edge and bottom-left texture coordinates. The adapter flips into painting space internally. Output is opaque. The host is responsible for display conversion, any projection mask and final exposure. The original Studio composite may also apply the full graph, grain and bloom.

| Uniform | Unit | Use |
| --- | --- | --- |
| fsScale | .25–4 | Enlarge a pattern, change optical thickness or widen a filter footprint. |
| fsAmount | 0–1 | Control the named pass. Spectrum uses it for color separation, flutes for the height of each rib. |
| fsRate | −2–2 | Zero freezes a pass. A negative value reverses its internal motion. |
| fsAngle | −180–180° | Rotate the field or turn its light when the pass has a directional light. |
| fsVariation | 0–9999 | Keep the same variation across edits. Change it for a new phase or arrangement. |
| fsHeight | 0–3 where present | Set optical relief. Start at 1. |
| fsShadow, fsMid, fsLight, fsPaper | RGBA | Four palette stops, dark to light. Monochrome height passes may ignore colors. |

Use the [ISF JSON reference](https://docs.isf.video/ref_json.html), [host variables](https://docs.isf.video/ref_variables.html) and [sampling functions](https://docs.isf.video/ref_functions.html) when adapting a pass. Check that the host supports fragment derivatives, high precision, multiple image inputs where required and the supplied metadata. The 28 GLSL exports compiled in WebGL 2 on an M1 Pro. The ISF metadata and matching shader bodies were checked programmatically. A separate ISF host still needs an import and render test.

## Where to research another visual language

| Source | Look for | Bring back to a study |
| --- | --- | --- |
| [ISF Editor](https://editor.isf.video/) | Image inputs, user controls, multipass conventions | Label the subject and surface ports. Make the default immediately legible. |
| [LYGIA](https://github.com/patriciogonzalezvivo/lygia) | Functions for color, filtering, shape and noise | Identify the mathematical technique and review license terms for the proposed use. |
| [The Book of Shaders, shapes](https://thebookofshaders.com/07/) and [patterns](https://thebookofshaders.com/09/) | Distance, repetition and local coordinates | Design a base shape with a recognizable silhouette and one independent scale of detail. |
| [Cellular noise](https://thebookofshaders.com/12/) | Site distance and neighborhood changes | Test mosaic seams and moving reflection boundaries for popping. |
| [Shadertoy](https://www.shadertoy.com/) | Experiments with fields, feedback and lighting | Write down the effect of input changes. Check individual rights before any reuse. |

These links are research sources. The shipped shader files are original FrameSpace passes. A link does not grant redistribution rights. Keep outside source, scripts and prompts out of the signed study catalog.

## Adding a tool

1. State what the artist should see and the failure that would invalidate it. Include a still frame and a motion test.
2. Document image ports, coordinate convention, controls, useful defaults and limitations. Assign the next unused operator ID. Keep old saved programs readable.
3. Add terms an artist might actually say. Separate shape, optical material and motion. Compare “fluted glass” with “a flute of glass,” and “9,000 facets” with “faceted glass.” Check the requested medium first.
4. Author at least one connected example. Test the raw field, a composition and a follow-up edit. Archive the visual comparison using a neutral source.
5. Test the exported passes and the installed renderer. Check aliasing in motion, crop, shadow detail, startup cost and frame pacing on the target machine. Measure with output and the real artwork active before quoting performance.
6. Publish reviewed settings in the signed edition and ship the renderer with the app. Never let a model response choose an arbitrary URL, GLSL string or executable.

## Operator directory

The texture count excludes palette and scalar uniforms.


| Pass | Textures | Intended use |
| --- | --- | --- |
| **lentils** · [ISF](ISF/lentils.fs) · [GLSL](GLSL/lentils.frag) | 0 | Rounded liquid glass lenses. Larger amounts swell and join the moving droplets. Use as the height input to spectrum, film or chrome2. |
| **flutes** · [ISF](ISF/flutes.fs) · [GLSL](GLSL/flutes.frag) | 0 | Parallel lenticular glass ribs with gently bowed axes. Angle turns the pane, scale widens the reeding and amount increases its crown. |
| **bevels** · [ISF](ISF/bevels.fs) · [GLSL](GLSL/bevels.frag) | 0 | Cut crystal with irregular polygonal tables and sloping facets. Amount widens the bevel. Use as the height of stained or cut glass. |
| **satin** · [ISF](ISF/satin.fs) · [GLSL](GLSL/satin.frag) | 0 | Wide flowing silk ribbons and narrower rolled hems. Amount tightens the folds. A height field for iridescent fabric or liquid metal. |
| **spectrum** · [ISF](ISF/spectrum.fs) · [GLSL](GLSL/spectrum.frag) | 2 | Refract image A through height B. Dispersion separates the rainbow bands in prismatic glass. Amount zero gives clear glass, angle turns the light. |
| **film** · [ISF](ISF/film.fs) · [GLSL](GLSL/film.frag) | 1 | Pearlescent thin-film interference on height A. Amount controls iridescent color independently of the shape. Scale changes optical thickness. |
| **spectralight** · [ISF](ISF/spectralight.fs) · [GLSL](GLSL/spectralight.frag) | 1 | Project focused rainbow caustics from height A onto a dark stage. Amount controls light power, scale sets focus and angle turns the slit. |
| **chrome2** · [ISF](ISF/chrome2.fs) · [GLSL](GLSL/chrome2.frag) | 1 | Polished liquid metal on height A. Dark reflected flags and softbox strips travel over the relief. Amount blends from A to mirror chrome. |
| **polygons** · [ISF](ISF/polygons.fs) · [GLSL](GLSL/polygons.frag) | 0 | A floating mobile of circles, triangles, rules and rectangles. Amount sets the size of its weights. |
| **arches** · [ISF](ISF/arches.fs) · [GLSL](GLSL/arches.frag) | 0 | Modernist tiles with nested arches, quarter circles and rising discs. Amount thickens the arches. |
| **isometric** · [ISF](ISF/isometric.fs) · [GLSL](GLSL/isometric.frag) | 0 | An impossible isometric staircase of nested, folding cubes. Amount opens the inner wells. |
| **truchet** · [ISF](ISF/truchet.fs) · [GLSL](GLSL/truchet.frag) | 0 | Interlocking curved paths with striped inlays. Amount sets ribbon width. |
| **mandala** · [ISF](ISF/mandala.fs) · [GLSL](GLSL/mandala.frag) | 0 | A stained glass rose window of turning lancets, roundels and tracery. Amount chooses 8 to 16 spokes in pairs. |
| **moire** · [ISF](ISF/moire.fs) · [GLSL](GLSL/moire.frag) | 0 | Two fine warped line screens form rolling interference bands. Amount sets the screen frequency. |
| **guilloche** · [ISF](ISF/guilloche.fs) · [GLSL](GLSL/guilloche.frag) | 0 | Engraved banknote rosette with two counterturning families of fine curves. Amount sets the line count. |
| **facets2** · [ISF](ISF/facets2.fs) · [GLSL](GLSL/facets2.frag) | 0 | A folded triangular paper plane lit by a moving key. Amount sets the steepness of the facets. |
| **halftone** · [ISF](ISF/halftone.fs) · [GLSL](GLSL/halftone.frag) | 0 | Kinetic offset print with three angled screens of variable dots. Amount sets ink coverage. |
| **stratum** · [ISF](ISF/stratum.fs) · [GLSL](GLSL/stratum.frag) | 0 | Nested topographic paper cuts with bevels and short shadows. Amount sets the number of layers. |
| **checkers** · [ISF](ISF/checkers.fs) · [GLSL](GLSL/checkers.frag) | 0 | A checkerboard draped over rolling folds in perspective. Amount sets the drape. |
| **confetti2** · [ISF](ISF/confetti2.fs) · [GLSL](GLSL/confetti2.frag) | 0 | A cut paper collage of drifting colored crescents, petals and strips. Amount sets the size of the pieces. |
| **aurora2** · [ISF](ISF/aurora2.fs) · [GLSL](GLSL/aurora2.frag) | 0 | Layered luminous curtains in a dark sky. Amount reveals the brighter ray striations. |
| **marbling** · [ISF](ISF/marbling.fs) · [GLSL](GLSL/marbling.frag) | 0 | A bath of suspended colors. Large, coherent agate veins fold over time. Amount tightens the ribbons. |
| **blossom2** · [ISF](ISF/blossom2.fs) · [GLSL](GLSL/blossom2.frag) | 0 | Translucent overlapping petals unfurl around an offset center. Amount controls radial spread. |
| **ribbon2** · [ISF](ISF/ribbon2.fs) · [GLSL](GLSL/ribbon2.frag) | 0 | A loose weave of gradient ribbons with occlusion, highlights and trackable overpasses. Amount controls width. |
| **print2** · [ISF](ISF/print2.fs) · [GLSL](GLSL/print2.frag) | 1 | Misregistered two-ink risograph print of A on paper. Amount widens the offset between plates. |
| **mosaic2** · [ISF](ISF/mosaic2.fs) · [GLSL](GLSL/mosaic2.frag) | 1 | Stained glass from A. Draw a lead seam at each irregular pane boundary and move highlights inside. Amount sets seam width. |
| **signal2** · [ISF](ISF/signal2.fs) · [GLSL](GLSL/signal2.frag) | 1 | Analog video interference on A. Moving bands displace RGB channels in opposite directions. Amount sets amplitude. |
| **wash2** · [ISF](ISF/wash2.fs) · [GLSL](GLSL/wash2.frag) | 1 | Build pale watercolor from A with brush diffusion, a darker drying edge and paper tooth. Amount controls bleed. |
