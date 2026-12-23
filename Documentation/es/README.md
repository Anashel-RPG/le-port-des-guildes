<div align="center">

[English](../../README.md) · [Français](../fr/README.md) · **Español** · [Português](../pt/README.md) · [Deutsch](../de/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [简体中文](../zh/README.md)

</div>

# El puerto de los gremios

Convertimos una ilustración en un puerto que puedes explorar. Con el mismo proyecto de Unity puedes transformar **tu propia imagen o idea en una escena jugable**. Describe lo que imaginas con tus palabras. Un asistente de programación crea la escena contigo.

**[Jugar en Mac](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest/download/Harbor-of-the-Guilds-Mac.zip)** · **[Jugar en Windows](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest/download/Harbor-of-the-Guilds-Windows.zip)** · **[Crear una escena](#crea-tu-escena)**

<table>
<tr>
<td width="50%"><img src="../Images/briefing.jpg" alt="Referencia: la ilustración original, con Maëlle corriendo hacia el barco"></td>
<td width="50%"><img src="../Images/meme-angle-es.jpg" alt="El juego en Unity: Maëlle corre por el muelle, desde el mismo ángulo y con la misma interfaz"></td>
</tr>
</table>

*La ilustración original y la misma vista en Unity.* La [demo 1.1](https://github.com/Anashel-RPG/le-port-des-guildes/releases/tag/v1.1) incluye los tejados curvos, los nuevos faroles y el castillo sobre el acantilado que ves aquí.

## Juega a la demo

Descomprime el juego y abre **The Harbor of the Guilds**. Elige tu idioma y pulsa **Intro**. Puedes jugar sin instalar Unity y sin un asistente de IA.

Haz clic cerca del barco para correr. En el cabrestante, pulsa <kbd>E</kbd> para desplegar la vela. El objetivo pasa entonces de 2/3 a 3/3.

<details>
<summary>Controles, primer inicio y límites de la demo</summary>

El juego se abre a pantalla completa. Para salir, pulsa **Cmd + Q** en Mac o **Alt + F4** en Windows. Al abrirlo por primera vez puede aparecer un aviso sobre el editor del juego. Hemos probado la versión para Mac. Falta probar la de Windows en un PC.

Los retratos de Bram y Lise, las barras de salud y el nivel 12 proceden de la ilustración. Los valores no cambian. Maëlle recorre el muelle sola.

| Casilla | Acción |
|:---|:---|
| <kbd>1</kbd> Martillo | Construir |
| <kbd>2</kbd> Bota | Abrir el vestuario |
| <kbd>3</kbd> Cuerda | Ir al cabrestante |
| <kbd>4</kbd> Tablones | Recorrer los detalles del puerto |
| <kbd>5</kbd> Vela | Ir al cabrestante e izar la vela, o arriarla |
| <kbd>6</kbd> Silbato | Quitar o activar el sonido |
| <kbd>7</kbd> Manzana | Ver el mercado |
| <kbd>8</kbd> Caballo | Ver la bahía |

**Ratón y teclado**

| Tecla | Acción |
|:---|:---|
| Clic, flechas, <kbd>W</kbd> <kbd>A</kbd> <kbd>S</kbd> <kbd>D</kbd> o <kbd>Z</kbd> <kbd>Q</kbd> <kbd>S</kbd> <kbd>D</kbd> | Moverse. <kbd>Mayús</kbd> hace correr. |
| Clic derecho y rueda | Girar la cámara y cambiar la distancia |
| <kbd>E</kbd> | Usar el cabrestante |
| <kbd>G</kbd> | Abrir el vestuario |
| <kbd>B</kbd> | Entra en el modo de construcción y haz clic para colocar una caja |
| <kbd>V</kbd> | Ver con los ojos de Maëlle |
| <kbd>L</kbd> y <kbd>P</kbd> | Pasar al atardecer, hacer llover |
| <kbd>F2</kbd> y <kbd>F6</kbd> | Recorrer las vistas del puerto y sus detalles |
| <kbd>M</kbd> | Activar o silenciar el sonido |
| <kbd>T</kbd> | Vuelve al título durante el paseo. En el vestuario, cambia de atuendo. |
| <kbd>Esc</kbd> | Volver a caminar |

</details>

## Crea tu escena

En la demo, la puerta junto a los tomates está cerrada. ¿Qué pondrías detrás?

<img src="../Images/porte.jpg" width="480" alt="Una puerta de madera entre un puesto de fruta y uno de cerámica">

1. [Descarga el proyecto editable de Unity](https://github.com/Anashel-RPG/le-port-des-guildes/archive/refs/heads/main.zip) y descomprímelo. Incluye los archivos fuente y las instrucciones para tu asistente.
2. Abre la carpeta **le-port-des-guildes-main** en **Codex** o **Claude Code**. Escribe **Hola** en tu idioma. El asistente revisa tu equipo y te ayuda a configurar Unity. No necesitas saber programar.
3. Adjunta una imagen, describe tu idea o prueba esta petición.

> Construye la casa del barquero detrás de la puerta junto a los tomates. Quiero entrar, encender un farol y volver a salir. Desde el muelle quiero ver la luz en la ventana.

Apruebas el **plano**, pruebas la **maqueta jugable** y comparas la **escena terminada** con tu referencia. Tras tu aprobación final, el asistente comprueba el puerto original y te entrega una copia jugable. [Ver la petición completa](start.txt).

<details>
<summary>Qué necesitas para crear una escena</summary>

Usa un Mac o un PC con Windows. Una instalación nueva de Unity requiere unos 20 GB libres. El asistente usa Unity en segundo plano. Tú inicias sesión en Unity y aceptas las condiciones. Algunos trabajos de modelado también requieren Blender.

El asistente trabaja en otra escena. Git ignora el diario local de `Atelier/Essais` y registra las escenas de `Jeu/Projet/Assets/MonJeu`. Revísalas antes de publicar tu copia.

</details>

## Cómo creamos el puerto

Creamos el puerto con Astra en Codex. Claude añadió la interfaz del juego. El libro ilustrado cuenta cómo pasamos de la primera imagen al muelle jugable y detalla las pruebas, los errores y los costes.

**[Libro en inglés](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest/download/The-Harbor-of-the-Guilds.pdf)** · **[Libro en francés](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest/download/Le-port-des-guildes.pdf)** · PDF de 39 páginas por idioma

<details>
<summary>Más vistas del puerto</summary>

<table>
<tr>
<td width="50%"><img src="../Images/port.jpg" alt="El muelle, el mercado, la ciudadela y el barco vistos desde el mar"><br>El muelle bordea el mercado hasta el barco y su grúa.</td>
<td width="50%"><img src="../Images/maelle.jpg" alt="Retrato de Maëlle con armadura delante del mercado"><br>Maëlle cambia de ropa, de peinado y de joyas.</td>
</tr>
<tr>
<td><img src="../Images/couchant.jpg" alt="Maëlle corre hacia el barco al atardecer"><br>Una tecla te lleva del día al atardecer.</td>
<td><img src="../Images/porte.jpg" alt="Una puerta de madera entre un puesto de fruta y uno de cerámica"><br>La casa del barquero está por construir detrás de esta puerta.</td>
</tr>
</table>

</details>

## Explora el proyecto

[Guía del código](code.md) · [Proyecto de Unity](../../Jeu/Projet) · [Referencias visuales](../../Atelier) · [Herramientas de compilación](../../Outils) · [Instrucciones para el asistente](../../AGENTS.md)

El juego se inicia en inglés y está disponible en ocho idiomas. Los nombres de las carpetas y los comentarios del código están en francés. Puedes corregir las traducciones en [Langues.txt](../../Jeu/Projet/Assets/Resources/Langues.txt).

El [código se distribuye bajo la licencia MIT](../../LICENSE). Las [imágenes, modelos, texturas y sonidos usan la licencia CC BY 4.0](../../LICENCE-ART.md).
