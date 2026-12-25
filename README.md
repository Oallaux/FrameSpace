# Framespace Creative Library

**Edition 2**  /  Studio 3.1  /  [54 editable studies](Studies.md)  /  [14 experiments](Experiments.md)  /  [244 research entries](techniques-v1.json)

## Start on a painting

On the Mac, open **Ask → Library → Check for updates → Install edition 2**. Pick a study to preview. **Apply & save** makes an editable copy. Once installed, the catalog works offline. A paired iPhone can ask for studies whose look and required controls are shared.

> Show me Wake Lace

> Make a playlist with Soft Jade then Pomelo then Felt Room then Low Orbit

Explore [eight playlist prompts](Studies.md#playlist-prompts) or start with [Soft Jade](Studies.md#soft-jade) · [Starling](Studies.md#starling) · [Smoke Iris](Studies.md#smoke-iris) · [Sea Window](Studies.md#sea-window) · [Velours](Studies.md#velours).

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

- [catalog-v1.json](catalog-v1.json) is the signed edition that Studio 3.1 reads. It supplies numeric controls, palette stops, descriptions and tags for installed renderers. Studio checks the signature before offering an install. Saved effects remain separate. Use **Restore edition 1** after upgrading from edition 1 to roll back.
- [techniques-v1.json](techniques-v1.json) connects research to studies by stable ID. It is a separate reference index for people and future tools. Studio 3.1 indexes the signed studies in Ask. It does not fetch papers or execute outside code.
- [Index conventions](Index.md) explain how to retrieve results without confusing an idea with an installed capability.

Updates use a public download. Checking the catalog sends no project artwork, calibration, private keys or chat prompts to this repository. Third-party papers, plugins, assets, source and weights stay at their original sites. Check the terms of each before reuse.
