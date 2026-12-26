# Glass & geometry

**32 studies**　 /　 **28 original shader tools**　 /　 [Studio 3.12](../README.md)　 /　 [Editable recipes](index.json)　 /　 [ISF](ISF/)　 /　 [GLSL](GLSL/)

![Thirty-two renders organized by glass, geometry, print and pigment](plane-studies.jpg)

The rows run left to right. The first explores how light moves over a surface. The second studies shape, weight and rhythm. The third changes the printing process. The last lets colors flow, fold and settle. Studio rendered each image against a neutral circular aperture. The real canvas comes from your painting.

| Start with | Try asking | Read |
| --- | --- | --- |
| A clear lens and a rainbow edge | “Keep my painting visible through a few round glass lenses. Separate the colors as the lenses meet.” | [Glass, film and caustics](Optics.md) |
| A mobile with a strong silhouette | “Balance a black ring and a vermilion circle on ivory paper. Add a single ribbed pane in front.” | [Geometry and print](Graphics.md) |
| A luminous or painted field | “Let northern lights drift behind irregular pieces of stained glass.” | [Color and matter](Pigment.md) |
| A small change to an existing image | “Set dispersion to 40%. Keep the shapes and palette.” | [How to stay on the same design](Continuity.md) |
| An implementation or new technique | “Which texture should bend the color, and which supplies the light?” | [Inputs, controls and research](Adapters.md) |

## From words to a live image

Start in **Ask → Library → 2D**. Search for a word like *ribbed*, *spirograph* or *watercolour*. Preview a study by name or describe an original. **Invent** requests a fresh structure. Leave it off to refine a preview.

1. **Identify the subject.** What must remain visible? Keep the registered artwork in the picture branch when the brief says “through glass over my painting.” When it says “geometric shapes,” begin with the composition of weights, spaces and edges.
2. **Identify the process.** Separate the thing that moves from the surface that changes it. A graphic behind a lens requires two independent inputs. A thin film needs one height. Print misregistration takes one colored image.
3. **Retrieve examples.** Studio ranks compatible signed programs by matches to the requested source, field, height, finish and filter. A matching operator contributes 12 points. A matching tag adds 3. Variation rotates ties. The planner receives up to three examples with steps, colors, speed and visual rationale. A named study loads its exact recipe.
4. **Compose.** Borrow relationships, then vary the unconstrained choices. Give an arch a different surface, introduce space between repetitions or let the lighting lag behind the motion. Keep one legible subject. Compare recently used structures before proposing another. A palette change alone does not count as a new design.
5. **Check and render.** Every input must point backward. Every pass must reach the output. A fresh glass study must have the requested subject upstream of the refracted picture and a separate height. A wrong connection can trigger a repair. For a recognized new 2D request, Studio can fall back to a local composition and identify that choice in its reply.
6. **Revise.** A question preserves the preview. Small changes can run directly on the stored settings. For a broader revision the planner gets the previous steps, connections, settings and palette. A proposed replacement can be rejected while the last successful preview stays available.

### A simple acceptance test

> Geometric shapes.  
> Add a layer of fluted glass with 84% dispersion.  
> Make the ribs wider.  
> What colors are in this look?  
> Set dispersion to 40%.

The first subject stays visible throughout. The second instruction places the previous result at input A of `spectrum` and the ridges at B. Only `flutes.scale` changes on the third instruction. The question leaves the design untouched. Only `spectrum.amount` changes on the final edit. Apply once you like the result. Save a second version for comparison.

## What Studio reads

Studio ships the reviewed shaders and a signed copy of [the catalog](../catalog-v1.json). **Check for updates** retrieves signed data from the library branch. A new shader implementation requires an app build. Studio does not download arbitrary code or scrape a site during a show. A study with unsupported controls is unavailable on older builds. Reference files in this directory let developers inspect and adapt the techniques outside Studio. See [the inventory](../instruments.json) for all 98 Foundry operators.

