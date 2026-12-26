# Keep editing one look

The last successful preview is the working design. You can ask a question, close Ask, or change from local recipes to ChatGPT and keep refining it. After **Apply & save**, the active effect supplies the settings for your next revision. Studio previews a separate copy before changing the painting.

## Try a sequence

| Ask | What to check |
| --- | --- |
| Show me Alabaster Drift | Note the movement, four swatches and shape of the design. |
| Make it 20% slower | The speed dial moves down by one fifth of its current position. The shape and swatches stay fixed. |
| Set speed to 20% | The dial lands at 20% of its range, rounded to the nearest available tick. |
| Change only the accent to `#f15572` | The fourth Foundry swatch changes. The first three and the speed stay put. |
| Keep everything else and use `#071223 #284361 #e1ab71 #fff8dc` | The same structure now uses a midnight to ivory palette. |
| Set halo to 0.46 | The halo changes without replacing the tools or introducing another color grade. |
| Make the underlayer slower | On a look with a moving underlayer, the underlying light slows independently. |

Close Studio with a preview pending, reopen the same painting and ask for another color. Compare the speed, shapes, palette and underlayer with the previous preview. **Apply & save** creates an effect. **Undo** during the same session restores the previous look and playlist if the show has stayed unchanged.

## Editing a specific 2D pass

Ask “Which steps are we using?” for a numbered list of 2D Foundry passes and their inputs. “What colors are we using?” reads back the current swatches, and “What is the speed?” reports the dial position. These questions also work offline. On a design with a second pass that controls the visible pattern, ask “Set step 2 amount to 25%”. Repeat with “Step 2 angle to -18” to rotate that pass if its tool uses angle. The assistant preserves the input connections, all other passes and the effect’s seed. An invalid step or value leaves the last preview intact.

| Control | Range |
| --- | --- |
| Amount | 0 to 1, or 0% to 100% |
| Scale | 0.25 to 4 |
| Rate | −2 to 2 |
| Angle | −180° to 180°, entered as a number |

Individual tools can use a subset of these controls. For a 3D simulation, use its named physical controls.

## Choosing a starting point

- Say “slower” repeatedly for smaller and smaller movements. A plain “slower” moves the speed dial down by 35% of its current position. “A little slower” uses 15%. Direction is preserved on reversible controls.
- Use “current look” or “active look” to refer to the effect on the painting while a preview is pending. A manual switch or a changed inspector value can supersede a preview.
- To make something independent, turn on **Invent** or explicitly request a new look. A named library study also gives you a fresh starting point. **Another direction** can reuse the original brief while it is available in the conversation.
- **New chat** clears the pending draft for this painting and its conversation. Saved effects remain available. With no pending preview, a targeted instruction uses the active look.
- If a proposed revision would substitute an unrelated effect, the assistant can decline it and keep the last preview. Name the feature you want changed. Include an explicit replacement request for structural changes.

## How a revision works

Studio keeps the actual composition. It includes the ordered tools, their input connections, layer controls, palette, variation and movement. Common edits use the existing control definitions and produce a small change locally, even with ChatGPT enabled. A named stop changes one color. A foreground palette edit preserves a separately controlled underlayer. If the foreground has no editable colors or movement, a compatible underlying light can supply them. A percentage selects a position on the corresponding dial. Numeric control values use the control’s own units.

More complex requests can use the planner. It receives the applicable draft or active settings and recent in-session context. Its output goes through the composition compiler and preview before becoming the next draft. Questions, rejected instructions and failed renders leave the previous design available. The preview renders again from its settings. Particle positions and elapsed simulation time are transient.

## What stays on this Mac

Studio retains one pending single-look preview per painting in the local AskDrafts directory. The file holds a short effect title, look and underlayer identifiers, validated control values, optional Foundry steps and a fingerprint of the source composition. It is capped at 96 KiB. Prompts, conversation history, artwork, thumbnails, provider credentials and Apply or Undo permissions are excluded from that file. ChatGPT requests still follow the provider disclosure inside Ask.

On reopen, Studio matches the source painting and active composition, checks the installed tools and available controls, and compiles a new preview before issuing a fresh Apply action. An incompatible file is ignored. If local storage is unavailable, a new draft stays in the current session. Save important versions as effects.

Phone conversations are isolated by connection and stay in memory. A phone cannot restore a Mac draft. A playlist preview, chat history, earlier variations and Undo state are session-only. A new playlist preview replaces the pending single look.

## Regression test

Run `node Source/ContinuityTests.mjs` from the Studio source root. It uses a disposable directory, a simulated planner and a preview stub. It verifies exact composition controls through restart, questions, edits, device and project changes, Apply and Undo. It also exercises stale inputs, invalid files and a failed write. Visual quality and frame timing need a separate render on the target Mac.
