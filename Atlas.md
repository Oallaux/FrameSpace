# Particle sculpture

**Framespace Studio 3.12**　/　[Edition 9 · 2D](Shaders2D/)　/　[Edition 8](Air.md)　/　[Edition 7](Wakes.md)　/　[Edition 6](Water.md)　/　[Edition 5](GPU.md)　/　[Edition 4](Physics.md)　/　[Where particles begin](Emitters.md)　·　[How forces act](Forces.md)　·　[How motion becomes visible](Rendering.md)

For a flat graphic, glass lens or print, start in the [2D directory](Shaders2D/). The [operator list](instruments.json) covers all 98 Foundry tools.

Try **Show me Kaolin** in Ask. Watch the shadow on the floor, then follow a single pale strand as it crosses another. Now try **Show me Switchyard**. Both draw the same kind of solid tube. The first folds like a skein of soft clay. The second leaves corners in the air.

![Sixteen Framespace renders. Read each row from left to right, starting with Kaolin in the top left.](particle-studies.jpg)

*Each plate is an actual Studio render. The circular aperture isolates the simulation for comparison. The painting, its depth and its projection mask remain local to each installation.*

| Plate | Ask by name | Population | Source · Motion | What to look for |
| --- | --- | --- | --- | --- |
| A1 | **Kaolin** | 760 tubes | Clusters · Curl field | Bends share a current. The shadow separates raised strands from the ground. |
| A2 | **Bias Cut** | 100 ribbons | Ring · Vortex | The eye stays open as a blade rolls from edge to face. |
| A3 | **Pale Observatory** | 1,930 pearls | Shell · Spring | The spring travels through the shell. Darker knots follow crowding. |
| A4 | **Split Mineral** | 830 crystals | Figure eight · Spline orbit | At the crossing, one arch passes in front of the other. |
| B1 | **Brass Tide** | 1,530 tiles | Wave sheet · Spring | A crease travels between plates. Let the reflected band cross the valley. |
| B2 | **Vein Atlas** | 2,180 connections | Twin jets · Curl field | The network tears across the broadest gaps. Tune reach before adding more points. |
| B3 | **Kestrel** | 935 lances | Twin jets · Flocking | One bank draws the nearest lances into the next. A few strays mark the turn. |
| B4 | **Fault Plane** | 1,950 facets | Shell · Shockwave | Small triangles separate along the moving front. Leave gaps in the skin. |
| C1 | **Switchyard** | 391 tubes | Wave sheet · Angular | Trace a single corner through a turn. The light should follow the bend. |
| C2 | **Silk Anemone** | 178 ribbons | Rosette · Shockwave | Separate the short bright hems from darker, older folds. |
| C3 | **Indigo Swarm** | 3,420 pearls | Clusters · Flocking | One flock thickens as the other stretches into a filament. |
| C4 | **Afterimage** | 310 tubes | Figure eight · Spline orbit | Pause at the central crossing. Check which sweep casts a shadow. |
| D1 | **Sun Dial** | 1,840 lances | Rosette · Shockwave | Watch for a change of spacing as the pulse travels out through the tips. |
| D2 | **Nacre Coil** | 1,123 tiles | Shell · Vortex | The narrow colored rim should travel as a face turns. |
| D3 | **Ash Garden** | 126 ribbons | Twin jets · Curl field | The two streams gather into broad, dark folds before they separate. |
| D4 | **Lodestone** | 1,150 crystals | Ring · Vortex | The orbit holds a dark opening. Individual shards should still read on the edge. |

## Build from a sentence

1. **Keep the nouns.** Record the moving subject, count and its material. On a revision inherit the last draft’s subjects, collision partners and numbers. A thousand particles each carrying a tail still has a thousand heads.
2. **Find the source.** “From the drawing” means emit along its strokes. “From the brightest paint” asks for a light-weighted distribution. “Over the painting” may mean a backdrop. “Around the model” calls for contact. Choose these independently.
3. **Choose the motion.** A flock follows its neighbours. A vortex preserves a central opening. A wave reaches different points at different times. An angular current reveals a sequence of corners. Curl should fold adjacent paths into a shared gesture.
4. **Pick the visible structure.** Try three possibilities before settling on one. For a flock, individual lances reveal steering, a filament network exposes separation and local facets make a membrane tear. Decide which of the three best shows the verb.
5. **Give light a reason to change.** Use a single raking light to separate overlaps. Reserve a small part of the value range for glints. A material can flash as its normal turns even when pigment remains fixed. Color by speed only when velocity should change the pigment.
6. **Leave breathing room.** Compose a large silhouette, a smaller internal rhythm and a still region. Slow the overall passage until two changes can be followed at once. Avoid resetting the entire scene to introduce a new event.
7. **Check the claim.** Freeze a crossing and check the depth order. Watch an impulse propagate. Disable the obstacle and check the space it occupied. Verify the head count and material in the draft. If a named solver is missing, describe the approximation. Keep the model, seed and camera fixed while diagnosing a failure.

