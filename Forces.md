# Choreographing particle forces

**Begin with a sentence that can fail a visual test.** “The fast beads bank left before the slow ones, and both streams slip past the same ridge.” That gives us a source, two response times, a direction, a real obstacle and a way to reject a bad preview.

Use this as an art direction guide to the 30 affectors and four weights in the [Notch 2026.2 particle reference](https://manual.notch.one/2026.2/en/docs/reference/nodes/particles/). The names identify references. The mechanisms, studies and checks below are design targets for Framespace. [particle-guide.json](particle-guide.json) contains the searchable cards. Check runtime support separately before promising an effect.

## Read the prompt as a physical brief

| Artist says | Preserve | Build and verify |
| --- | --- | --- |
| “Smoke wraps the pyramids” | The registered asset, its openings and the intended wind | Seed on the windward side. Route volume through the scene obstacle and inspect a slice at the peak. A rising plume should bifurcate at the peak and meet in the lee. Move the asset and repeat. |
| “A chamber of 2,400 porcelain beads with mutual contact” | Count, spherical appearance, pair contact, solid boundaries | Use the sphere swarm. Keep all 2,400 centers. Match visual and contact radii. Show a cascade of second impacts, unfamiliar gaps between piles and a clear silhouette of the obstruction. |
| “Let each bead draw a curl in space with a ceramic tail” | The established subject, population and any collision requirements still in force | Advect neighbors through a shared 3D curl field. Sweep rounded strands through retained XYZ positions. Check occlusion at an overlap. If this renderer lacks pair contact, disclose that conflict before changing the physics. |
| “Like a flock of birds turning together” | Neighbors responding to neighbors | Start with two tight schools and a few strays. Increase alignment until a turn propagates. Decrease cohesion if every bird lands on the same track. |
| “Another direction” | Explicit constraints from the last successful interpretation | Change two structural choices. A dense spherical source with a twisting eye can become two narrow sources folding into one sheet. Keep the art, count and prescribed interactions fixed. |

**Capability boundary.** Particle Loom can assign forces to separate drawing populations and weight them by age, speed or image features. Foundry has a pressure grid for volume, [FLIP/PIC surf and free surfaces with moving shells](Water.md), three independently directed sculpture populations, a rigid sphere swarm, and deformable contact shells. See the [physics studies](Physics.md) for limits and visual checks. Projected depth cannot establish arbitrary hidden surfaces. Keep an unavailable depth camera, arbitrary shader, exact triangle sweep, MPM or SPH solver out of execution claims. Where a specific solver matters, name the gap. Where only the appearance matters, state the approximation and test the motion.

## What to learn from the reference plates

| Visual comparison | Decision for the next preview |
| --- | --- |
| Angular motion, turbulence, curl and vortex all use short, thick marks. Their silhouettes move from elbows to swept tufts, folded bundles and an annular eye. | Keep material constant for the first pass. At postage-stamp size, the dominant topology should identify the force. If all four resemble a sphere, revisit the source and eddy scale. |
| The three fluid studies all pour through a tilted ring. Compare continuity at the lip, spray away from contact and accumulation on the floor. | Run one shared obstacle, camera and emitter while changing the motion. A single frame can show a split stream. Settling and transfer of momentum require playback. |
| Force and velocity produce similar horizontal bars in a still. | Mark one point at three equal time intervals. The gap changes under acceleration and stays constant under uniform transport. |
| The distance-field study divides at a peak, retaining a gap along both faces. The mesh-attraction study hangs close to individual facets. | Choose a clearance deliberately. Check it against the narrowest concavity in the actual asset. Reject any response that tracks an unrelated rectangle. |
| Scale changes the negative space across one cloud. The particle-contact example gives a compact pile through contact and shadow. | Inspect silhouettes with bloom disabled. A size gradient and a real pileup need separate tests. Enlarging a rendered sphere alone cannot move a neighbor. |

## Direct the movement

Read one row for motion, then add a weight only when the artist names a region, a phase of life or a selective response. Keep collision and containment active independently of decorative weights.

### Currents and paths

| Reference | Mechanism | Study and acceptance check |
| --- | --- | --- |
| Curl Noise Fluid Affector | Sample the curl of a smoothly evolving vector field in XYZ. Set eddy radius separately from speed and animate slowly enough for neighbors to turn together. | Gather porcelain cords into three or four folds around a dark opening. On pause, a rounded lit side should cross a shaded return and hide part of it. |
| Vortex Affector | Turn velocity around a chosen axis with a smooth core and radial falloff. Add axial drift for a helix. | Wind a column of tarnished coins up one side of the frame. Keep its eye clear and the outer turns separated. |
| Turbulence Affector | Perturb an existing motion with smoothly varying local gusts. Set the gust scale below the main bend and keep its amplitude subordinate. | Fray only the hems of a falling veil. At thumbnail size the original downward gesture should still read. |
| Angled Motion Affector | Quantize a smooth steering field to a few headings. Hold each heading long enough to travel several widths. | Build a thicket of bent steel staples. Read the gaps between elbows and check that turns hold their angles as the camera moves. |
| Spline Attractor | Project to a nearby path segment, then steer toward a goal a little further along it. Preserve path order through crossings. | Thread lacquer beads through a loose figure eight. Both streams should take their own branch at the crossing. |
| Field Affector | Interpolate a velocity grid at each position. Ease particles toward that motion with a response time appropriate to their mass. | Float gold leaf through a clear current. Light flecks track a bend closely while heavier chips drift wide at the same bend. |
| Velocity Affector | Set a shared drift velocity in scene units per second. Preserve an independent local component if particles need to swirl. | Carry a thin rain curtain diagonally across the aperture. Equal time steps should leave evenly spaced crossings. |
| Force Affector | Accumulate acceleration over time, then apply drag. Keep a single dominant direction readable. | Scatter ash across a shaft of light. Older grains should draw deeper arcs than freshly released ones. |

### Bursts, response and choreography

| Reference | Mechanism | Study and acceptance check |
| --- | --- | --- |
| Explode Affector | Give each newborn a single impulse away from a point with a small spread of speeds. Let drag thin the outer ranks. | Open a chrysanthemum of silver pins. Leave air at the center and see the oldest tips coast after birth stops. |
| Shockwave Affector | Advance a thin shell at a finite speed. Apply an outward impulse at the front and optionally a weaker pull behind it. | Send a pressure ring across a bed of copper shot. Watch three separated rows lift in sequence and settle behind the wave. |
| Spring Affector | Store a rest position at birth. Apply a displacement force toward it and damp relative velocity. Adjust damping separately from stiffness. | Let a drawn line scatter, overshoot once and reassemble. Confirm the last point returns to its own mark. |
| Flocking Affector | Steer toward nearby headings and local group centers. Give separation the shortest radius and highest urgency. Cap turn speed. | A silver shoal parts around a peak and closes behind it. Watch a turn pass from the leaders through the tail. |
| Points Affector | Place a small vortex at each driving point or selected vertex. Limit its reach so the centers remain distinct and sum nearby contributions. | Pass three invisible comb teeth through saffron dust. Look for three local wakes with untouched dust between them. |
| Scale Affector | Map distance through a smooth falloff to a bounded multiplier of the original size. Avoid repeated multiplication per frame. | Pass a magnifying band through a cloud of seed pearls. The same pearl should regain its size on exit without breaking formation. |
| Kill Box Affector | Test inside or outside a volume. On exit, fade over a short lifetime and reset history before respawn. Reserve abrupt removal for intentional cuts. | Make a stream vanish into shadow. Scrub through its return and check for a rectangular seam or a streak joining exit to birth. |
| Custom Shader Affector | Translate the requested rule into a bounded update of a named particle attribute. Run only supported operators and flag rules that require a new shader. | Ask for moths that turn only on entering light. Track one crossing and one near miss. Only the crossing should turn. |

### Surfaces, image targets and collisions

| Reference | Mechanism | Study and acceptance check |
| --- | --- | --- |
| Mesh Attractor | Find the closest surface point. Correct the normal offset gently and preserve motion in the tangent plane. Account for surface motion if the asset moves. | Dust a faceted relic with migrating pearls. The silhouette should remain recognizable when the solid is hidden and the pearls keep sliding. |
| Mesh Distance Field Affector | Sample signed distance and its gradient. Steer toward a chosen offset and project drift along the shell. Keep the offset larger than the sampling error. | Form an aurora a finger’s width above a carved ridge. The strip of air should follow hollows as well as peaks. |
| Mesh Collision Affector | Sweep from the previous position to the proposed position against triangles. At contact, reflect inward normal speed with restitution and damp tangent speed by friction. | Drop brass beads on a slanted roof. Look for unequal rebounds on opposite slopes and clean passage through an open arch. |
| Depth Image Collision Affector | Register depth samples to the camera and test a swept particle against the reconstructed surface. Ignore missing depth and reject jumps at silhouettes. | Rain skitters off a shoulder and falls through the gap below the arm. Moving the depth source should move the dry patch. |
| World Collision Affector | Collect the participating scene surfaces in one coordinate frame. Test the earliest valid hit on each step and allow a second contact after a bounce. | Roll rain from a ledge onto a floor below. Check both contact heights and the uncovered gap between the surfaces. |
| Particle-Particle Collision Affector | Find nearby pairs using spatial bins. Resolve overlap at the sum of their radii, then exchange normal impulses for approaching pairs only. | Pack thousands of glazed seeds inside the boundary. Inspect a pileup for displaced neighbors, count the active bodies and match visible size to collision radius. |
| Rigid Body Collision Affector | Resolve contact relative to the velocity of the body at the hit point, including its rotation. Add its motion back to the outgoing particle. | Sweep a paddle through floating foil. Its fast tip throws flakes further than its hinge. Check that still foil beyond reach stays still. |
| Image Affector | Map the image into scene coordinates. Use selected pixels as targets or repellers and keep a stable target per particle while the image holds. | Coax a portrait out of charcoal dust. Leave the eye whites open and check that features stay aligned as the image scales. |
| Primitive Affector | Drive distance to a sphere, cylinder or other analytic surface toward zero, or push away along its normal. Ease the final approach. | Gather mica onto a hollow globe. The rim should densify and a cut through the center should reveal an empty core. |
| Primitive Collision Affector | Evaluate a named primitive in its own coordinates. Stop inward travel at contact, offset by particle radius and redirect the remainder of the step. | Split a stream over a polished ball. Both shoulders should shed material and the space directly below should briefly stay clear. |
| Procedural Affector | Recompute distance and normals from the evolving procedural form each step. Use the local surface speed when resolving motion near the skin. | Grow frost over an inflating coral. Watch a newly opened channel admit grains while moving lobes push them aside. |

### Fluid methods

| Reference | Mechanism | Study and acceptance check |
| --- | --- | --- |
| Fluid FLIP Affector | Transfer particle momentum to a grid, solve pressure and add the sampled velocity change back to particles. Blend toward direct grid velocities to damp chatter. | Throw a foaming breaker through a narrow pass. Keep a continuous rolling body under its detached spray. Check for energy gain after forcing stops. |
| Fluid MPM Affector | For flowing water, transfer mass and local velocity gradients through a grid with MLS-MPM. Resolve wall contact before updating the material points. | Pour a clear sheet over a sill into a still basin. Watch the broad crest flatten and check the resting fill level for loss. |
| Fluid SPH Affector | Estimate density from neighbors within a smoothing radius. Use pressure to relieve crowding and viscosity to damp relative sliding. | Let a train of ink drops meet in a shallow trough. Contact should spread along the train without the center collapsing into a single speck. |

### Weights

| Reference | Mechanism | Study and acceptance check |
| --- | --- | --- |
| Attribute Weight | Remap age, speed or another particle attribute through a soft interval. Multiply only the intended force by the result. | Let sparks coast straight at birth and curl as they cool. Particles of different ages in the same place should diverge. |
| Mesh Attribute Weight | Sample a painted mesh channel at the closest surface point. Interpolate across triangle corners and keep the sample attached to the asset. | Let only gilded areas shed dust. Rotate the sculpture and verify that active patches move with the gold. |
| Noise Weight | Map continuous spatial noise to a bounded gain. Drift the pattern slowly relative to the main motion so neighboring particles share the response. | Cut islands of movement into a field of graphite grains. Freeze time and look for connected patches with quiet gaps. |
| Primitive Weight | Use the distance to a transformed primitive to feather a gain from full strength to zero. Invert it to protect the interior. | Pass an invisible lens through drifting dust. Only grains inside its reach should turn and the edge should leave no hard seam. |

## A practical first pass

1. **Block in the silhouette.** Reserve one quiet area in the aperture, one dominant mass and a smaller counter-movement. Freeze the source, camera and seed during comparison.
2. **Set scale before detail.** Start a broad curl with an eddy diameter of roughly a third of the object. Use a second octave at about a quarter of the first amplitude. Lower frequency if neighboring marks tear apart.
3. **Check time.** For a bent strand, begin with a retained path of a quarter to half a turn. Tune duration independently of width. For an impact, inspect the step before, during and after contact. Look for separation and a change in normal velocity.
4. **Light the form.** Try a broad key above one side, restrained fill and a dark return edge. Preserve shadow gaps between bundles. A smooth matte material is a useful first read before adding metal, translucent tips or bloom.
5. **Run a removal test.** Disable only the named mechanism. If the preview still tells the same story, strengthen the effect or remove the claim. Save the actual particle count, chosen geometry source and any approximation with the study.
