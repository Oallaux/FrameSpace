# Framespace Creative Library

**Edition 10**　·　Studio 3.14　·　174 studies　·　[24 3D constructions](Kit3D/)　·　[32 glass and graphic studies](Shaders2D/)　·　[8 atmosphere studies](Air.md)　·　[8 wake studies](Wakes.md)　·　[8 water studies](Water.md)　·　[8 GPU studies](GPU.md)　·　[16 physics studies](Physics.md)　·　[16 particle sculptures](Atlas.md)　·　[54 earlier studies](Studies.md)　·　[71 particle techniques](Atlas.md#reference-map)

## Studio 3.14　/　3D construction

[Explore 12 families](Kit3D/)　·　[Interactive collection and GLB export](Kit3D/Framespace-Kit3D.html)　·　[Ten 3D tests](Kit3D/#ten-construction-tests)　·　[3D scorecard](Kit3D/Framespace-Construction.html)　·　[Part index](Kit3D/index.json)　·　[Adding a family](Kit3D/Sources.md)

In **Ask → Library → 3D**, choose **Bell and briar**. Watch the ivy sway against the stone chapel. Leave **Invent** off and ask to remove the ivy, then add a flock of vermilion cranes. Check that the tower and windows stay in place while the foreground changes.

For a new look, ask for one main structure, a moving detail and a direction for the light. Studio builds the meshes locally. Try a single family or combine two on the same painting.

> Build an astronomical dial with coral growing across its rim. Keep the wheel turning behind the reef. Light it from the right.

Open **Ask → Benchmark → 3D** for a fixed set of ten construction prompts. The 3D scorecard keeps these results separate from the original ten.

### Open commissions

For an unfamiliar subject, describe how its parts fit together and what drives them. Codex can build an original mesh arrangement from [16 basic forms](Kit3D/grammar.json) and drive its surface with a branch of the simulation. Start with the [construction guide](Kit3D/#when-the-subject-is-missing). A request to see a particular study by name still opens that study.

[Twenty open prompts](Kit3D/commissions.json)　·　[Live underlayer routing](Kit3D/#use-the-moving-underlayer)　·　[Operator inventory](instruments.json)

## Studio 3.13　/　Ten studies

[Ten benchmark prompts](Benchmark/)　·　[Offline scorecard](Benchmark/Framespace-Benchmark.html)　·　[Render review](Review.md)　·　[Benchmark data](Benchmark/baseline.json)

In **Ask → Benchmark**, choose **Breathing relief**. Watch smoke lift from an actual ridge on the model, then ask for the same design 20% slower. Check the result against the [failure criteria](Benchmark/#prompts). Studio reviews new Foundry compositions before showing them. It can make up to two adjustments and retain an earlier pass. Frame sharing with Codex is optional.

[![Glass, geometric images, print and pigment rendered in Studio](Shaders2D/plane-studies.jpg)](Shaders2D/)

## Studio 3.12　/　Glass & geometry

In **Ask → Library → 2D**, start with **Counterweight**. Ask for a pane of fluted glass, then widen the ribs. You can change the optical effect while the original shapes continue to move. Leave **Invent** off for a revision. **Resume draft** restores the pending Mac design after a restart on the same painting.

[Visual directory](Shaders2D/)　·　[Glass and caustics](Shaders2D/Optics.md)　·　[Graphics](Shaders2D/Graphics.md)　·　[Pigment](Shaders2D/Pigment.md)　·　[Editing a draft](Shaders2D/Continuity.md)　·　[28 shader pairs](Shaders2D/Adapters.md)　·　[Search index](Shaders2D/index.json)

The [catalog](catalog-v1.json) supplies signed recipes. Studio ranks compatible programs on this Mac and can supply the planner with their actual wiring, timing and palettes. The 28 new operators require Studio 3.12. The [ISF](Shaders2D/ISF/) and [GLSL](Shaders2D/GLSL/) exports are available for independent development.

[![Eight Framespace renders of smoke, particle mist, fire, clouds and suspended color](air-studies.jpg)](Air.md)

## Studio 3.11　/　Atmospheres

Watch where the first wisp appears. **Ask → Sculpted smoke** starts at the contours of a registered object. **Ask → Light shafts** starts at its foot. The same model diverts the flow and interrupts the beam. To begin in open air, try **Ask → Library → Alabaster Drift**.

| Start with | What to look for | Read |
| --- | --- | --- |
| A smoke source attached to the work | The origin moves from a lower edge to a shoulder as Model vents changes. | [Where the air enters](Vents.md) |
| A narrow gap behind an object | Gas can travel through the open passage and reappear on the far side. | [Mesh contact and limits](Geometry.md) |
| Light through a cloud | A lit ridge remains visible beside a softer shadow. Change only the key to compare. | [Directing a composition](Atmosphere.md) |
| A starting point for a new look | Compare particle mist, smoke, flame, clouds and color flow across eight renders. | [Studies and measured frame times](Air.md) |

Studio 3.11 includes the renderer and all 118 studies. The signed catalog supplies settings for the installed app. Deep uses a fixed mesh when available. Check the frame-rate readout for the active geometry and test at show resolution on your Mac mini M4.

[![Eight studies of moving bodies in Tidal water](wake-studies.jpg)](Wakes.md)

## Studio 3.10　/　Wakes

Watch the water split around a shell, then follow the shell through the returning current. Open **Ask → Porcelain wake** for an original composition on your artwork. Use **Ask → Library → Broken Silver** for a repeatable starting point.

| Start with | What to look for | Read |
| --- | --- | --- |
| A single pale form on jade water | The shadow under the lifted side of **Chalk Float** | [Eight studies and frame times](Wakes.md) |
| A crest moving across a painting | Fixed relief, moving forms and a patch of dry ground | [Directing a tide](Directing.md) |
| Heavy shells beside a returning wave | Pressure, drift and elastic recovery | [Contact and motion](Hulls.md) |
| Opals in midnight water | Submerged light, spray and moving shadows | [Marine lighting](Marine.md) |

Studio 3.10 introduced the Wakes renderer and brought the collection to 110 studies. The signed catalog carries settings for the installed engine. The moving objects are generated shells. An imported model supplies a fixed front relief.

[![Four overhead shores, two moving pools, a vermilion cascade and an amber orbit](water-studies.jpg)](Water.md)

## Studio 3.9　/　Water

Open **Ask → Library → Salt Marsh** to follow a breaker across a shallow bed. Choose **Low Moon** to see water and moving shells push each other. The new **Tidal surf** and **Floating bodies** prompts in Ask create original looks.

| Start with | What changes | Read |
| --- | --- | --- |
| A breaker over a painting | The registered relief becomes the bed for overhead FLIP/PIC surf with spray, bubbles and foam. | [Water studies and timings](Water.md) |
| Porcelain and metal in a tide | Rigid shells turn under pressure. Soft shells dent and recover. Both displace the liquid. | [Moving shells](Exchange.md) |
| A drop lit from the side | A density surface bends the view through the drop and concentrates light on the ground. | [Cinematic optics](Surface.md) |

Studio 3.9 bundles all 102 studies. The renderer ships with the Mac application. The catalog contains signed data. Measure on the intended Mac mini M4 and output before a show.

[![Eight Framespace studies rendered on Apple silicon](accelerated-studies.jpg)](GPU.md)

## Studio 3.8　/　GPU studies

Open **Ask → Library** and try **Bone China** for long porcelain trails, **Saffron Run** for three independently timed groups or **Citrine** for a rolling ring of amber liquid. Click the fps number below the Studio preview to check ten seconds of playback on your Mac.

| Build with | Read |
| --- | --- |
| Suspended drops, tides, orbits and twin currents | [Liquid solver and frame times](GPU.md#inside-the-liquid) |
| Independent ribbons, tubes, lances, pearls, crystals and tiles | [GPU particle sculpture](Paths.md) |
| Up to 32,768 spheres bouncing off a registered model | [Contacts, limits and test scenes](Swarm.md) |

The Mac mini M4 is the playback target. The [measured reference runs](GPU.md#reference-run) used an M1 Pro. Studio 3.8 includes the new renderers and all five editions. The public catalog contains signed data for the installed engine.

[![Liquid, shell contacts, independent particle populations and smoke in sixteen Framespace simulations](kinetic-studies.jpg)](Physics.md)

## Start with a simulation

In Studio 3.7, open **Ask** and try **Show me Counterpoint**. Follow the jade beads through the moving folds. Then ask **Freeze group B**. Keep the other subjects in motion.

| To explore | Try this |
| --- | --- |
| [Three independent populations](Populations.md) | “Use two independent particle groups. Group A is 90 flowing crimson ribbons on a figure eight. Group B is 420 jade pearls following a vortex.” |
| [Rigid and elastic contact](Contact.md) | “Bounce three soft bodies and two rigid bodies against the model in my painting. Use porcelain and bronze.” |
| [Free-surface liquid](Physics.md#how-the-liquid-moves) | “Make a tide of liquid silver sloshing around the model. Use 2,048 samples.” |
| [Volumetric transport](Fluid.md) | “Send a plume of smoke from the contours of the model. Curl the smoke around its raised surfaces.” |

See [all 16 frames, the working limits and frame times](Physics.md). These sixteen studies use the reviewed operators in Studio 3.7. Installing the catalog alone leaves older engines unchanged.

## Particle sculpture

[![Sixteen renders from Framespace Studio, from curl fields in porcelain to sheets of brass and a flock of silver lances](particle-studies.jpg)](Atlas.md)

In Studio 3.7, open **Ask** and try **Show me Brass Tide**. Watch the reflection cross the moving sheet of tiles. Select **Apply & save** for an editable copy. Or open **Invent** to start a new piece.

> Make a school of 1,200 silver lances. Let them bank in two streams, with a flash of warm light on the fastest ones.

> Grow a crystalline skin from the model. Let the outer edges pull away in a slow wave. Keep the painting visible.

> Suspend a thin shell of nacre facets in the dark. Send a shockwave through it and let the gaps open.

| Studio guide | How to use it |
| --- | --- |
| [Particle atlas](Atlas.md) | Compare sixteen renders, choose a physical mechanism and check the result. |
| [Where particles begin](Emitters.md) | Distinguish points born on a drawing, on a mesh, inside a volume and in a wake. |
| [Choreography](Forces.md) | Study 30 forces and four ways to vary their influence. |
| [The shape of motion](Rendering.md) | Compare 11 methods of drawing a particle system and 12 ways to shade it. |
| [What Studio can run](Atlas.md#reference-map) | Separate supported behaviors, useful approximations and open research. |
| [Instrument list](instruments.json) | Inspect the Foundry operator IDs, connections, menu indices and numeric ranges. |

Install Studio 3.14 for the 3D construction tools, image effects and earlier simulation families. On the Mac, **Ask → Library → Check for updates** checks for a later signed edition. The installed library stays available offline. A paired iPhone sees the studies whose controls are shared.

Explore [playlist prompts](Studies.md#playlist-prompts), [14 experiments](Experiments.md) or the [244-entry research index](techniques-v1.json).

## Research shelves

Each entry gives the principle, an original art direction, implementation constraints, a primary source and a related study to preview. The study is a visual starting point. The research techniques are candidates for future development.

| Shelf | Entries | Selected notes |
|---|---:|---|
| [POPX and soft bodies](POPX.md) | 24 | [Turn a solid into a soft body](POPX.md#volume-cage) · [Particle liquid without a full grid](POPX.md#local-density) · [Choose shell or solid](POPX.md#deformable-authoring) |
| [Large particle systems](Particles.md) | 20 | [Search by motion](Particles.md#particle-motion-search) · [Reusable particle pools](Particles.md#gpu-particle-pool) · [Layered transparency on Metal](Particles.md#metal-tile-transparency) |
| [Smoke and fire](Smoke.md) | 20 | [Rolling plume edges](Smoke.md#smoke-vorticity-confinement) · [Pigment in moving smoke](Smoke.md#neural-smoke-texture) · [Reused volume lighting paths](Smoke.md#volume-path-resampling) |
| [Translucency, hair and velvet](Materials.md) | 20 | [Diffusion under marble](Materials.md#dipole-diffusion) · [Crisp and diffuse transmission](Materials.md#hybrid-subsurface) · [Ripples cast onto walls](Materials.md#cascaded-water-caustics) |
| [Fluids, solids and contact](Simulation.md) | 27 | [Wet pigment drips](Simulation.md#dripping-thin-films) · [Silk wrinkles](Simulation.md#spline-cloth) · [Swirling dye on a grid](Simulation.md#texture-grid-fluid) |
| [Light, atmosphere and caustics](Light.md) | 27 | [Depth-aware glass](Light.md#newton-refraction) · [Indirect light reuse](Light.md#restir-gi) · [Light across flat shapes](Light.md#holographic-radiance-cascades) |
| [Computational design](Design.md) | 27 | [Directional reaction and diffusion](Design.md#guided-reaction-diffusion) · [Periodic yarn patches](Design.md#periodic-yarn-patches) · [Two readings of one drawing](Design.md#progressive-ink-illusion) |
| [Projection mapping](Projection.md) | 9 | [Painting-aware bounce](Projection.md#projector-inverse-transport) · [Relief from light patterns](Projection.md#depth-from-projection) · [Fast moving silhouettes](Projection.md#event-tracking) |
| [Neural rendering](Neural.md) | 12 | [Photographs into space](Neural.md#spatial-splats) · [Motion beyond a single view](Neural.md#persistent-video-world) · [Decoding on demand](Neural.md#neural-textures) |
| [Notch · particle composition](Notch.md) | 20 | [Shared and separate currents](Notch.md#notch-emitter-scope) · [Cohesive liquid beads](Notch.md#notch-liquid-cohesion) · [Light at the surface](Notch.md#notch-contact-marks) |
| [Real-time systems](Systems.md) | 18 | [Particles with memory](Systems.md#particle-attributes) · [Motion as a force](Systems.md#motion-input) · [A consistent display path](Systems.md#display-transform) |
| [Josef Pelz · SPH, T3D and Pathtracer](Pelz.md) | 20 | [Particle-borne water](Pelz.md#pelz-sph) · [A reference for soft volume light](Pelz.md#pelz-voltrace) · [Open a wall for the camera](Pelz.md#pelz-visibility) |

## Build from a question

What should move first, where does the light go, and what should stay pinned to the painting?

- [A soft sculpture from a drawing](Experiments.md#soft-sculpture) · [Soft Jade](Studies.md#soft-jade)
- [A stitched skin full of grains](Experiments.md#breathing-cloth) · [Felt Room](Studies.md#felt-room)
- [A million-point target](Experiments.md#particle-budget) · [Starling](Studies.md#starling)
- [Currents that belong to the drawing](Experiments.md#drawn-currents) · [Wake Lace](Studies.md#wake-lace)
- [Smoke with an illuminated interior](Experiments.md#plume) · [Patina](Studies.md#patina)
- [Jade, honey and wax](Experiments.md#jade) · [Soft Jade](Studies.md#soft-jade)
- [One stroke into a bundle of fibers](Experiments.md#fiber) · [Thistledown](Studies.md#thistledown)
- [A moving caustic on plaster](Experiments.md#focus) · [Sea Window](Studies.md#sea-window)
- [A sea without marching rows](Experiments.md#ocean) · [Sky Mantle](Studies.md#sky-mantle)
- [Watercolor that carries the image](Experiments.md#pigment) · [Lake Stain](Studies.md#lake-stain)
- [Paper with a hidden lamp](Experiments.md#folds) · [Nacre](Studies.md#nacre)
- [A projection that survives the room](Experiments.md#surface) · [Daybreak](Studies.md#daybreak)
- [A river that turns into smoke](Experiments.md#phase-change) · [Downpour](Studies.md#downpour)
- [A studio for judging smoke and glass](Experiments.md#trace-room) · [Sea Window](Studies.md#sea-window)

## How the library works

- [catalog-v1.json](catalog-v1.json) contains 174 signed, editable studies for installed renderers. Studio checks the signature before installation and keeps saved work separate.
- [particle-guide.json](particle-guide.json) contains the 71 reviewed descriptions, visual directions and implementation limits bundled with Studio 3.14. Ask can combine these with relevant examples from the installed catalog.
- [Kit3D/index.json](Kit3D/index.json) lists assembly IDs, variant order, component names and 24 example recipes. The [extension guide](Kit3D/Sources.md) explains when a new recipe needs renderer support.
- [techniques-v1.json](techniques-v1.json) connects the earlier research to studies by stable ID. Read the [index conventions](Index.md) before extending it.

The catalog is the only file Studio downloads from this repository. New operators and reviewed reference notes ship in app updates. Checking the catalog sends no artwork, calibration, private keys or prompts to this repository. External research and example images remain at their original sources.
