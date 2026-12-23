# Diagnosis before spending on an image

| Visible defect | Test that separates the causes | Likely fix | When to stop |
|---|---|---|---|
| Floating pot, threshold without depth | Profile of the contact in neutral light | Adjust the support, then the proximity occlusion | The foot of the pot touches the wood from two angles, without a halo |
| Dark window and flat wall | Switch to neutral light, read the normals and the cutout | Fix the recess and the bevel, then the material variation | Frame and glass can be read at playing distance |
| Gem too bright | Compare brooch, shoulders and rune at fixed exposure | Inspect the shared palette and the material parameter | Only the intended pieces change |
| Jaw too long or bun detached | Compare the profile and the nape as silhouettes, same perspective | Rework the volumes, then the strands | The expression and the outline hold in rotation |
| Stiff cape or sliding foot | Side view synchronized on two footfalls and a turn | Review phase, speed, attachment points and the cape's delay | The sole holds during the footfall and the cape clears the legs |
| Unstable texture or unreadable jewel | Same scene at real distance, without blur, moving camera | Review pattern frequency, filtering, intensity and focus | Stable reading at game size |

The harbor is partly generated at runtime. Look for the generator responsible. For a gem problem, follow the profile field in PortTest, then Parure.Gemmes and Joaillerie. The breastplate, the shoulders and the runes share a color. A change meant to be local requires a check of these three areas.

The characters' shadows depend on the geometry. If the geometry changes, check the order of the pieces, triangles, normals, units and the match with the calculation. Don't run Blender again for a simple color change. Compare the color images and the shadows under a fixed light.
