# Framespace · Where particles begin

A painting can supply a colour, a contour, a physical surface or the air between solids. Decide which role each noun plays before choosing a material. A thousand porcelain grains make an excellent test. Freeze them at birth under a single grazing light. If the intended curve, ridge or hollow is invisible, repair the source before adding turbulence.

This is a design guide to the [Notch 2026.2 particle families](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/). The links open the original method pages. The studies below are creative directions for Framespace. Build with the local inventory and its checked inputs. If a required operation is unavailable, say which piece is missing and describe any approximation in the preview.

## Read the prepositions

| Prompt fragment | Birthplace | Physical test |
| --- | --- | --- |
| “From the ridges” | Thin band on registered depth breaks | Shift the model. Every vent follows the new ridge. |
| “Around the sculpture” | Open air upstream of the solid | Flow divides at the nose, curls behind it and rejoins downstream. |
| “Inside the painting” | Free space within the artwork perimeter | Heads remain inside the outer matte. Solid regions repel them. Some paths disappear behind the model. |
| “Fill the sculpture” | Inside a closed volume | A cut through the middle reveals a populated core. |
| “Follow these strokes” | Length along the supplied curves | Long strokes receive more births. Gaps stay clean. |
| “Where they collide” | A measured contact point at the moment of impact | No contact means no secondary burst. |

## Start a sculpture

Connect `seeds` to input A of `sculpture` and `current3` to B. Set `formCount` by the number of moving heads, never by counting the vertices of a trail. Use `variation` to repeat the arrangement while refining it. Use `formSpread` from 0 to 1 to open a cluster or soften a distribution. The following settings are starting points.

| `formSeed` | Birth pattern | Scatter | First pass |
| --- | --- | ---: | --- |
| 0 · Clusters | 10–20 dense lobes | .32 | Let a shared curl fold neighbouring cords around pockets of air. |
| 1 · Ring | Tilted torus | .55 | Pull one shoulder into a hook. Keep the hole legible. |
| 2 · Shell | Even spherical skin | .14 | Catch a shockwave on the illuminated rim as the surface opens. |
| 3 · Wave sheet | Pleated grid | .18 | Twist narrow satin tiles as the folds pass the key. |
| 4 · Figure eight | Overpass with two depths | .28 | Draw the front loop in relief against its shaded return. |
| 5 · Drawing | Registered vector strokes, or image edges when vectors are absent | .22 | Let the line lift off the page. Identify which source was used. |
| 6 · Model | Registered visible mesh surface | .55 | Coat the facets with short crystal growths and preserve the original profile. |
| 7 · Twin jets | Two narrowing, bending streams | .72 | Turn the tips outwards so two fans frame a dark central cleft. |
| 8 · Rosette | Golden-angle florets | .16 | Open the bowl slowly from its centre to its scalloped edge. |
| 9 · Luminance | Bright, opaque pigment | .32 | Suspend pearl dust over the highlights and keep unpainted areas empty. |

The registered modes keep the artwork coordinates, sampling the central 80% of its width and height to leave motion room. Check for missing outer details before accepting a composition. A surface source controls where heads start. Enable contact separately when the request calls for a solid obstacle. A request for collisions between large numbers of spheres belongs to the dedicated swarm solver.

## Three studies for the planner

### The lee of the mountain

*Smoke rises off a row of pyramids and divides around the sphere.*

1. Read the active geometry source. In Foundry, connect `vents` to the emission input of `volume`. Combine `curl` and `scene` in that order through `barrier` on the second input. Select **Contours** for `fieldOrigin` and leave **Model collision** on. Identify the registered atlas, depth fallback or silhouette in the result.
2. Start with narrow vents. Let one broad roll lift away before finer eddies appear. Place the key behind and above it. Reduce density until the mountain still has a dark side. Keep one valley quiet.
3. Compare two takes with identical seed, light and timing. Disable the obstacle in the control. A visible difference in the wake demonstrates deflection. A rectangular edge that stays put across both takes points to a domain or mask error.

### The porcelain tide

*Thousands of spheres tumble inside the painting, hitting each other and its forms.*

Use `swarm` for the primary population. Keep `sceneContact` enabled. Honour an explicit count. For “thousands”, try 3,072 with `sphereFinish` set to Porcelain. Begin weightless, then give the group a slight downward bias if the brief asks for settling. Preserve a corridor of open space so approaching pairs can be tracked. Count live bodies separately from the ones visible in a single projection. Check that an approaching pair separates at contact and a crest splits the stream. An eight-body elastic study cannot stand in for this count.

### A knot in the current

*“No, have them flow with curl noise and grow three-dimensional trails.”*

