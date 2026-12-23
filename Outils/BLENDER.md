# Recalculating the small shadows

To play or to change a color, keep the two .bytes files provided. To change the character's geometry, work in a copy. The calculation measures proximity occlusion for each rigid piece. The shadows cast on the ground, the sun and the movement of the cape are still handled by Unity.

## Trial

1. Close this project in Unity. Open a terminal in the folder that contains README.md.
2. Use Unity 6000.7.1f1, Blender 5.2 and Python 3.10 or later. The command below uses the processor. The local check used Blender 5.2.2.
3. Start with four samples to check the whole process.

~~~sh
python3 Outils/atelier.py ombres --echantillons 4
~~~

The word ombres means shadows and echantillons means samples. On Windows, use py -3 for the Python command. The --unity and --blender options accept the full path of each executable in quotation marks. Hub and Blender installations in the usual places are detected on Mac and Windows.

## Reading the result

The editor calls Port.ReleverMaelle.ExporterGarde in a separate session. The script passes a new output folder. Blender opens an empty process for each calculation, without running scene scripts automatically. The pieces and the triangles are read in the order of the export.

| Outfit | Geometry | Occlusion | Check |
|---|---|---|---|
| Guard | Garde.bin | ReplisGarde.bytes | Garde.controle.json |
| Messenger | Maelle.bin | Replis.bytes | Maelle.controle.json |

The launcher checks the result against the receipt of the calculation. Each command creates a separate folder in Atelier/Essais. The four-sample output is for detecting an export error. To examine the shadows in detail, start again with more samples. The tool's default value is 96.

The game files stay intact. In a working copy, keep the reference version and install only the new compatible data in Jeu/Projet/Assets/Resources, keeping the .meta files. Launch it again and check both outfits, the outline of the face, the underside of the armor and the profile in fixed lighting. If the order or the number of vertices changes, redo the export and the calculation for the current geometry.
