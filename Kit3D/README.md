# Building a painting in 3D

**Studio 3.14**　·　**Edition 10**　·　12 families　·　24 studies　·　10 construction tests

[Interactive collection](Framespace-Kit3D.html)　·　[Comparison scorecard](Framespace-Construction.html)　·　[Part index](index.json)　·　[References and extensions](Sources.md)　·　[Creative library](../)

Open **Ask → Library → 3D** and choose **Reef time**. Find the tip of a coral branch that crosses the brass dial. Follow one tooth of a wheel behind that branch. The wheel should disappear, reappear and keep turning while the branch holds its ground. This small intersection tells you more about the construction than a still frame can.

To explore without Studio, download [Framespace-Kit3D.html](Framespace-Kit3D.html) with GitHub’s **Download raw file** button and open it in a WebGL 2 browser. The viewer uses a sample painting. Drag to turn the sculpture, pause at a crossing and change the key light. **Export GLB** saves the resting geometry. Use Studio for your own painting and for editing by conversation.

![Twenty-four procedural studies rendered on a neutral support](kit-studies.jpg)

## When the subject is missing

The first thing to find is a relationship. A row of folding blades needs a shared hinge line. A reflective animal walking in a circle needs both a ring of separated plates and an empty center. If a family would spoil that silhouette, set `kitFamily` to 0 and build the parts from scratch. Leave space for motion.

1. **Block out the silhouette.** Use two or three large solids to establish support, scale and the largest opening. Judge the negative space before adding hardware.
2. **Assign pivots.** A nod or hinge turns at the lower end. A swing hangs from the upper end. Orbit moves the center around the origin. Spin leaves the center fixed. Repetition rotates the whole part around the origin. Offset the part first.
3. **Connect a driver.** A field can color, light or mask a solid. One example is a height field sent through contour lines, a four-stop dye ramp, then input A of `kit`. Make `kitArt` strong enough for the moving lines to register. Reserve one quiet surface so the movement has a reference.
4. **Inspect the result.** Watch the contact, occlusion, silhouette and lighting at several moments. If the motion is unreadable, change the pivot or separation before increasing speed. Say when the behavior is an approximation.
5. **Edit in place.** Keep the ordered part list, seed, palette, graph and controls. Alter only the requested relationship. Rebuild from scratch for an explicit new direction.

[Machine-readable grammar](grammar.json)　·　[Assembly index](index.json)　·　[104 operations](../instruments.json)

| Element | Available choices |
| --- | --- |
| Mass and profile | box, orb, spire, vase, drum, lens, shell |
| Curved lines | ring, arc, coil, cable |
| Sheet and edge | sail, blade, leaf, fan, star |
| Material | matte, gloss, metal, glass, leaf, silk, stone, glow, wax, pearl, wood |
| Rig | still, spin, nod, swing, hinge, orbit, wind, roll |

Use integers in percentages of frame height. The origin is the center, positive Y goes up and positive Z comes forward. Sizes are full extents. For tubes use depth as diameter. Up to 20 groups can carry up to 32 radial copies each, subject to a common budget of 360,000 triangles. Prefer repetition for repeated structure. If the first build overflows, Studio can retry at a lower family density. A saved recipe needs an installed renderer that understands its operations.

## Use the moving underlayer

| Ask | What should change |
| --- | --- |
| “Show only the underlayer.” | Hide the foreground while keeping its controls. Say “bring back the sculpture” to reveal it. |
| “Show the underlayer behind the ribbons.” | Change the stage. Keep both populations and their materials. |
| “Sample the live underlayer on both groups.” | Change material sources. Retain each group’s own emitter, force, count and speed. |
| “Put the original painting behind it.” | Use the raw artwork for the stage. Keep the moving material. |

`paint` reads the original. `light` reads the underlayer after effects such as Edge Detect and DepthCycle. A still base with both off can look identical. Choose a moving base or enable one effect to test the difference. A material can also use a separate generated texture branch. Direct projection on a model uses `artFeed`, while particle sculpture provides individual stage and group choices.

## Twenty open commissions

Use **Ask → Benchmark → Open 20**. Choose the wording and send to generate a fresh response. **Replay** opens the corresponding selected construction as an editable draft on the current painting. Only an explicit replay loads these programs. Leave **Invent** off for changes. The [20 prompts](commissions.json) span print, growth, inky impacts, kinetic sculpture, two-population motion, weather, fluid volume, and changing light. Compare the structure and movement as well as the palette. Keep the same input assets and review mode for repeated trials.

## Direct a scene

Start with a subject and its most important action. Add a second form if its motion gives the first one meaning. Decide which part of the painting must remain legible.

> Build a stone chapel in mist. Grow ivy over the walls. Keep the original painting visible and light it from the right.

Leave **Invent** off and send one change at a time.

> Set wind to 35% and shadows to 60%.

> Remove the ivy.

> Add a flock of vermilion origami cranes.