## Translate a brief into working controls

A sculpture uses two independent sources. Step 1 is `seeds`, step 2 is `current3`. Step 3 is `sculpture` with input A = 1 and B = 2. Start each at scale and rate 1. The last step draws actual geometry into camera and light depth buffers. Sweeps use a rolling buffer of 52 XYZ samples. Menus use zero-based indices. [instruments.json](instruments.json) lists all 70 Foundry operations, their input counts and 121 spatial controls.

| Brief | Set first | Refine | Reject the preview if |
| --- | --- | --- | --- |
| A shoal that flashes when it banks | Twin jets 7 · Flocking 3 · Lances 6 · Metal 1 | 900–1,600 heads, Speed 1, long narrow highlights | The school rotates as a single rigid piece. |
| A porcelain fold in a curl field | Clusters 0 · Curl 0 · Tubes 0 · Porcelain 0 | 480–800 heads, width 1.16, reach 1.45, frequency 1.33, key −38° | Dots or screen streaks replace the rounded cross-section. |
| Folded leaf beaten by a passing wind | Wave sheet 3 · Spring 5 · Tiles 4 · Metal 1 | 1,500 plates, strong return, small scatter. Let the trough stay dark. | All the highlights fire at once. |
| Crack open a thin shell | Shell 2 · Shockwave 2 · Facets 7 | 1,800 sites. Raise reach to bridge nearby gaps. | A solid sphere hides all the local breaks. |
| Follow the relief | Model 6 · Contact 1 · Painting 2 | Strong return to the visible surface. Check the camera alignment. | The painted peaks move under a fixed grid of points. |
| Keep bouncing beads, add solid tails | Contact 2 · Tubes 0 · original population | Preserve the spherical heads. Let the contact solver place them and the current steer them. | The population drops, the objects lose contact or the background changes unexpectedly. |

### Use the right simulation

- For bare colliding spheres, use `swarm` with `sphereCount` between 1 and 8,192 on Classic or up to 32,768 on [GPU](Swarm.md). An unspecified request for thousands starts at 3,072. Sphere contact is a physical approximation for round heads. Crystal and tile faces have no triangle-level mutual collisions.
- For smoke rising around the model, route `vents` to the first input of `volume`, and `barrier(curl,scene)` to the second. Use `mist` for particles that deposit smoke. A box belongs in the obstacle socket only when someone asks for one.
- For a model source, check the mesh first. A source samples the visible skin. Model contact 1 uses front depth. The sphere solver uses a registered approximation. [Deep gas](Geometry.md) uses voxelized triangles when available. Enclosed cavities are solid. With no usable model, say what fallback is present.
- For another direction, preserve the explicit brief. Change at least two free decisions, such as source and geometry. Test whether a thumbnail still looks different in grayscale. Keep the seed when refining a single quality.

## How Ask uses the library

The [signed catalog](catalog-v1.json) contains 54 earlier studies, 16 sculpture studies and 16 [physics studies](Physics.md). Studio checks which studies the current device can use, ranks the examples for the brief and offers the planner up to four sculpture examples or up to three physics examples. It also retrieves up to four notes from a reviewed local index. The connected planner gets the supported controls and the current draft. It has one repair attempt after validation fails. Local recipes work without a connection. A preview still needs an artist’s eye.

## Reference map

The [Notch particle page](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/) informed these 71 original notes. The guides link the relevant techniques to visual tests. Some reference cards have no illustrative example. Use the method description there. [particle-guide.json](particle-guide.json) carries the search terms, principle, art direction and implementation guidance.

**Direct** means the specific Framespace behavior in that row is available. **Approximation** identifies a narrower technique. **Research** marks a missing capability. No row implies a full implementation of another product.

### Affectors

