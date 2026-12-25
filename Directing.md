# Directing a moving tide

**Studio 3.10**　·　[Lighting](Marine.md)　·　[Contact](Hulls.md)

A wave is easiest to read when it crosses something that stays put. Let a ridge divide the incoming sheet, then follow a single floating form as it slips into the returning flow. Give the brightest foam room to disappear between breaks.

## Two starting points in Ask

### Porcelain wake

> Send a Tidal breaker over the model in my painting. Float two soft porcelain shells and one rigid bronze shell through it. Leave a luminous wake and a little spray.

Look for **Tidal FLIP**, **3 mixed shells** and **3D model** in the draft. The stationary relief shapes the wave. The three added forms can cross that wave, displace it and turn in response. A depth map or outline gives a simpler obstacle. Check the geometry label before judging contact.

Try **Reverse the wind. Set body drive to 0%.** Watch the shells coast through the reversal. To test deformation, ask **Set flexibility to 85%** and follow a highlight along a soft edge.

### Moon pool

> Create a midnight FLIP sea with two rigid opal spheres. Light their wakes with bioluminescence. Set surface tension to 68%, sheet retention to 78% and spray to 34%.

Follow the dim side of an opal as it crosses a crest. Try **Lower surface tension and set spray to 12%**. Keep a patch of water dark enough that the returning wave has a visible edge.

## Change one behavior at a time

| In Ask | In Look | What to compare |
| --- | --- | --- |
| Raise surface tension | Liquid → Surface tension | How tightly the liquid gathers at a broken edge |
| Increase sheet retention | Liquid → Sheet retention | How far a thin tongue of water stretches before it breaks |
| Reduce spray | Liquid → Spray | Droplets above the crest compared with foam along it |
| Set body drive to zero | Contact bodies → Current | Water-driven drift as the wave reverses |
| Increase body density to 1.2 | Liquid → Body density | Where each shell sits relative to the waterline |
| Add one rigid shell | Contact bodies → Body count | The extra wake and the remaining space around the group |
| Switch to balanced quality | Liquid → Surf detail | Fine whitewater detail and the measured preview frame time |

## Which surface will Ask choose?

- **Tidal** handles breaking waves and overhead whitewater. It can carry one to eight rigid, elastic or mixed shells over a stationary bed. Fill, detail, aspect and the available space determine its initial water population.
- **Cinematic** handles a specified number of liquid samples, a circulating fountain, an orbit or a suspended drop. It can carry the same kinds of shells. An explicit FLIP request with a fixed sample count needs a choice between the two.
- **Classic** keeps earlier surface treatments available. Floating shells need Tidal or Cinematic. Both Tidal and moving shells require Auto or GPU compute.

The initial water count and moving shell count are independent. A request for three bodies leaves the water budget alone. Imported models remain fixed. The moving objects are Studio shells, with one shared set of body controls and a mixed option for porcelain and alloy.
