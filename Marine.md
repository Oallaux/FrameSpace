# Light on a moving shell

**Tidal** · [Water studies](Water.md) · [Contact mechanics](Hulls.md)

Try an overhead wave with one floating porcelain form and one bronze neighbor. Let the water move the pair. The most revealing moment is often the reversal, when the foam slides one way and the two forms are still coasting the other way.

## Three starting points

| Scene | Adjust in Studio | Watch for |
| --- | --- | --- |
| **Milk glass and bronze** | Set Floating bodies to Mixed, Body count to 2, Soft in mixed to 1 and Finish to Porcelain & alloy. Try palette stops #101c29, #216775, #d38d51 and #fff1dc. Start with Sunlight .72, Key position −.58 and Foam .56. | A narrow reflection crosses the metal as it turns. Watch a crest pass over the pale elastic shell. A thin band darkens and picks up color where the water meets its side. |
| **Light under the surface** | Use Opal and a deep blue-green bed. Set Sunlight .34, Bioluminescence .62, Transmission .88 and Body density .82. Keep the wind low enough to leave a patch of quiet water. | Track the moving bright folds over the submerged part of the form. Compare the opal color at the center with its grazing edge. Turn down Bioluminescence to distinguish a refracted highlight from glowing foam. |
| **Moving shadow** | Choose faceted alloy and a pale ground. Move Key position from −.8 to .65 while keeping body count, fill and speed fixed. | Follow the shadow on the bed as the key changes sides. A flat facet catches the light in a single plane. The cast shadow thins and breaks up across the wave. |

For a painting, set Ground to Painting and turn on Model collision. Check the geometry label in the draft. A stationary ridge should occlude any part of a shell that passes behind it. Narrow streaks of spray can still pass in front of the same ridge.

## Where the depth comes from

1. **Shape.** Each frame uses the same deformed triangles for the overhead camera and the directional light. The camera first draws the registered relief into its depth buffer. Each nearer triangle writes its depth, normal and finish. Mixed finishes use the soft or rigid assignment carried by each actual body.
2. **Waterline.** Liquid rays stop at the nearest solid. A separate spray test uses the same depth map. The reconstructed height around the shell influences the wet sheen. A second sample along the refracted ray shortens the optical path near submerged surfaces.
3. **Shadows.** The light sees the mesh at an angle set by Sunlight and Key position. Depth comparisons at the shell, water and bed produce distinct shadows. The filter widens with distance from the caster.
4. **Light.** Water normals along neighboring rays estimate how much a transmitted beam converges. Fast changes create moving caustic highlights. The alloy reflects a studio key and local water. Opal uses a grazing color shift. The porcelain glaze picks up a small amount of the fourth palette color.

## Limits

The camera sees the nearest layer from above. Reflections are short, screen-space estimates. A reflected object outside the picture can disappear. The light does not trace multiple internal bounces or solve spectral transport. The wet band is an estimate from the current height and local light, without a persistent film attached to the material. Faint leakage at a spray particle's edge and subpixel flicker at steep silhouettes are possible.