| Reference | Studio 3.11 | Build or explain |
| --- | --- | --- |
| Angled Motion Affector | Direct | formForce 4. Follow angular headings with tubes and leave space at each elbow. |
| Curl Noise Fluid Affector | Direct | formForce 0. Start from clusters for coherent turns. For smoke put curl at the fluid wind input. |
| Custom Shader Affector | Research | Only installed operators run. Use their numeric settings. State that custom shader execution is unavailable. |
| Depth Image Collision Affector | Approximation | formCollide 1 uses registered front depth. No live depth sensor or rear surface tracking. |
| Explode Affector | Approximation | formForce 2 sends a radial front. This wave returns to the rest distribution after the impulse. |
| Field Affector | Approximation | Feed curl or vortex to a fluid. Sculpture cannot import an arbitrary measured velocity grid. |
| Flocking Affector | Direct | formForce 3. Steer with local neighbours. Use formShade 1 to make the turn travel across the flock. |
| Fluid FLIP Affector | Direct | Use liquid3 with liquidOptics 2, computeMode 1 and fieldQuality 1 for Tidal FLIP/PIC surf. Use liquidBodies 1 rigid, 2 soft or 3 mixed for 1–8 moving shells. The fixed model front forms the bed. Set liquidTension and liquidSheet for connected water, liquidFroth for whitewater and liquidSpray for airborne drops. Exact counts require Cinematic. |
| Fluid MPM Affector | Research | No material point solver or plastic yield model. Spring restoration only suggests elasticity. |
| Fluid SPH Affector | Approximation | Use liquid3 with liquidOptics 1 for a position-based liquid with density constraints, cohesion and XSPH viscosity. Force-based SPH is unavailable. |
| Force Affector | Approximation | Use sphereGravity on swarm or wind on a volume. Sculpture has no free vector force slot. |
| Image Affector | Approximation | Use formSeed 9 and formHold for a return toward bright areas. No animated image force map. |
| Kill Box Affector | Research | No arbitrary region that deletes particles. A matte changes visibility only. |
| Mesh Attractor | Approximation | Use formSeed 6, formHold near 0.85. Attract to sampled points on the visible skin. |
| Mesh Collision Affector | Approximation | Use bodyMode 1 on rigid, mixed or elastic shells, liquid3 for a free surface, or swarm for rigid grains. Set sceneContact 1. Contact samples a registered distance field with up to two intervals per ray. No continuous triangle sweep. |
| Mesh Distance Field Affector | Approximation | The swarm samples distances to the registered volume. No general distance-field output port. |
| Particle-Particle Collision Affector | Direct | Use swarm for round bodies. formCollide 2 adds a sphere solver to moving heads. Keep the population. |
| Points Affector | Approximation | High formHold returns to sampled anchors. No custom target point file. |
| Primitive Affector | Approximation | Use formSeed 1 or 2 and a restoring spring. It acts on a ring or shell of rest points. |
| Primitive Collision Affector | Direct | Use a sphere or box at barrier B in the fluid path only if that primitive was requested. |
| Procedural Affector | Approximation | Use formForce 0 with formWeight 1. The procedural field is built in. |
| Rigid Body Collision Affector | Approximation | Mesh dynamics supports up to 8 rotating shells with friction, spin and restitution. Use impacts to feed mist or flame. No coupling to an external rigid world. |
| Scale Affector | Approximation | Use formWidth for overall thickness. No per-particle animation curve for size. |
| Shockwave Affector | Direct | Use formForce 2 on a sheet or shell. Use shockwave for the fluid wind input. |
| Spline Attractor | Approximation | Use formForce 6 for a fixed crossing path. There is no arbitrary spline import. |
| Spring Affector | Direct | Use formForce 5. A travelling driver displaces a damped spring from its rest site. |
| Turbulence Affector | Approximation | Change formCurl and formScale for coherent gusts at a chosen size. |
| Velocity Affector | Approximation | Wind supplies a fluid direction. Sculpture has no constant-velocity override. |
| Vortex Affector | Direct | Use formForce 1. Preserve the eye and separate at least two turns in depth. |
| World Collision Affector | Approximation | Use swarm within the painting boundary and registered obstacle only. |

### Weights

| Reference | Studio 3.11 | Build or explain |
| --- | --- | --- |
| Attribute Weight | Research | No arbitrary attribute can gate any force. A color response does not alter a trajectory. |
| Mesh Attribute Weight | Research | There is no mesh attribute channel for painted force weights. |
| Noise Weight | Direct | formWeight 1 varies the response across the field. Keep enough quiet particles to read the difference. |
| Primitive Weight | Approximation | formWeight 2 varies response radially from the center. No freely positioned primitive. |

### Emitters

