# Entender el código

<p><img src="../Images/port.jpg" alt="El puerto de los gremios visto desde el mar" width="100%"></p>

Esta guía es para quienes quieren modificar el puerto por su cuenta. Con un asistente puedes prescindir de ella y describir simplemente el cambio que quieres.

[Volver a la página principal](README.md)

## Una escena construida al arrancar

La escena de Unity contiene pocos objetos. Al arrancar, los scripts de C# construyen la mayoría de los volúmenes del puerto. Por eso, para cambiar una fachada o el barco, modificas un script. Las texturas y los shaders están en **Assets/Resources**.

Los scripts están en **Jeu/Projet/Assets**. Sus medidas están en metros, salvo el rostro y algunas piezas de la armadura, que están en milímetros.

## Dónde hacer un cambio

| Quieres cambiar | Abre |
|:---|:---|
| Las teclas, las cámaras y las acciones del jugador | PortTest.cs |
| La pantalla de título y la llegada al puerto | Ouverture.cs, Enseigne.cs |
| El movimiento con clic y los desvíos | Trajet.cs |
| El conjunto del puerto, el mar, la luz y la lluvia | Rade.cs |
| El mercado y la puerta de los tomates | Marche.cs |
| Los tejados y los faroles del mercado | [ToitsEtLanternes.cs](../../Jeu/Projet/Assets/ToitsEtLanternes.cs), [Editor/FanalPrimeurs.cs](../../Jeu/Projet/Assets/Editor/FanalPrimeurs.cs) |
| Las fachadas del muelle y la calle de enfrente | Logis.cs, ContreQuai.cs |
| La ciudadela y su acantilado | Citadelle.cs, Corniche.cs |
| El cuerpo, el andar y el rostro de Maëlle | Maelle.cs, Visage.cs |
| Los peinados | Coiffure.cs, Coiffe.cs |
| La armadura y la capa | Harnais.cs, PlastronGarde.cs, CapeGarde.cs |
| La interfaz del juego, con el mapa, el objetivo y la barra inferior | Tableau.cs |
| Las acciones de la barra y el camino al cabrestante | Conduite.cs |
| El vestuario y los demás paneles | Panneau.cs |
| Los sonidos | Sons.cs |
| Los textos del juego y sus traducciones | Langue.cs, Resources/Langues.txt |

## Trabajar sin dañar el original

**Assets/Depart/Quai.unity** es la escena de referencia. Consérvala intacta para poder comparar. Crea la tuya con el menú **Atelier → New quay variant**. Se guardará en **Assets/MonJeu**.

Las dos escenas comparten los mismos scripts. Después de modificar un script común, prueba también la escena de referencia. Conserva cada archivo .meta junto a su archivo, porque Unity lo usa para encontrar los recursos.

La receta [FeuDuQuai.cs](../../Atelier/Recettes/FeuDuQuai.cs) muestra una pequeña regla completa, con un farol que depende de la vela.

## Añadir o corregir un idioma

El archivo **Resources/Langues.txt** tiene una columna por idioma. La columna fr sirve de clave. Un idioma nuevo necesita una columna más en este archivo y una entrada en Langue.cs. El título y el objetivo son imágenes guardadas en **Resources/Langues**.

## Comprobar el proyecto

Cierra el proyecto en Unity y ejecuta estos comandos desde la raíz de la carpeta. En Windows, cambia python3 por py -3.

| Comando | Qué comprueba |
|:---|:---|
| `python3 Outils/preparer.py` | El estado de la computadora, sin modificar nada |
| `python3 Outils/atelier.py sources` | La presencia de los archivos del proyecto |
| `python3 Outils/atelier.py verifier` | Las dos escenas en Unity |
| `python3 Outils/atelier.py broche` | El aspecto de la gema |

La [ficha de Blender](../../Outils/BLENDER.md) explica cómo recalcular las sombras después de modificar los volúmenes.

## Crear una aplicación

Ejecuta `python3 Outils/atelier.py construire --scene Assets/MonJeu/Atelier.unity --lancer`. Unity trabaja en segundo plano y luego se abre el juego. Añade `--pour windows` o `--pour mac` para elegir la plataforma. La copia jugable queda en Jeu/Sorties.
