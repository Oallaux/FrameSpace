# Before the preview　/　Studio 3.13

[Ten studies](Benchmark/)　·　[Editing a draft](Shaders2D/Continuity.md)　·　[Instrument reference](instruments.json)　·　[Library](README.md)

**Ask** can now look at a rendered draft, try a constrained adjustment and compare the result with the strongest earlier pass. Open the summary below a new Foundry composition to see which pass won. When a later pass wins, open the first image in the summary to compare. **Apply & save** stays in your hands.

## Choose where the review happens

| Review setting | What happens after the first draft |
| --- | --- |
| Auto, local composer | Studio measures three frames on this Mac and tries supported corrections. |
| Codex · metrics | With ChatGPT enabled, the default sends the request, program, palette, available adjustments and aggregate measurements for feedback. Review images stay local. |
| Local only | Studio performs the review on this Mac, including when Codex composed the first draft. This setting affects the review step only. |
| Codex + frames | With ChatGPT enabled, approve **Share previews** to let Codex inspect three reduced frames and compare them with a revision. |
| Off | Show the initial draft without the review loop. Use this for a control run. |

The frame option can show the painting, artwork or text in a preview. It sends a 624 × 208 JPEG strip to OpenAI through the signed-in Codex session. A comparison sends two strips, previous first. Switch review mode, switch providers or close Studio to end frame sharing. The Mac sends up to three review requests in addition to composing. Phone requests use local review for eligible new designs.

## What each pass checks

1. Render the draft separately from the live output. Sample about 1, 2.1 and 3.2 seconds in. Compare the two intervals, visible detail, clipped whites, contrast, requested hues, pale ground and, when requested, the difference from the painting. Read the alloy color from its actual material control on mixed bodies so a warm sky cannot disguise a cool metal.
2. Match a specific problem to available controls. For a pale watercolor, restore the paper tone, render again, then try giving the petals more room if needed. For a nearly blank volume, test mass or rim light. A local correction can restore selected named colors. Explicit hex colors block those palette corrections.
3. For a model proposal, expose a short list of adjustable numeric settings. A pass can change up to three values on that list. Recompile the design and render it at the same times. Keep the program connections, variation, requested counts and physical modes fixed.
4. Retain the strongest accepted pass. A new blank frame, white clipping warning, stalled motion or newly missing requested hue can veto a candidate. Local or measurements-only changes need a reduced diagnostic penalty. A frame comparison can favor a stronger visual result when those checks are comparable. Declare any remaining warnings.
5. Stop after the original and at most two revisions. Stop earlier for repeats, no useful change, a failed revision or the feedback budget. The feedback budget is 42 seconds, with at most 21 seconds per model call. Rendering and initial composition also take time. If review becomes unavailable, keep a usable preview and report the fallback.

## What to judge yourself

A preview sample cannot establish whether 4,096 spheres collide correctly over time. Inspect object counts in the controls and watch several contacts in motion. Check emitted smoke from more than one part of the mesh. Test the final show at its intended resolution and frame rate. A rendering warning and a human score measure different things.

Review applies to newly invented, single Foundry compositions. A narrow edit, a named study, a restored draft or a playlist keeps its existing path. The process revises one proposal and does not train a model or rewrite the library. The signed study catalog stays on Edition 9.