Look for the same tower positions and window rhythm after each edit. If a new idea needs both slots, save the draft first and start another composition. The first assembly sets the silhouette. The second generally occupies a smaller foreground area. Both share the lighting, weather, growth controls and scene clock. Their parts can move at different rates.

### Three ways to change the painting

| Goal | Try in Ask | Inspect in motion |
| --- | --- | --- |
| Rebuild the surface | “Make the whole painting out of flowers and climbing vines. Use the colors from my painting.” | Does a petal retain its local color and curl as a neighboring flower opens? |
| Let light become solid | “Fill the frame with spectrum arches. Move them slowly and light them from the left.” | Pause and turn the model. Look for bands passing behind each other. For a rainbow **through a lens**, try [2D optics](../Shaders2D/Optics.md). |
| Suggest a place | “I want it to look like a haunted house in a storm. Make the towers tall and leave the windows glowing.” | Check the mass of the house against the movement of a lantern or a bare branch. Turn down Atmosphere if the silhouette disappears. |

## Part encyclopedia

Each row has two starting studies. The names in **Structure** and **Second assembly** select families. **Part selection** and **Second selection** choose variants inside them. A study supplies a starting arrangement. The component names describe what its builder can construct. Individual bolts, petals and shutters are grouped within assemblies.

| Family | Parts and variants | What to watch | Studies |
| --- | --- | --- | --- |
| Florist | Buds, calyxes, stamens and curved petals. Peony, dahlia, poppy, lily, rose and daisy forms. | The outer lip of each petal moves away from its attached base. | **Pressed summer** · **Late peonies** |
| Green tracery | Winding stems, lobed ivy, branching ferns and spiral tendrils. | Trace the climb from an image edge and compare the stem with the flexible leaf tip. | **Verdant script** · **Fern study** |
| Wild meadow | Upright stems, blades, buds and flower heads. | Compare the travel of a low leaf and a flower at the end of a long stem. | **Wind atlas** · **Porcelain field** |
| Gothic manor | Turrets, lancets, rose window, bell cupola, hinged shutters, gates, headstones and bare trees. | Follow a swinging light beside a rigid wall. Change the selection for towers, a graveyard or a chapel. | **Widow’s walk** · **Bell and briar** |
| Hillside port | Domes, stepped villas, arcades, awnings, cypresses, lighthouse and skiffs. | Watch a boat heel while the waterfront stays still. | **Salt terraces** · **The headland** |
| Horology | Toothed wheels, bearings, spokes, bridges, enamel faces, hands and a regulator. | Follow meshed wheels in opposite directions. A smaller driven wheel has a higher angular speed. | **The regulator** · **Reef time** |
| Spectral glass | Curved bands, fillets, folded fans and twisted ribbons. | Turn the fan until one fold passes in front of the next. | **Light bent twice** · **Aperture** |
| Mineralogy | Geode rims, pointed crystals and needles. Amethyst, amber, ice quartz and emerald variants. | Move the key from left to right and follow distinct faces taking the light. | **Amethyst vault** · **North face** |
| Pelagic life | Jellyfish bells and tentacles, branching coral, sponges and polyps. | Watch the bell pulse while the trailing ends lag. Compare with a rooted coral branch. | **Pelagic garden** · **In suspension** |
| Folded flock | Folded wings, necks, tails and beaks. Ivory, vermilion or a single gilded bird. | Watch a crease at the wing root and its corresponding shadow. | **Flight paths** · **Vermilion paper** |
| Celestial mechanics | Armillary hoops, planets, counterweights, craters and planetary rings. | Track a body as it crosses the near and far sides of a hoop. | **The long year** · **Moon crossing** |
| Suspended textile | Pleated panels, woven surfaces, seams and borders. | Watch the light move over the folds while a seam stays on the fabric. | **Proscenium** · **Gold selvedge** |

## How to choose the controls

| If the scene needs… | Adjust | Look for |
| --- | --- | --- |
| More room | **Layout**, **Density**, **Part size** | Separate the largest silhouettes first. Full coverage is a layout request. Open forms can still have gaps. |
| A stronger bond to the painting | **Relief fit**, **Color from painting**, **Painting visibility** | Relief fit offsets compatible botanical, mineral and reef surfaces in depth. Color transfer and backdrop visibility have separate controls. |
| An entrance | **Growth**, **Reveal over time** | Growth sets the visible stage. A timed reveal runs once. Watch the first few seconds from the beginning. |
| A change of movement | **Speed**, **Joint motion**, **Wind force**, **Spring tension** | Separate the pace of the scene from the amplitude of the joints and the response of flexible parts. |
| A change of light | **Key light**, **Light angle**, **Shadows**, **Turn** | Rotate the view up to 40° either way. Adjust light angle independently to tell a material highlight from a moving edge. |
| A change of surface | **Material**, **Palette transfer** | Original keeps mixed finishes. Try a single porcelain, brushed gold, glass, stone, pearl, wood or satin treatment to compare silhouettes. |
| A change of air | **Weather**, **Atmosphere** | Choose one of clear, rain, snow, mist, pollen, plankton, stars or storm. Reduce intensity before adding more light. |

