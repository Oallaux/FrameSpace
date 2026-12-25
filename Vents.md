# Smoke from the model

**Framespace Studio 3.11**　/　Deep volume　·　Model vents

Find a part of the work that should stay quiet. On a portrait it might be the space above the brow. On a landscape it might be the water below a ridge. Start at that boundary and watch the first second after **Restart simulation**. The first wisps tell you where the air enters. The larger folds that follow show where the current carries it.

## Three compositions

| Model vents | In the painting | In Studio | Watch for |
| --- | --- | --- | --- |
| **Base** | An object with a visible foot or projecting lower edge | Set Vent width near .26. Try Lift .72, Swirl .54 and Density .92. | Isolated curls climb from the low points of the form. A gap opens between neighboring streams before they merge. |
| **Contours** | A figure, arch or curved relief against open space | Start with Vent width .17 and Density .64. Light from one side and bring Backlight up gently. | A thin line of smoke peels away at a near edge. Its illuminated side turns as the emerging plume rolls. |
| **Both** | Several overlapping forms at different distances | Set Vent width .38. Keep Density near .72. Reduce Lift to let a second fold approach the first. | A broad low billow moves behind a finer plume. Watch where a nearer surface hides part of the flow. |

Open **Ask → Sculpted smoke** for the contour treatment. **Ask → Light shafts** starts at the base. In either case, confirm the alignment of the 3D model with the painting. In the field controls, choose **Deep** and enable **Model collision**. A depth map alone can supply visible edges, with less information about the space behind them.

To preserve long stretches of clear painting, narrow **Vent width** before reducing **Density**. Width changes which air cells receive material. Density changes how much smoke accumulates there. Adjust **Painting light** after choosing the shape of the source so that the darkest painted passage still reads at projection brightness.

## Where the air enters

1. The camera looks along the depth axis of the registered work. The emitter checks abrupt changes in front depth and broader changes in slope. The outer edge of the projection mask is excluded. Consistent, full-width planes are suppressed to keep a stage floor from becoming a long nozzle.
2. **Base** favors downward-facing breaks in the image. If the bottom of a form is cropped out and no such break remains, the solver uses the lowest visible portion of its contours. **Contours** includes the other directions. These are geometric choices. The system has no semantic knowledge of a face, a building or a mountain.
3. Every chosen site contributes to a narrow and a wider 3D footprint. The footprint ends at the first solid cell or the visible depth of the artwork, whichever comes first. Overlapping sites use the stronger weight and a shared rate limit keeps noisy reliefs from producing excessive material.
4. Smoke and clouds take their emission from the resulting air cells. Particle mist samples the same locations. Once emitted, the material moves under the velocity field. A surface farther back can affect the motion even when the camera cannot see the contact.

## Check the source

Restart twice with the same variation. Switch from **Base** to **Contours** between runs. The first visible wisps should change position. Increasing the light alone should leave their origin unchanged. A full-frame plane, an almost flat depth map or a model clipped to the outer edge can leave no usable vent sites. In that case, check the alignment and visible depth range before increasing smoke density.

**For implementers**　The private source includes `Source/VentTests.mjs`. It checks off-center forms at three aspect ratios, curved relief, a cropped body, a blank plate, a flat backdrop and a tilted stage. It also checks a multi-part OBJ at three fluid resolutions with and without the solid voxel grid. Assertions inspect the source cells before advection.
