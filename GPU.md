# Matter in motion

**Studio 3.8**　/　Edition 5　/　[Particle paths](Paths.md)　·　[Sphere collisions](Swarm.md)　·　[All controls](instruments.json)

![Eight frames rendered by Studio. The top row follows particles through clay, metal, jade and folded satin. The bottom row follows the surface of four liquids.](accelerated-studies.jpg)

Open **Ask → Library**, search by title and select a study. Look at the motion preview first. The plates above use a neutral, circular canvas with no painting data. These studies give you a way to see each mechanism on its own. Apply & save makes an editable copy.

## Eight starting points

Read the plate from left to right. Each change below isolates one decision so you can see its effect.

| Study | What is running | What to change |
| --- | --- | --- |
| **Bone China** | 1,360 porcelain tubes and 490 fine paths share a clay ground. Long histories collect into ridges. | Lower Return to source on A. Watch the ends leave the dense central knot while B holds its shape. |
| **Saffron Run** | 6,432 flocking lances, 3,900 blue lances in a vortex and 590 beads on a spline. | Freeze C. Look at A banking against the slower, continuous arc of B. If the three merge, reduce the width of A. |
| **Glasshouse** | A shockwave runs through 5,400 crystals. A second population of 3,270 small pearls turns in the gaps. | Lower the speed of the pearls. Rotate the key until the passing wave reads as a break in the reflections. |
| **Damask Fold** | A spring lifts 1,360 satin ribbons. A separate orbit carries 3,100 narrow lances across the folds. | Raise Twist on A while keeping the same speed. Watch the dark side of a ribbon roll through the light. |
| **Citrine** | 12,288 samples surround a moving ring. The amber of the thicker edge gives way to the ground at the opening. | Reduce Transmission, then raise Drive. Check that the opening turns and deforms with the mass. |
| **Tarn** | 16,384 samples form a suspended metallic drop on blue. | Lower Viscosity from .66 to .19. Track the bright arc as the drop changes direction. |
| **Oxide** | Twin currents lift 14,336 samples of vermilion pigment. Gravity brings the fragments down between surges. | Raise Gravity from 1.06 to 1.32. Compare the height of the jets and the gaps between falling drops. |
| **Silversmith** | 18,432 samples and four density passes shape a silver tide. | Set Ground to Painting and Model collision to On. Follow one stationary ridge through a reversal. Check the model alignment if the two edges separate. |

## Give the planner a physical brief

Choose one subject, its source of motion, what it touches and a material. Use a second population to make a difference in time or depth legible. Give a concrete number when the number matters. Keep the surroundings quiet where you need to read a collision.

> Make 16,384 copper spheres collide with each other and the model in my painting. Use the GPU.

Expect **swarm** and subdued bloom. Check the preview for GPU, the sphere count and the 3D model label. At this density look for a moving concentration along a ridge. To see individual highlights, try 3,072 instead. With a missing model, check the indicated relief or outline fallback.

> Invent a suspended drop of liquid silver on a dark studio stage with 12,288 samples. Use the GPU.

Expect **liquid3**, mode Suspended drop, optics Quicksilver, stage Night, with model collision off. Try “Set viscosity to 75%” to change the flow. The same count in a tide produces a different silhouette.

> Group A is 380 ivory porcelain tubes flowing through a curl field. Group B is 2,400 copper lances following a slow vortex. Use a dark stage.

Expect **seeds → current3 → sculpture** with independent speeds and counts. Try “Freeze group B” and watch the tubes continue moving. If a moving form should follow the painting, use Model for the source, Model for contact and Painting for the stage. A stage choice alone only changes the background.

## Compute and limits

**Look → Simulation → Compute** sets the path. Existing work without a Compute setting opens in Classic CPU. New Ask designs for these solvers normally start in Auto. “Switch to GPU” asks to change only the solver. Auto can choose CPU for individual sculpture groups. GPU requires compatible features. Counts above a supported limit should produce a specific correction request.

| System | Classic CPU | GPU | What changes |
| --- | ---: | ---: | --- |
| Liquid | 256–6,144 | 256–32,768 | Direct particle constraints on CPU, particle-to-grid density correction on GPU |
| Sphere swarm | 1–8,192 | 1–32,768 | Two representatives per occupied GPU bin can miss contacts in crowded cells |
| Sculpture, each active group | 1–8,192 | 1–32,768 | GPU flocking and density use grid averages. Connections, facets and sphere contacts on path heads require CPU. |

A large count is a capacity limit. Swept tubes cost much more than small lances. Start with several hundred thick paths and a few thousand small shapes. The groups can share a camera and light. They do not exchange collisions. Mesh bodies and volumetric smoke keep their earlier solvers.

### Inside the liquid

The liquid uses WebGL 2 shaders in Studio. At reset the CPU samples the available space and prepares the registered surface distance field. Positions and velocities then stay in floating-point textures. At each 1/60 second of simulated time the shader predicts positions, clips them to the chamber and any registered scene, and transfers mass and momentum to a 3D grid. Each sample uses 27 quadratic weights. The grid shifts by a fraction of a cell between ticks to reduce axis locking.

Two to five passes relieve excess density and add weak cohesion near the surface. Viscosity blends particle velocities with the local flow. The renderer reconstructs the front surface and optical thickness separately, smooths depth while preserving large discontinuities, then shades reflection and transmission. Sparse edges can show individual droplets. Thin details below the distance field resolution may leak. This is a visual approximation with a stationary collider. It does not return forces to moving rigid bodies or solve a full FLIP pressure system.

## Mac mini M4 playback check

The M4 Mac mini is the deployment target. The measured machine was an **M1 Pro**. In Studio, click the fps number below the preview and leave the look unchanged for ten seconds. The Studio overlay shows the target size, active counts, actual solver, average fps, 95th percentile frame interval and intervals longer than 34 ms. A P95 of 18 ms means at least 95% of intervals were 18 ms or shorter.

Repeat with Output active and inspect the actual projection separately. Studio measures its own preview callbacks. A regular 60 Hz display has about 16.7 ms per refresh, a 30 Hz display about 33.3 ms. If playback stutters, reduce the thickest trail population first or try three density passes on liquid. Keep the model enabled where contact matters.

### Reference run

Paired diagnostic at 1,080 × 1,080, advancing by 1/24 simulated second per frame. Each row uses matched scene controls. After 30 warmup frames, 69 render intervals include a synchronized one-pixel read from the composite. Internal passes can use lower resolution. Times include host work and occasional event-loop yields. These figures describe the test workload only.

| Workload | Classic mean / P95, ms | GPU mean / P95, ms |
| --- | ---: | ---: |
| Tide, 2,048 samples, five passes | 20.06 / 25 | 12.30 / 16 |
| Tide, 6,144 samples, five passes | 38.23 / 43 | 12.58 / 16 |
| Tide, 32,768 samples, three passes | — | 13.74 / 16 |
| Three groups, 6,144 heads total | 18.16 / 25 | 12.00 / 15 |
| Three groups, 24,576 heads total | 34.99 / 46 | 16.17 / 18 |
| Sphere collisions, 8,192 bodies | 17.35 / 21 | 11.04 / 14 |
| Sphere collisions, 32,768 bodies | — | 12.03 / 14 |

An earlier run slowed sharply partway through. The 24,576-head GPU scene then averaged 49.37 ms, versus 44.09 ms on Classic. Performance varied across runs. Test longer playback with the intended display, project and output configuration before a show. No M4 frame rate has been measured here.
