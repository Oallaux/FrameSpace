# Glass, interference and metal

A pane of glass has two stories. You see the picture **through it** and the light **on it**. Start by deciding which should carry the composition. Hold the source still for a few seconds. A straight edge should bend as a lens passes over it. A reflected strip can travel across the same lens in a different direction.

## Choose the optical effect

| What the artist asks for | Tool and inputs | A useful first change |
| --- | --- | --- |
| “Glass rainbows over my painting” | `spectrum` with `paint` in A and `lentils` in B | Increase the **material amount** for wider spectral separation. Keep the lens amount fixed. |
| “Light splitting onto a dark floor” | `spectralight` with `satin` in A | Turn the slit with the **material angle**. Raise its amount for more power. |
| “The colors of a soap bubble” | `film` with `lentils` in A | Change the **material scale** to move the interference bands. Amount controls their color intensity. |
| “Pearl silk in a breeze” | `film` with `satin` in A | Slow the **field rate**. Each hem should roll over a wider fold. |
| “A liquid silver mirror” | `chrome2` with `lentils` in A | Lower the **material rate** to keep the lighting steady while the metal moves. |
| “Cut crystal over a line drawing” | `spectrum` with a colored drawing in A and `bevels` in B | Increase the **field scale** until each cut contains several recognizable lines. |
| “A ribbed window with still shapes behind it” | `spectrum` with `polygons` in A and `flutes` in B | Set the shapes' rate to zero and turn the **field angle** to rotate the ribs. |

A **field** encodes a virtual surface as shades from black to white. A **material** turns that surface into an image. In a `spectrum` pass the surface always belongs in B. The image in A supplies the detail you see through it. The three other materials read a single surface in A.

## Build a glass rainbow

> Keep my painting visible. Let several liquid glass lenses meet and separate slowly. Split the light into little rainbows along the curved edges.

Start with these pass settings. Step numbers refer to earlier outputs. Unused inputs are zero. A rate of zero holds one pass still. Angle is in degrees, with positive angles turning clockwise in the painting.

| Step | Pass | A | B | Scale | Amount | Rate | Angle |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |
| 1 | `paint` | 0 | 0 | 1 | 0.676 | 0 | 0 |
| 2 | `lentils` | 0 | 0 | 1.05 | 0.81 | 0.82 | 0 |
| 3 | `spectrum` | 1 | 2 | 1.12 | 0.91 | 0.74 | −31 |
| 4 | `bloom` | 3 | 0 | 1 | 0.075 | 0 | 0 |

Use **Relief** near 1. Start with a dark first palette stop and a pale final stop. The nine color samples in the glass pass produce the rainbow. A four-color gradient is optional for the picture behind the glass.

**Judge it in motion.** Find a line that crosses a droplet. Its two ends should stay registered to the artwork as the middle bends. Look for a glint rolling across the curved edge and a clear patch of undisturbed painting between lenses. If the scene becomes a white wash, reduce bloom and lower the brightness of the image behind the glass. A flat white source leaves little room for a colored highlight.

## Four different surfaces

| Surface | Character of the relief | What the field amount changes |
| --- | --- | --- |
| `lentils` | Unequal curved lenses, smaller satellite beads and soft joins | Swells the droplets and rounds their joins |
| `flutes` | Parallel cylindrical ribs with a shallow bow along their length | Lifts the crown and changes its profile |
| `bevels` | Unequal polygonal panes, steep bevels and tilted center faces | Widens the cut around each face |
| `satin` | Long rolling bands with tighter secondary hems | Tightens the folds around the moving crests |

Use a different surface to answer a different brief. Place `arches` behind `flutes` for an architectural pane, or try `mandala` behind `bevels` for cut glass. For just a line of iridescence along an existing drawing, combine an optical result with `lines` through `mask` and screen it over `paint`. Keep the artwork outside the mask untouched.

## Edit the current look

For a follow-up, start with the saved or previewed graph. Keep its variation, input links, order, palette, underlayer and motion unless the request changes one of them. Apply an edit to the smallest relevant part. These are separate tests for a revision.

| Follow-up | Intended edit | What should stay recognizable |
| --- | --- | --- |
| “More rainbow, same glass” | Raise `spectrum` amount, up to 1. | The same lenses cross the same painted lines. |
| “Clear glass with no rainbow” | Set `spectrum` amount to 0. | The lens still refracts the painting. |
| “Make the bubbles larger” | Increase `lentils` scale. | The reflection angle and color separation stay fixed. |
| “Less iridescent silk” | Reduce `film` amount. | The folds retain their timing and the highlight stays in place. |
| “Chrome instead of pearl” | Replace `film` with `chrome2` on the same input. | The geometry and motion survive the change in finish. |
| “Keep the glass, change the image behind it” | Change the branch feeding `spectrum` A. | B still supplies exactly the same surface. |

If a slider is already at its limit, say so. A request for a stronger rainbow at maximum dispersion is a good moment to offer a darker backing or a change of lighting. The artist should know if either will change.

## What the renderer computes

- **Glass.** Samples of the height gradient define a local normal. Nine ordered samples bend the scene by slightly different amounts and split an illuminated strip. Overlapping color responses recombine the samples. The reflection and rim respond to the same normal.
- **Pearl.** A thin dielectric coating has a varying optical path. Three representative wavelengths give different interference phases. The material amount controls color around a common luminance. A soft reflection sits over this color.
- **Light.** A nine-point height stencil estimates two surface curvatures. A narrowing projected area produces a bright fold. A moving slit fans out the colors, and a finite width keeps the peak bounded.
- **Metal.** A reflected direction samples an analytic lighting setup with a pale ceiling, a low strip and dark flags. Tinted palette stops warm or cool the mirror.

These are real-time image-space approximations. They work on a painting, a generated pattern or a simulation output. They cannot reveal hidden geometry, cast physically traced light into another scene or measure the optical properties of real glass. Check narrow highlights at the final projection resolution. When they shimmer, enlarge the source pattern and keep bloom low.