Preserve the previous subject, count, palette and contact requirements. Change the motion and the way paths are drawn. Seed a compact, asymmetric mass if the birthplace was left open. Combine a slow broad curl with a smaller eddy so adjacent paths hold together before parting. Light one side of each rounded strand and taper the oldest samples. Judge the silhouette with bloom off. At a crossing the nearer strand must occlude the farther one. Glowing point wakes alone cannot satisfy a request for solid tubing. If the runtime cannot combine all requirements, name the conflict explicitly.

## Source studies

The [image](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/emitters/image-emitter/img/Particles%20-%20Emitters%20-%20Image%20Emitter.jpg) and [mesh](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/emitters/mesh-emitter/img/Particles%20-%20Emitters%20-%20Mesh%20Emitter.jpg) examples use similarly lit grains. The first preserves a sharp checker pattern. In the second the shadows describe deep creases in a spiked solid. This makes a useful comparison for every new source. Hold the material fixed and ask what the distribution alone communicates.

The field example gathers into a heavy lobed column. The spline example keeps one clean undulation, while the procedural example swells into an irregular sphere. The volume study shows ordered rows within the silhouette. Each of those shapes should survive a change of material. In the event example a grey-to-gold transition supplies a different test. Scrub back to the first colour change and look for the impact that caused it. The screen and video-feature thumbnails show question marks, so use the camera and tracking tests below to evaluate behaviour.

| Reference | Direction to try | Reject the take if… |
| --- | --- | --- |
| [Image Emitter](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/emitters/image-emitter/) | **Lift the gold.** Use colour and alpha on the registered artwork plane. Let the gilding rise in chips while the underdrawing remains still. | Transparent margins acquire flecks or a second transform doubles the offset. |
| [Mesh Emitter](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/emitters/mesh-emitter/) | **Salt on the facets.** Sample triangles in proportion to area for an even coat. For ridges, weight selected edges by length. Release one side first. A depth atlas samples the visible face only. | Dense tessellation creates accidental veins, or the source stays put after swapping assets. |
| [Volume Emitter](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/emitters/volume-emitter/) | **A cut through clay.** For a closed static mesh, keep a regular packing inside its signed distance boundary. Sweep a reveal plane across it. | Only the outer skin is populated or a box appears at the cut. |
| [Procedural Emitter](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/emitters/procedural-emitter/) | **Fuse two pearls.** Sample a narrow band around a changing implicit surface. Let the band widen and dim near the throat as the forms merge. | The join pops or the whole sampling grid lights up. |
| [Primitive Emitter](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/emitters/primitive-emitter/) | **Broken halo.** Choose a tilted annulus, give it a minor radius and open a slow gap in one quadrant. Let the far edge fall into shade. | The hole fills on the first frame or a geometric default displaces a named asset. |
| [Spline Emitter](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/emitters/spline-emitter/) | **Loose stitches.** Sample by arc length. Lift every third stitch along the curve tangent, with a delayed release at each endpoint. | Knots pile up where control points are close or separate strokes acquire a bridge. |
| [Field Emitter](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/emitters/field-emitter/) | **Cold ash.** Select a narrow density band along a rolling plume. Inherit the velocity there and let cooling ash drift free. | The grains slide independently of the curl before release. |
| [Trail Emitter](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/emitters/trail-emitter/) | **Seed heads.** Spawn children at intervals along the live parent’s route. Give them shorter lives and higher drag. Keep IDs separate across respawns. | Increasing speed breaks the wake into accidental dashes or dead particles draw lines to newborns. |
| [Screen Emitter](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/emitters/screen-emitter/) | **After the scan.** Gate births by visible depth under a raking stripe of light. Hide a patch with a foreground object. | Hidden surfaces keep feeding new sparks or the whole image plane emits. |
| [Video Feature Emitter](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/emitters/video-feature-emitter/) | **Brass pins.** Track corners of moving footage. Smooth high-confidence tracks and release lost points into a short coast. Clear tracks on a cut. | The scene cut pulls long wires through the frame. |

## Timing and space

| Reference | How to evaluate it |
| --- | --- |
| [Particle Root](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/particle-root/) | Fix the seed, update order, timestep and warmup before comparing motion. Budget the requested bodies before decorative children. Check frame timing separately from population. |
| [Particle Bounding Box](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/particle-bounding-box/) | Use extents for field allocation. Expand early by the distance a leading particle can travel during tracking latency. Shrink slowly. Draw wire bounds only in diagnostics. The artwork supplies the contact surface. |
| [Particle Event](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/particle-event/) | Fire a small fan along the contact tangent on the first strong impact. Weight size by closing speed. Gate repeat hits until the pair separates. Resting bodies should go quiet. |
| [Particle Cache](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/emitters/particle-cache/) | For an exact repeat, record states keyed by time and particle ID where supported. Seek to a frame from either direction and compare. An initial seed alone cannot guarantee identical playback across devices. |

For another direction, keep every explicit constraint. Change the physical staging first. A burst can detach crest by crest, break from one flank, or pulse through narrow channels. Choose a second composition whose motion reads differently in a grey thumbnail, then set the palette.

