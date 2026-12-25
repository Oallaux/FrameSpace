# Framespace · Three populations in one sculpture

Start with one gesture you could recognise in silhouette. Let the second group show its depth. Reserve the third for an accent with a different rhythm. A slow sheet, a flock crossing its folds and a few bright grains can describe a whole room.

The [Notch particle overview](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/) distinguishes operations shared by a system from controls attached to one emitter. The [Particle Root](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/particle-root/) also calls out timing and repeatability. Framespace uses those ideas with three independently simulated populations and a single camera, key light, shadow map and depth buffer.

## Compose a scene

Use one graph. Feed `seeds` into A of `sculpture` and `current3` into B. Those input letters identify graph sockets. The populations live **inside** that sculpture. Keep previous work in population A when adding a second subject.

| Artist direction | Set | Check |
| --- | --- | --- |
| “Keep the red ribbons. Send silver birds across them.” | Preserve the existing controls, inks, variation and timing. Set B to Twin jets, Flocking, Lances, Polished metal and Porcelain palette. | Pause. The nearest lance crosses in front of one fold and disappears behind another. |
| “Make just the pearls slower.” | Lower Speed on the group with Pearls. Leave the master rate alone. | The pearl trajectories slow while both other groups keep time. |
| “Use the actual model.” | Choose Model as source to start on the registered front surface. Choose Model contact to deflect moving particles. For both behaviours set both controls. | Check the registration against the painting, especially around overhangs. Missing model data is an error for Model emission. |
| “Add a thin glint where they hit.” | Acknowledge the need for a contact event. | Independent groups cannot trigger births on one another. Avoid describing unrelated glints as contact sparks. |
| “Remove the birds.” | Set the matching secondary Count to zero. Preserve the other group's letter. | The remaining group keeps its motion, palette and orientation. |

### Control map

| Scope | Controls |
| --- | --- |
| Primary A | Existing `form…` settings, `formSpeed` and the composition's four inks |
| Secondary B or C | Prefix `groupB` or `groupC` followed by `Count`, `Seed`, `Force`, `Profile`, `Surface`, `Shade`, `Weight`, `Collide`, `Width`, `Length`, `Twist`, `Curl`, `Scale`, `Spread`, `Hold`, `Speed` or `Palette` |
| Shared | Stage, key angle, shadow strength, artwork and master clock. The graph's source and field scales multiply local scatter and frequency. Gravity and bounce are common to groups using sphere physics. |

**Count** is the number of moving heads. A supports 1–8,192. B and C support 0–8,192 each and start off. Zero releases their simulation and rendering resources. **Speed** ranges from 0 to 2. Zero holds the warmed frame and keeps the subject visible. **Palette** uses 0 Studio colors, 1 Porcelain, 2 Copper, 3 Jade, 4 Ultramarine, 5 Garnet, 6 Pollen or 7 Graphite. Choose Painting under Color follows to take body colour from the artwork.

Each group has a stable variation offset. Changing a group's population, source, scatter, geometry or contact rebuilds its paths. Editing its palette or speed preserves them. A shared variation edit restarts every group. Shadows and occlusion can change a visible pixel even when the subject behind it has stayed still.

**Contact has a scope.** Model contact tests the registered camera depth. Sphere physics generates positions in free space and solves collisions among bodies in that group, replacing the chosen source. Two groups can cross and cast shadows on one another. They have separate neighbour lists, so their members can pass through one another. Use one sphere group for mutual impacts. Tubes and ribbons sweep stored positions. The [Trail Emitter](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/emitters/trail-emitter/) and [Particle Event](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/particle-event/) describe separate mechanisms for producing secondary particles.

## Three starting scores

The following are recipes for new work. Start with the listed counts. Increase only one group at a time after checking the intended display.

### Double eclipse

Night stage · key −42° · inks `#070816` `#751326` `#ED3946` `#FFBD8A`

| Group | Source and motion | Geometry and light | Speed |
| --- | --- | --- | ---: |
| A | Figure eight · Spline orbit | 68 satin ribbons, twist 1.47, reach 1.33, colour by trail age | .65 |
| B | Ring · Vortex | 510 jade pearls, polished metal, width .52 | .31 |
| C | Twin jets · Flocking | 170 ivory lances, nacre, width .46, colour by speed | 1.35 |

The red loop owns the silhouette. The green ring turns slowly enough to measure the crossing. If the birds resemble static, increase their reach before increasing their number.

### The fault in the foil

Studio stage · key 54° · inks `#533627` `#643213` `#DE983C` `#FFE0A1`

| Group | Source and motion | Geometry and light | Speed |
| --- | --- | --- | ---: |
| A | Wave sheet · Spring · scatter .12 | 1,200 polished tiles, width 1.11, colour by distance | .45 |
| B | Clusters · Angular | 94 graphite tubes, satin, width .66, reach 1.24 | .89 |
| C | Rosette · Shockwave | 310 porcelain crystals, width .51, colour by speed | .39 |

Watch the key slide across the pleats. One dark elbow should cast a shadow across several tiles. Reduce tube width if the crease disappears.

### A reef at low water

Painting stage · registered mesh required · key −58° · choose inks from the artwork's coolest shadows and warmest edges

| Group | Source and motion | Geometry and light | Speed |
| --- | --- | --- | ---: |
| A | Model · Spring · Model contact · return .92 | 840 nacre crystals, width .81, colour by painting | .27 |
| B | Drawing · Curl field · Model contact · curl .68 | 92 copper ribbons, satin, width .48, reach 1.22 | .67 |
| C | Luminance · Shockwave · Model contact | 420 pale pearls, porcelain, width .38 | .40 |

Keep the foreground legible. Compare the ridges against the underlying model and the ribbons against the drawing. If no vector drawing is present, identify the painting-edge fallback. The registered sources sample the central 80% of each image dimension.

## Review the motion

Freeze B and let A turn. Scrub through a crossing. Lower the key angle and check that highlights move together, including where one group shades another. Toggle C off, compare A's paths at the same time and seed, then restore C. Check frame timing with all groups visible. A trail uses up to 52 stored position frames per head. A pearl, facet or lance uses three, making those profiles useful for finer accents.
