# Framespace · Weight and give

A soft body meets a sloping face. Its leading edge flattens first. As it rolls, the compressed patch travels with the material and rounds out again. A hard companion keeps its facets and turns sharply off the slope. **That difference should be legible with every glow and wake disabled.**

## Compose a contact study

Choose **Mesh** under Dynamics. Use `rigid`, `elastic` or `mixed` for one group of 1–8 bodies. By default a mixed group starts with a soft shell and alternates. Set **Soft in mixed** above zero to specify how many are soft. Use fewer than the total to retain a rigid companion. For thousands of colliding spheres choose `swarm` and specify the population separately. Classic preserves earlier projects.

| Direction | Geometry and finish | Motion to start with | Inspect |
| --- | --- | --- | --- |
| **Tangerine kiln** | Six elastic, Smooth, Opal. Muted orange ground, warm white key. | Amount .16, Current .35, Flexibility .88, Restitution .70, Friction .22 | Pause a glancing impact. The bright edge must bend locally and recover after separation. |
| **Slate bells** | Four rigid, Faceted, Alloy. Blue slate with a single warm reflection. | Amount .50, Current .60, Restitution .86, Friction .33 | Track one triangle across the rebound. The highlight travels as the body spins. Its edges retain their lengths. |
| **High water** | Eight mixed, Smooth, Porcelain & alloy. Keep the artwork visible. | Amount .72, angle 13°, Current 0, Flexibility .88, Restitution .89, Friction .22 | Follow the descent onto the pyramid shoulders. Both materials should deflect. Only the soft ones should dent. |

Use **Painting** ground and turn on **Model collision** for an artwork study. Confirm the active scene has a registered mesh. A relief supplies one depth surface. A matte alone supplies a silhouette. State that limitation when a model is missing. Swap the model and repeat the same seed. The resting places and contact points should move with the geometry.

**Current** applies a travelling force. Lower it to zero for a gravity study. **Restitution** controls the return speed after an impact. **Friction** exchanges sliding motion for spin. **Flexibility** allows deeper dents and a slower return. Pair `impacts` with a visible response only after the bare contacts read clearly. A wake follows the moving body continuously.

## What moves

The solver samples a signed distance field built from the artwork's registered camera atlas, which can hold two occupied depth intervals per pixel. Body centres begin in open space in front of the artwork. In a shallow pocket the solver can reduce a starting radius to fit.

- The simulation runs at 120 fixed steps per simulated second. Four passes separate touching bodies and test skin vertices against the field. The field gradient provides a local contact normal. The edge and viewing planes bound the space.
- Contact impulses include spin and capped tangential friction. Smooth bodies use 162 vertices and 320 triangles. Faceted bodies use 42 vertices and 80 triangles. Each rigid vertex retains its distance from the centre.
- Elastic vertices can shorten or extend along radial spokes. A compliant distance constraint, neighbour coupling and approximate pressure restore the shape. The renderer uses those same vertices and recalculates their normals.
- Pair contact estimates the nearest support along the line of centres. The shell cannot tear, fold over itself or conserve exact volume. Thin scene features can fall between grid samples. The fluid wake uses a spherical proxy. The active model is stationary.

## Repeat the check

Run `node Source/MeshTests.mjs` from the source root. The test fits the included Pyramids mesh to a circular artwork mask, advances each mode for six seconds and checks actual triangle positions, normals, impacts and the distance to the scene. It also checks frame partitioning, replay, independent model contact and classic playback. A passing run verifies these fixtures. Review tight gaps and fast impacts on the target artwork.

## Reference studies

The Notch [Collision Mesh](https://manual.notch.one/2026.2/en/docs/nodes/physics/rigid-body-collision-mesh/?versionRedirect=0.9.23) and [Soft Ball Renderer](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/rendering/soft-ball-renderer/?versionRedirect=2026.1) show the distinct roles of a stationary obstacle and deformable moving bodies. [Small Steps in Physics Simulation](https://matthias-research.github.io/pages/publications/smallsteps.pdf) and [Detailed Rigid Body Simulation with Extended Position Based Dynamics](https://matthias-research.github.io/pages/publications/PBDBodies.pdf) give background on substeps, constraint compliance and contact. Framespace combines a radial shell with rigid impulses and a sampled scene field.
