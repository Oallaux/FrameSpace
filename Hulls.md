# Floating forms in a breaking wave

**Framespace Studio 3.10**　/　Tidal water　·　Rigid, elastic and mixed shells

Begin with a single pale form in deep blue water. Set **Current** to zero and keep **Drive** at a moderate level. The water should turn the form as the front reaches it. A second push may arrive from another direction when the water returns. Raise **Current** gently to add an independent drift. This control acts parallel to the painting. The rising and falling motion still comes from gravity, contact and the water.

## Three tests for a new look

| Question | Hold steady | Change one control |
| --- | --- | --- |
| Can I read the displaced water? | Two rigid forms, moderate foam, strong contrast between water and shell | Increase **Body size** from .74 to 1.18. Watch the dry shoulder, the divided crest and the narrow trail behind it. |
| Does the water carry the forms? | Keep **Current** at 0. Restart with the same variation and cover the bed with enough water for the form to float. | Change **Body density** from .4 to 1.25. A lighter shell responds more to the same impulse. A heavy one can settle on the bed. |
| Can I see local compression? | Mixed bodies, one soft and one rigid, **Flexibility** .86 | Compare Smooth with Faceted. Watch the moving highlight on the soft side as a load compresses it, then follow its recovery. |

For a mapped piece, use an aligned model and enable **Model collision**. When it is disabled, the forms can still reach the sloping studio bed. The imported relief stays fixed. The moving solids are the one to eight forms in **Floating bodies**.

## What moves

- The overhead camera sees the tank along its vertical axis. The mesh solver uses painting coordinates. One rigid rotation and one uniform scale convert positions, velocities, normals and angular impulses between those frames, preserving the aspect of a wide or tall piece.
- The shell solver advances twice for each 1/60 second fluid tick. Every form has a rotating core. A smooth shell has 320 triangles and a faceted one has 80. Each soft vertex can shorten or lengthen its distance from the core. Neighboring vertices and a volume correction spread compression through the skin.
- The water solver uses the moving triangles. It returns the load on six directional regions of each shell, plus an angular impulse. The next shell step applies those loads to translation, spin and the elastic skin. The adapter receives seven four-component values per body regardless of water particle count.
- The bed is a signed distance volume built from the visible relief. Before the first tick, Studio chooses starting positions with room around them. A tight matte or shallow gap can reduce the fitted size of individual bodies. Changing the body size, topology, count or variation can change the initial arrangement.

## Limits

Contact between shells uses extreme vertices along the line between their centers. Bed contact tests vertices against a sampled distance field. Skin constraints, grid spacing and the six directional regions limit precision. A sharp crease, thin obstacle or fast impact can show local overlap. Faceted forms approximate a flattened geodesic hull. Elastic forms can dent and recover, but cannot tear or split. The simulation is intended for visual composition.

For diagnostics run **node Source/HullTests.mjs** from the private source root. The test checks gravity, impulse and torque direction, density response, fixed-step replay, bed height, outward normals, rigid shape retention, elastic response and matte clearance at three aspect ratios. The on-device water test is needed to evaluate GPU pressure and appearance.