[The 2D index](index.json) pairs familiar words with operator names, required input counts, defaults and source paths. Each recipe has a numbered graph, four colors, a variation and speed. Tile coordinates start at zero. Steps start at one, with zero for an unused port. The studio catalog carries the same programs as compact numeric controls. Validate every graph against the installed inventory before considering it for retrieval.

## Study plates


### A　Glass

| Plate | Ask by name | Watch for |
| --- | --- | --- |
| A1 | **Opal Current** | Rounded lenses separate a moving pool of light into bands of spectral color. Watch a bright rim cross a dark hollow. |
| A2 | **Reeded Sun** | Upright flutes shear a field of warm color. Long ribbons pass behind the ribs. |
| A3 | **Petrol Pools** | An oil film rolls over dark rounded pools. Follow the hue as it leaves the brightest edge. |
| A4 | **Lapidary** | A cut crystal breaks the night sky into small windows, each catching a different color. |
| A5 | **Mother of Pearl** | A fine interference color travels along broad folds of nacre. |
| A6 | **Spectral Slit** | A single slit of light breaks into colored caustics on a black ground. |
| A7 | **Mercury Bend** | Soft white studio lights move over polished dark metal. |
| A8 | **Blue Vitreous** | A prismatic window faces a moving bank of fine blue linework. |

### B　Geometry

| Plate | Ask by name | Watch for |
| --- | --- | --- |
| B1 | **Counterweight** | A circle and a triangle balance on a moving axis. Accents of ochre punctuate the quiet. |
| B2 | **Portico** | Modernist tiles of ochre, lacquer red and indigo. Discs climb through nested arches. |
| B3 | **Impossible Steps** | Folding steps open onto colored wells. Follow a single edge from one cube to the next. |
| B4 | **Switchback** | An unbroken painted braid changes course as curved sections of tile turn. |
| B5 | **Rose Window** | A turning glass medallion with warm lancets and a narrow band of cool light. |
| B6 | **Creased Light** | A key moves across folded planes of peach and cobalt. |
| B7 | **Pool Tiles** | A dark checkerboard drapes itself over a slow swell. |
| B8 | **Paper Parade** | Drifting crescents and pieces of colored paper cross at different speeds. |

### C　Print

| Plate | Ask by name | Watch for |
| --- | --- | --- |
| C1 | **Latitude Lines** | Two screens of fine linework pull apart into wavering bands. |
| C2 | **Treasury** | Two families of fine loops turn against one another in a copper and jade engraving. |
| C3 | **Dot Matrix** | A moving newsprint screen breaks patches of color into overlapping dots. |
| C4 | **Two Impressions** | A two-ink print slips out of register along the edges of the moving shapes. |
| C5 | **Channel Drift** | A tiled broadcast slides out of sync. A thin fringe of color follows the torn edges. |
| C6 | **Marquetry** | Soft light moves between irregular panes of leaded glass. The underlying silk twists slowly. |
| C7 | **Frequency Weave** | A curved grating meets a swirling second field. Their intersections open into dark pockets. |
| C8 | **Glasshouse Print** | Glassy ridges run across a flat architectural grid. Colored arches stay visible behind the refraction. |

### D　Pigment

| Plate | Ask by name | Watch for |
| --- | --- | --- |
| D1 | **Polar Curtains** | Fine vertical rays collect into broad green curtains above a dark horizon. |
| D2 | **Floating Agate** | Narrow mineral veins twist through a colored bath. |
| D3 | **Corolla** | Warm petals expand from an eccentric heart. A narrow rim picks up the light between layers. |
| D4 | **Interwoven** | Satin bands overlap in deep violet and coral. Their hems catch the light. |
| D5 | **Strata** | An archipelago of cut paper catches the side light. Fine shadows separate the layers. |
| D6 | **Orchid Paper** | An iris of pigment spreads across rag paper. Look for dry edges within the wash. |
| D7 | **Celadon Skin** | A narrow contour divides layers of translucent sea green. The light changes as the sheets fold. |
| D8 | **Liquid Shantung** | A broad brushed ribbon of liquid copper moves through the darkness. |
