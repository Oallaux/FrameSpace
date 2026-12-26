# Ten studies　/　Benchmark 01

[Framespace-Benchmark.html](Framespace-Benchmark.html)　·　[Machine-readable prompts](baseline.json)　·　[How review works](../Review.md)　·　[Library](../)

Start with **05 · Breathing relief**. A few seconds of motion should tell you whether smoke belongs to the model. Follow a single puff as it leaves a ridge. If the cloud would look the same over a different sculpture, mark the miss even if you like the lighting.

## Repeat the experiment

1. Keep a dedicated test project with one painting, its aligned SVG, relief mesh and the same output settings. Confirm that the model and SVG have loaded. Record the Mac, project, Studio version, library commit, provider and review mode. For a missing input, leave that study unscored and note the reason.
2. In Studio 3.13 or later, use **Ask → Benchmark**. Pick a study and press **Send** without changing the words. It starts a new draft with a fixed variation. Save a pending design first. A successful new preview replaces it. Copying the text into an ordinary chat does not bind the variation. A fixed variation also cannot freeze model output, renderer changes or hardware timing.
3. Score the first proposal Studio presents. Watch the motion preview for 20 seconds. Check the study’s visible action and keep the warning or failure in your notes. A good still can hide a bad contact. When available, expand the review to compare the first render and the selected one.
4. Choose **Test the same edit**, then **Send** with Invent off. For every study use exactly the same follow-up.

> Keep the same composition and colors. Make it 20% slower.

The speed dial should decrease by a fifth, within its rounding precision. Check that the same composition, bodies, inputs, colors and motion paths survive. If the design changes completely, record a hard miss. Start the next study from Benchmark.

## Score two versions

Download the [blank scorecard](Framespace-Benchmark.html) using GitHub’s **Download raw file**, then open it in a browser. It works offline. Export each run to JSON. To compare a later release, import the previous run into A and enter your new scores in B. A different test protocol is kept separate. Only complete pairs contribute to the comparison.

| Criterion | What earns a high score |
| --- | --- |
| Intent | The exact subject, art direction, quantities and requested relationships are present. |
| Motion | Look for continuous movement, plausible contact and a deliberate pace throughout the preview. |
| Depth & material | For flat work, preserve flatness, ink, paper and clean space. For 3D, look for contact shadows, overlap and material response. |
| Edit fidelity | Only the intended timing changes. The identity of the work survives. |
| Visual quality | The result has a clear focal point, controlled color and enough detail to project at show size. |

**0** absent · **1** broken · **2** partial · **3** convincing · **4** show-ready. A complete study earns up to 20 points, for a maximum of 200. Count hard misses separately so a higher total cannot hide a lost capability. These are human judgments.

To measure the review loop itself, compare Off with Local only on one build with the local composer. To measure a release, leave the review mode constant and change just the build or library. For a variable provider, repeat the full run three times and compare median scores alongside the number of misses. Keep the first result from each trial.

## Prompts

### 01　Through glass

> Let slow, round glass lenses drift over my painting. Split the light into rainbows at their edges and keep the painting readable through the centers.

**Watch for**　Watch a painted edge bend inside a moving lens while the area beyond it stays registered.

**Hard miss**　A rainbow wash covers the entire painting.

Variation 2718

### 02　Counterbalance

> Balance a red circle, a black ring and a mustard triangle on warm ivory like a slow Bauhaus mobile. Keep the shapes flat and leave plenty of empty space.

**Watch for**　Check all three shapes, their weight, their colors and the space between them.

**Hard miss**　A busy pattern or a 3D object replaces the mobile.

Variation 3065

### 03　Wet paper

> Open a single indigo watercolor flower on pale paper. Let pigment collect along the petal edges as the center slowly unfolds.

**Watch for**　Look for one readable flower, soft translucent overlaps and darker wet rims.

**Hard miss**　Hard plastic petals, uniform glow or a tiled pattern.

Variation 3412

### 04　Silver rain

> Release silver particles from my SVG lines. Let each drop send a small ripple through the painting and refract the image as the rings cross.

**Watch for**　Watch several births on the drawing, then follow a drop to a growing, distorting ring.

**Hard miss**　Rain falls everywhere or the rings move independently of the drops.

Variation 3759

### 05　Breathing relief

> Make pale volumetric smoke rise from the contours of my 3D model. Curl it around the relief and light it from the left. Keep the painting visible.

**Watch for**　Watch a plume leave a ridge, turn around the model and pick up light on one side.

**Hard miss**　A rectangular cloud, a floating emitter or smoke passing through the model.

Variation 4106

### 06　Porcelain currents

> Pull 760 ivory porcelain tubes through a curl noise fluid field. Give them thick three-dimensional trails and soft shadows on a terracotta ground.

**Watch for**　Look for continuous rounded strands that turn, overlap, occlude one another and cast shadows.

**Hard miss**　Glowing dots, hairline streaks or a flat texture.

Variation 4453

### 07　Two currents

> Make two independent particle groups. Send 90 crimson ribbons around a figure eight and 420 tiny jade pearls into a vortex. Keep their motions distinct.

**Watch for**　Track a ribbon through the crossing and a pearl around its own center. Check both counts in the controls.

**Hard miss**　Both groups inherit one path, color, speed or shape.

Variation 4800

### 08　Copper chamber

> Set 4,096 copper spheres moving inside the painting. Make them collide with each other and bounce off my 3D model. Keep the outline readable.

**Watch for**　Check the population in the controls. Follow contacts along one edge of the model and between neighbors.

**Hard miss**　A handful of large bubbles or particles crossing the relief.

Variation 5147

### 09　Soft and solid

> Bounce three soft porcelain bodies and two rigid bronze bodies against my 3D model. Let the porcelain squash and recover while the bronze holds its shape.

**Watch for**　Count five bodies. Watch a hard contact followed by a visibly different recovery in the two materials.

**Hard miss**　All five respond alike, clip into the mesh or stay permanently flattened.

Variation 5494

### 10　Night tide

> Send a midnight Tidal breaker across my painting. Float two soft opal shells and one rigid bronze shell in it. Leave thin bioluminescent wakes and fine spray as the water retreats.

**Watch for**　Watch the wave carry three objects, then look for wakes aligned with their motion and foam on the return.

**Hard miss**　A moving noise sheet, fixed shells or glow unrelated to the water.

Variation 5841

## Extending the test set

Freeze the wording, order, follow-up, rubric and variation numbers in this version. Add new capabilities in a separate suite so a new library section cannot quietly change an old score. Keep one fresh, unscored prompt outside the set to check generalization.
