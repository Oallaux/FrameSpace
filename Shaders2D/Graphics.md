# Geometry, rhythm and printed light

Choose the shape you would want left on the wall if the motion paused. For one unmistakable silhouette, try the black ring and red disc in **polygons**. For a pattern that can carry across a wide wall, try the continuous curves in **truchet**. For a piece that rewards looking up close, try a **guilloche** engraving.

Each of these twelve fields creates a complete image from the four palette colors. You can use its brightness as a mask or as a surface for another material. The shape of the scene and the finish of the surface can change independently.

## A mobile behind a ribbed window

> Float a scarlet disc, a black ring and a mustard triangle on ivory paper. Put a fluted glass pane in front. Let the forms move very slowly.

Use the four stops in order. Try `#121824` for the darkest ink, `#D73525` for vermilion, `#ECB43E` for mustard and `#F7EBDC` for warm paper. Set the overall speed near one third. An angle is measured in degrees. A and B refer to earlier steps, with zero for an unused input.

| Step | Tool | A | B | Scale | Amount | Rate | Angle |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |
| 1 | `polygons` | 0 | 0 | 1 | 0.67 | 0.87 | −7 |
| 2 | `flutes` | 0 | 0 | 1.22 | 0.54 | 0.31 | 0 |
| 3 | `spectrum` | 1 | 2 | 1 | 0.46 | 0.58 | −22 |
| 4 | `bloom` | 3 | 0 | 1 | 0.04 | 0 | 0 |

Follow the rim of the black ring. It should expand and contract where it crosses the glass ribs. To compare versions, freeze step 1 by setting its rate to zero. Let the light keep moving.

> Keep this composition and palette. Give the glass a stronger rainbow.

Raise the amount on `spectrum` to 0.8. Hold the glass ribs, shapes, speed, variation and all other controls steady. A light edit should leave the mobile in place. For a new composition using the same glass, replace only step 1 with `arches` and bring its angle to zero.

## Twelve starting points

Ask for a study by name to see an example. Try **Show me Counterweight** or **Show me Rose Window**. These starting values assume simulation scale 1. Larger scale makes each shape larger on the wall. A rate of zero holds that layer still. Every field below takes zero inputs. To see a field on its own in a two-step composition, connect its output to A of `bloom` with amount 0.04.

| Study and field | Visual direction | Scale | Amount | Rate | What amount changes |
| --- | --- | ---: | ---: | ---: | --- |
| **Counterweight** · `polygons` | A suspended mobile. Leave clear paper around the counterweights. | 1 | 0.67 | 0.87 | Size of the weights |
| **Portico** · `arches` | Quarter turns, nested portals and small rising suns on a tiled wall. | 1.18 | 0.78 | 0.81 | Thickness of the arches |
| **Impossible Steps** · `isometric` | Color the upper planes like lit stone. Watch the smaller wells open inside them. | 1.25 | 0.81 | 0.64 | Opening of the wells |
| **Switchback** · `truchet` | Curved tracks with a fine inlay. Follow one band across a tile boundary. | 1 | 0.75 | 0.58 | Width of the paths |
| **Rose Window** · `mandala` | A rose window with pointed panes, a central star and a separate orbit of roundels. | 1 | 0.72 | 0.72 | Spokes in pairs from 8 to 16 |
| **Latitude Lines** · `moire` | Two warped screens. Hold a broad beat still enough to read the finer lines inside. | 1 | 0.71 | 0.72 | Frequency of the fine lines |
| **Treasury** · `guilloche` | An engraved medallion. Counterturning line families exchange places at the edge. | 0.98 | 0.69 | 0.63 | Number of engraved curves |
| **Creased Light** · `facets2` | A triangular sheet changing its folds under a passing key light. | 1.27 | 0.83 | 0.78 | Steepness of the folds |
| **Dot Matrix** · `halftone` | Three angled dot screens over a moving tonal image. Look for the mixed inks at overlaps. | 1 | 0.66 | 0.86 | Ink coverage |
| **Strata** · `stratum` | Hand-cut paper contours around an island. A short shadow separates neighboring layers. | 1 | 0.87 | 0.75 | Number of layers |
| **Pool Tiles** · `checkers` | A two-tone floor flowing into the distance like a drape. | 1.14 | 0.92 | 0.75 | Strength of the drape |
| **Paper Parade** · `confetti2` | A moving collage of broad crescents, blunt strips, discs and four-lobed petals. | 1 | 0.75 | 0.88 | Size of the pieces |

## Use the geometry to edit the artwork

Compare **Portico**, **Channel Drift** and **Glasshouse Print**. Each starts from the same kind of arch. The first keeps its edges clean. The second pulls an analog signal sideways. The third sends the forms through glass ribs. An edit to the finish can keep its underlying field in place.

| Brief | Construction | Keep steady on the next edit |
| --- | --- | --- |
| Let the painting show through curved tracks | Use `paint` in A of `mask` and `truchet` in B. Make the tracks bright on a dark field. | The scale and angle of the tracks |
| Etch the mobile in two inks | Feed `polygons` into `print2`. Let the overprint show at the rim of the red weight. | The variation and shape rate |
| Light the drawing with a rose window | Feed `mandala` into A of `mask`, `lines` into B, then `screen` the result over `paint`. | The line registration and spoke count |
| Give the folded plane an iridescent finish | Feed `facets2` to `film`. Start with a low material amount so the triangle faces remain distinct. | The fold steepness and key motion |
| Let the contour lines hold a moving landscape | Put `light` in A of `mask` and `stratum` in B. Use high contrast across the four colors. | The underlayer and number of steps |

For a dark engraving, try midnight `#070F21`, verdigris `#2CABAF`, copper `#D98E53` and pale gold `#FFF0C7`. For paper cuts, try pine `#0D2424`, peacock `#116876`, jade `#63B696` and linen `#F6E7BD`.

## Check the projection

Fine lines and dots have a practical limit. The shaders soften or average small features as they approach a screen pixel. A second resize on the output can still create flicker. Check **moire**, **guilloche** and **halftone** at the actual projection size. Increase scale if lines disappear, or reduce amount on the first two to widen the spacing. Keep bloom low enough to see the dark interval between marks.

The rings, shadows and folds here are analytic 2D drawings. A painted cube can guide color or distortion. A request for solid collision needs a separate 3D solver. **Halftone** generates its own moving original. To print an existing image, connect that image to **print2** instead.
