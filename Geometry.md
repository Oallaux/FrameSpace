# Smoke moving through a model

**Framespace Studio 3.11**　/　Deep volume lighting

Watch the smoke at a narrow edge. A split should begin where the plume meets the edge. One strand may cross the visible face. A second may disappear behind it and reappear along the shoulder. Leave enough of the painting exposed to judge both paths.

## A simple contact study

1. **Register the model.** Load a stationary OBJ or STL under the painting’s 3D relief settings. The view looks down the positive Z side toward the artwork. Positive Y points to the top. Match the model’s projected bounds to the lit part of the painting.
2. **Use the scene.** Set **Volume lighting** to **Deep**, **Model collision** to **On** and **Detail** to **Balanced**. Use the registered scene for contact. An explicit box, sphere or mask selects a different obstacle.
3. **Find the edge.** Start with **Model vents → Contours**, narrow vents and moderate density. Set the light across the plume so the dark side remains visible. Look for a bright seam where the moving gas thins near the surface.
4. **Check the passage.** Keep the same speed and variation. Switch from Balanced to Fine. A gap that appears only at Fine may be too narrow for the coarser grid. If smoke obscures the entire painting, lower density before changing the geometry.

## What enters the simulation

The Studio service tests the model’s triangles against a **192 × 192 × 96** grid once per mesh version. It chooses the largest projection of each triangle to find candidate cells. A separating-axis test checks the actual triangle against each cell. A side wall that appears as a line from the front still occupies cells in depth.

Studio marks air connected to all six outer faces of this grid. It treats the surface and any enclosed space as solid. Two overlapping closed bodies remain solid where they meet. A wide opening in a shell admits air. Several bodies along the same viewing ray can leave more than one usable pocket of air.

Studio stores the result as a compact occupancy mask. The projector receives this derived mask with the project. The bake does not require the source mesh to be distributed with the player. At setup the renderer fits the mask to the same artwork bounds as the camera and packs it into the active gas grid. The painting matte closes the outer edges.

| Detail | Gas grid for a full square view | Contact to check |
| --- | --- | --- |
| Fast | 76 × 76 × 24 | Large silhouettes and broad passages |
| Balanced | 104 × 104 × 32 | Ridges, clear openings and overlapping forms |
| Fine | 132 × 132 × 42 | Thinner walls and smaller separations |

A rectangular view reduces the shorter grid axis. Very small previews use Fast. The screen can display finer gradients than the pressure grid can resolve.

## Practical limits

- Imported geometry stays fixed. This path represents occupied cells in depth. The preview camera still looks straight at the painting.
- A wall can thicken by a grid cell. A narrow slit may close. A shell with a large leak can admit gas to its interior. Connected air must have a path through adjacent cell faces. Fully enclosed cavities are filled.
- Keep the collision mesh simple. Studio limits the volume bake to 64 MiB, 750,000 triangles and 24 million candidate cells in the chosen projections. Dense stacks of overlapping faces may reach the work limit before the triangle limit. Triangulate concave polygons before exporting.
- When the mask is unavailable, the engine can use the existing depth spans, a relief or the painting matte. These fallbacks have less information about side walls and internal passages.

## How to verify

The private source includes **node Source/VoxelTests.mjs**. It checks intersecting and open boxes, three closed layers with two air gaps, edge-on walls, triangle coverage in multiple orientations, model registration, fallback handling and the local cache. The tests exercise OBJ, ASCII STL and binary STL input.