### What runs in Studio

1. **Ask** recognizes the requested families and variants. For a construction, Codex gets the available parts, controls, explicit directions and up to four matching descriptions and tags. Example settings stay out of that brief. Offline, the local builder handles known assemblies and explicit replays. New free-form solids require Codex.
2. Studio validates the choices and builds indexed triangle meshes locally. The drawing, painting edges, registered relief, color samples and available space inform placement according to the family. The same prompt can yield different arrangements on different paintings.
3. Pivots, axes, angular speeds, sway, growth order and flexibility drive the vertices. A coupled 4 × 4 spring field carries gusts across flexible surfaces. The shadow pass uses the same deformation as the visible geometry.
4. A new draft can go through [render review](../Review.md). Check the preview yourself. A short sample cannot establish that teeth mesh throughout a turn or every stem stays attached. Test playback at show resolution on the target Mac.

**Scope today.** Two distinct families can share a construction. A third requested family can be omitted and reported. Parts are authored procedural meshes, with analytic joint movement and spring-driven wind. Gear ratios come from tooth counts. Growth reveals prepared forms in stages. Weather and glass use visual shading effects. A cloth collision solver, a biological growth model, ray-traced glass and automatic rigid-body contact between arbitrary kits are outside this renderer. For collision-driven motion see [Physics](../Physics.md). For model-bound smoke see [Atmospheres](../Atmosphere.md).

## Ten construction tests

Open **Ask → Benchmark → 3D**. Select a study, keep its wording and press **Send**. Keep the Mac, painting, registered inputs, provider, review mode and output settings consistent. Save a pending design before starting the next test. Fixed variations help comparison, though a model response can still vary.

[Exact prompts, failure criteria and seeds](construction.json)　·　[Framespace-Construction.html](Framespace-Construction.html)　·　[Original benchmark](../Benchmark/)

| Test | Prompt | Watch for |
| --- | --- | --- |
| **K1 · The escapement** | Build an old brass clock inside the painting. Let the gears drive one another and swing a pendulum underneath. | Follow two touching gears. The smaller one should turn faster in the opposite direction. |
| **K2 · Last ferry** | Turn the picture into a Mediterranean hillside port. Stack white villas above a lighthouse and let little sailboats rock in the harbor. | Look for overlap between houses, roof silhouettes and movement at the waterline. |
| **K3 · Kepler’s room** | Make a tiny working solar system with brass orbit rings and a striped planet like Saturn. Give it a dark, starry sky. | Watch a planet cross in front of and behind a hoop. |
| **K4 · Cold seam** | Grow a seam of ice quartz out of the picture. Light the facets from the right and let snow fall across them. | Check that the spires emerge in stages and retain different highlights. |
| **K5 · After diving** | Take me underwater. I want translucent jellyfish pulsing above branching coral, with glowing plankton in the current. | Compare a bell, the hanging tentacles and a rooted coral branch. |
| **K6 · Flight study** | Fold the painting into a flock of vermilion origami cranes. Let their wings flex at different times and cast shadows. | Look for individual folds, hinge points, staggered beats and moving cast shadows. |
| **K7 · Stage left** | Hang heavy indigo silk with gold pleats across the frame. Let a gust arrive from the side and travel through the folds. | Track a highlight along the fabric while a neighboring fold stays in shadow. |
| **K8 · Reclaimed stone** | Build a ruined chapel in the mist and grow ivy over its stonework. Leave the lit windows visible. | Look for separate masonry and flexible foreground stems with visible openings between them. |
| **K9 · Sunken instrument** | Imagine a broken astronomical dial colonized by coral. Keep the mechanism turning behind the reef. | Check the moving dial against stationary coral and watch where the two overlap. |
| **K10 · Gilded eclipse** | Suspend a single folded gold bird in front of a giant model of the moon. I want to see the craters behind its wings. | Count one bird, then watch the wings cross the lunar surface. |

Watch 20 seconds, then send the same edit on the pending draft with **Invent** off.

> Keep the same composition and colors. Make it 20% slower.

Score intent, motion, depth and material, edit fidelity and visual quality from 0 to 4 each. Report hard misses separately. Compare complete A/B pairs and export each run to JSON before closing the scorecard. The construction scorecard and the original benchmark keep their results separate.

## Add to this collection

Use [index.json](index.json) for the vocabulary, variant order, graph and 24 example recipes. [Instruments](../instruments.json) lists the allowed operators and values. A new combination of existing parts can become a signed study. New mesh families, joints or behaviors require renderer support in Studio. Publishing a model file or changing this guide alone does not install it.

See [References and extensions](Sources.md) for the intake process, the GLB contract and ideas for a future family.
