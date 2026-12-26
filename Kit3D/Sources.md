# References and extensions

[3D collection](README.md)　·　[Part index](index.json)　·　[Instrument definitions](../instruments.json)　·　[Ten tests](construction.json)

All geometry in this collection is authored for Framespace. Studio builds the parts from local geometry routines. It can check GitHub for a signed catalog of recipes. It does not search model websites, download outside meshes or run code from an artist’s prompt.

## A reference shelf for new shapes

Use these collections to ask a concrete modeling question before adding a family. Their models and textures remain with their publishers.

| Reference | Question to bring back to the workshop |
| --- | --- |
| [Poly Haven · Models](https://polyhaven.com/models) | Which features of a real surface produce its characteristic shadow? Model the large forms first. Try simplifying the texture and checking the silhouette again. |
| [Smithsonian · Open Access Highlights](https://3d.si.edu/collections/openaccesshighlights/) | Look at an object from multiple angles. Which handle, opening, joint or asymmetry makes it recognizable after the color is removed? |
| [Quaternius · Modular Sci-Fi MegaKit](https://quaternius.com/packs/modularscifimegakit.html) | Where should two parts meet? Define a shared opening, floor height and pivot so a door can swing without leaving a gap in the wall. |
| [Quaternius · Downtown City MegaKit](https://quaternius.com/packs/downtowncitymegakit.html) | How many distinct silhouettes can a family of facade bays, roofs, corner pieces and street details produce? Reserve motion for a few readable signals. |
| [Khronos · glTF 2.0 specification](https://registry.khronos.org/glTF/specs/2.0/glTF-2.0.html) | Can another renderer read the indexed triangles, normals, UVs, color attributes and material assignments? Which behavior requires a Framespace-aware reader? |

For a proposed outside asset, document the creator, original item URL, file version, license and permitted uses for that specific file. Review redistribution, modification and attribution before including any mesh or texture. Save the source record with the study and track any geometry or material changes.

## How to add a study

**A new arrangement of existing parts** can use the installed renderer.

1. Build the arrangement in the [viewer](Framespace-Kit3D.html) or Studio. Pick a primary family and optionally a distinct second family. Verify both variant indices in [index.json](index.json). Family indices start at 1. A second family value of 0 leaves that slot empty. Variant indices start at 0.
2. Compare the result under a neutral key, a raking light and the final weather. Pause and turn the scene. Identify one feature that must stay anchored to the painting.
3. Record a unique study ID, title, short visual description, tags, four colors, speed, fixed variation, base and numeric controls. Use the study entries in the index as examples. Match control ranges to [instruments.json](../instruments.json).
4. Add the recipe to a new catalog edition through the project’s validation and signing process. Test offline startup and signed updates on a compatible Studio build. Keep previous IDs and menu ordering stable so earlier work reopens correctly.

**A new kind of part** needs a renderer update.

Begin with the smallest moving relationship. For a suspended bridge, one end of a cable stays at a tower while the deck sways. Build the anchor, span and flexible cable as separate elements. Test the joint without weather. Then vary span length, add detail and place the anchors on two distinct ridges in the artwork. This is a proposal for a future family.

- Define the rest geometry, material response, attachment points, pivot, axis, growth order and wind response. Give every rigid part a consistent transform across its vertices.
- Decide what needs simulated contact. Document scripted movement, spring response and any actual solver separately. Share the deformation between the camera and shadow passes.
- Append stable family and variant IDs. Include the artist’s everyday words, common synonyms and a few prompts that belong to another renderer. For example, a glass lens over the image belongs with [optics](../Shaders2D/Optics.md), while a free-standing arch of spectral glass belongs here.
- Test the family alone, in the second slot, on a sparse drawing and with an aligned 3D relief. Check for cropped peaks, floating anchors, missing shadows and repeated geometry. Record triangle counts and frame time at the intended output size on the Mac mini M4.
- Ship the implementation in Studio before relying on its recipes. Create a separate test for the new behavior and keep the existing ten construction prompts stable.

## What the GLB preserves

The collection viewer exports a glTF 2.0 binary file containing the **rest pose** of the assembled mesh. It groups triangles by material and includes positions, normals, UVs, linear vertex colors and approximate metallic and roughness values. One meter represents the full height of the artwork. This is a normalized working scale.

A standard viewer can inspect the static mesh. The file does not include baked animation clips, a skeleton, the project painting, live weather, lighting passes or a running simulation. Framespace also writes these custom vertex attributes for tools that understand its rig. Their definitions travel in the mesh’s `extras.framespace` record.

| Attribute | Components | Meaning |
| --- | --- | --- |
| `_FS_PIVOT` | XYZ | Rotation and growth origin in local meters |
| `_FS_AXIS` | XYZ | Rotation axis, normalized before use |
| `_FS_MOTION` | Four values | Sway amplitude in radians, spin and oscillation rates in radians per second, phase in radians |
| `_FS_GROWTH` | Two values | Reveal order from 0 to 1, wind displacement scale in meters |

A generic mesh editor may discard custom attributes. Preserve an original GLB and the Studio recipe if the work needs to stay editable.
