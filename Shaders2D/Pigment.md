# Color and matter

Think about where the pigment collects. A bright seam between dark tiles reads differently from a soft line bleeding into paper. Choose one moving field, then decide whether its edges should stay intact, spread or fracture.

| Field | Image construction | Direction to try |
| --- | --- | --- |
| [aurora2](GLSL/aurora2.frag) | Thin luminous rays gather into taller curtains. | Give the lowest stop a deep blue cast. Keep a band of sky empty. Turn the field slightly and let the brighter lines emerge gradually. |
| [marbling](GLSL/marbling.frag) | Threads of color fold into broader mineral bands. | Pair midnight indigo with cream and a small amount of rust. Start with scale 1.27 and amount 0.63. Turn the whole bath 25°. |
| [blossom2](GLSL/blossom2.frag) | Translucent petals collect around an off-center heart. | Try one warm coral against a dark plum. Let overlapping edges do the drawing. Keep the center legible at a distance. |
| [ribbon2](GLSL/ribbon2.frag) | A set of broad bands bends and crosses itself. | Put an acid pink edge against a violet ground. Reduce speed until one crossing can be followed by eye. |

## Four things to do with a picture

Each filter accepts one moving image at A. You can also supply the registered painting. Preview the unfiltered subject first. Reduce the filter amount whenever the subject gets lost.

| Finish | First setting | Quality check |
| --- | --- | --- |
| [print2](GLSL/print2.frag) | Scale 1.54, amount .92, angle −20° | Two inks separate along the edges. A dark overlap should still form a third color. |
| [mosaic2](GLSL/mosaic2.frag) | Scale 1.1, amount .51, angle −8° | Keep enough pieces across a shape to recognize its silhouette. A broad highlight should travel across multiple panes. |
| [signal2](GLSL/signal2.frag) | Scale 1.38, amount .84 | Place a strong vertical line behind the interference. It should bend and reconnect. Reduce amount to quiet the channel separation. |
| [wash2](GLSL/wash2.frag) | Scale 1.23, amount .95 | The outer edge should concentrate pigment while the interior stays pale. Preserve detail near the silhouette. |

## Three commissions

**Light held in glass.** Start from `aurora2`. Connect it to `mosaic2`. Put more motion in the light than in the seams. Give the darkest glass a slight blue cast so it separates from the gaps. The movement should be perceptible several panes away before it reaches a bright edge.

**A flower printed on rice paper.** Use `blossom2`, then `wash2`. Stop there for the first preview. Compare the wet version to the clear petal. If the face of the flower disappears, blend the unfiltered original back using `cross`. Leave space around the bloom.

**A luminous map.** Start from `stratum`, make a separate `film` branch from it and mix the two with `cross`. The result should retain its original contours. Turn down the film amount before reducing contrast across the whole image.

These are procedural fields and image filters. The marbled bath has no pressure solver. For physically transported dye, hand the source to an installed simulation and keep its lighting separate. Check shimmer, banding and the darkest visible value on the actual wall.