| Reference | Studio 3.11 | Build or explain |
| --- | --- | --- |
| Field Emitter | Approximation | Use a fluid source and a direct velocity input. A sampled sculpture has no density-grid importer. |
| Image Emitter | Direct | Use formSeed 9 for luminance. Use formShade 3 to pick up the registered paint. |
| Mesh Emitter | Direct | Use formSeed 6 for the camera-facing OBJ or STL depth. Exclude the background. |
| Particle Cache | Research | Saving a look stores parameters and its seed. It does not save particle history. |
| Primitive Emitter | Direct | Use formSeed 1 for a ring or 2 for a shell. Both are distributions in XYZ. |
| Procedural Emitter | Direct | Use formSeed 8 for a rosette or 3 for a wave sheet. Adjust formSpread. |
| Screen Emitter | Research | No live screen sampling. A registered still image can be used explicitly. |
| Spline Emitter | Approximation | Use formSeed 4 for a fixed figure eight or 5 to sample the artwork lines. |
| Trail Emitter | Approximation | Use wake after a body group to seed a medium. Swept surfaces do not spawn new children. |
| Video Feature Emitter | Research | There is no tracked feature emitter from live video. |
| Volume Emitter | Approximation | Use formSeed 0 for filled clusters. Arbitrary volume sampling needs another tool. |

### System

| Reference | Studio 3.11 | Build or explain |
| --- | --- | --- |
| Particle Bounding Box | Approximation | The simulation supplies automatic bounds. No editable or exported bounding box. |
| Particle Event | Direct | Connect impacts or wake from bodies directly to the first input of a fluid. |
| Particle Root | Direct | Use seeds and current3 for one sculpture with up to three independent populations. Share depth, shadows, variation and a clock. Scale speed separately in A, B and C. |

### Rendering

| Reference | Studio 3.11 | Build or explain |
| --- | --- | --- |
| Dot Matrix Renderer | Approximation | Use pearls on a wave sheet for dots arranged in depth. No fixed display matrix sampler. |
| Geometry Connection Renderer | Direct | Use formProfile 7. Local triplets form small facets. Long spans break. |
| Gradient 2D Renderer | Research | There is no particle-specific 2D gradient renderer. A palette can grade an existing image. |
| Line Connection Renderer | Direct | Use formProfile 5. Connections span short neighbourhoods. Reduce reach to open gaps. |
| Line Renderer | Approximation | Use formProfile 6 for solid strokes directed along velocity or streaks on tracers for light marks. |
| Particles To Point Geometry | Research | Instance locations stay inside the renderer. No point geometry export. |
| Point Renderer | Approximation | Use small pearls for individual points with depth or tracers for a luminous field. |
| Render Particles To Surfaces | Research | No persistent paint-to-UV render target. Surface emission has a different purpose. |
| Soft Ball Renderer | Approximation | Use pearls for a firm contour or mist for a soft density. No spherical impostor falloff control. |
| Trail Renderer | Direct | Use formProfile 0 for round sweeps or 1 for ribbons. Use formLength and formWidth independently. |
| Volume Renderer | Direct | Use volume for smoke, mist for particle deposits. Set fieldVolume 1 and fieldSolver 1. For a registered model feed vents to A and barrier(curl,scene) to B with sceneContact 1. |

### Shading

| Reference | Studio 3.11 | Build or explain |
| --- | --- | --- |
| Attribute Shading | Direct | Use formShade 1 for speed. Attribute choices are a closed menu. |
| Density Shading | Direct | Use formShade 5 for neighbour density with contact 0 or 1. Use a contrasting pigment range. |
| Displace To Shape | Approximation | Set a source shape, then raise formHold and use formForce 5. No arbitrary target morph. |
| Distance Shading | Direct | Use formShade 2 for distance to the center of the stage. Keep the radial contrast legible. |
| Image Displacement | Approximation | Use registered relief to position anchors. It is a static surface, with no animated texture displacement. |
| Image Shading | Direct | Use formShade 3 for registered painting color. Set the ground independently. |
| Keyed Colour | Approximation | Use four palette stops. There is no user-defined sequence of keyed events. |
| Life Colour Shading | Approximation | Use formShade 4 along a tube or ribbon. This measures path age, not lifetime of individual bodies. |
| Lighting | Direct | Set formLight and formShadow. Inspect the lit edge, crossing shadow and grounding separately. |
| Noise Shading | Approximation | Use a noise weight with speed shading for a correlated variation. No independent noise color input. |
| Volume Shadow Shading | Direct | In Deep, set fieldShadow for extinction along the key, fieldShafts for illuminated air and fieldAnisotropy for directional scattering. Compare a dense fold and a thin wisp. |
| Voxel Cone Shading | Research | No voxel cone tracing. Studio shadow maps estimate direct light occlusion only. |
