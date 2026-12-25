# Directing smoke with light

**Framespace Studio 3.11**　/　Ask · Foundry · 3D field

Pick one edge of the painting that must stay visible. Find a second edge where smoke can collect. The contrast between those two places gives a cloud scale, even when the camera never moves.

## Sculpted smoke

> Invent pale ivory smoke rising from the contours of the 3D model in my painting. Use curl noise and warm side light from the left. Keep the painting visible.

Begin at **Ask → Sculpted smoke**. Check the draft for **3D model**. A depth image gives a simpler surface. On a mapped piece, confirm the model and its alignment before judging the contact.

Follow one illuminated curl until it leaves the ridge. A second wisp should be able to cross in front of the first. If the contour looks continuous all the way around, try a narrower vent or lower density before changing the wind.

| Follow-up in Ask | What to look for |
| --- | --- |
| Set vent width to 24%. | A thinner starting edge. The plume can still spread as it rises. |
| Use both the base and contours of my model. | A lower source and a second source along the changing depth. |
| Set light direction to 68 degrees. | The key comes from the opposite side. Watch the shadow while the flow keeps its direction. |
| Set wall slip to 38% and fine structure to 65%. | More drag along the solid and tighter small curls. |
| Set density to .72 and painting light to 90%. | A longer interval when the paint shows through the thinning column. |

## Light shafts

> Invent cool blue volumetric clouds spilling from the base of my 3D model. Send light shafts from the right through the billows. Set shaft strength to 62% and erosion to 43%.

Start with **Ask → Light shafts**. Look for a dark interval between two lighter paths through the air. Choose a grazing angle where a protruding shape interrupts the key. If the painting becomes uniformly pale, turn the shafts down first. Try **Set erosion to 68%** to bring out moving detail along the thin edge. Try **Turn the light shafts off** to isolate the smoke.

## Build the right connection

| Artist’s direction | What the engine should build |
| --- | --- |
| From the contours, the foot, or both | Connect `vents` directly to the gas emission input. Model vents 1 selects contours, 0 selects the base and 2 combines them. |
| Around the model | Connect `scene` to the second input of `barrier`, connect the force to its first input, then feed that barrier into the gas velocity input. Keep Model collision on. |
| From the drawing, around the model | Use `lines` as the emitter and keep the registered scene as the barrier. The drawing and the obstacle have separate jobs. |
| Roll in curls, turn in a vortex, or blow across the frame | Choose `curl`, `vortex`, or `wind` for the velocity source. Set the key light independently. |
| A stream of heated smoke, a bank of clouds, or smoke from particles | Use `volume`, `cloud`, or `mist` respectively. For flame use `flame`. For a pulse of expanding burning gas use `pyro`. |
| Light the current composition differently | Keep the same source, obstacle, velocity graph, palette and speed. Change the requested light controls. |

For the first example the graph starts with **vents**, **curl**, **scene**. The fourth step joins curl and scene in a barrier. The fifth step draws the volume using vents and that barrier. A small bloom is optional. A box is useful when the artist asks for a box.

## Read the field controls

Start with **Deep** volume lighting and **Balanced** detail. Keep one light angle while comparing density and erosion. Erosion changes fine optical structure carried by the flow. It does not eat away the imported object. Anisotropy ranges from −.5 to .8. Positive values favor forward scattering and are easiest to see with backlight. A lower or negative value favors the front. The light angle is in degrees. Zero is above the painting, positive angles move right.

Use **Standard** lighting and **Classic** transport to revisit older work. Deep lighting uses high fidelity transport. The model stays fixed. Fine openings smaller than the simulation grid may close, and the painted surface hides smoke behind it. Check the actual output on the installation Mac before increasing detail.
