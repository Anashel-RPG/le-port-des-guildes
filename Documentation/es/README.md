<div align="center">

[English](../../README.md) · [Français](../fr/README.md) · **Español** · [Português](../pt/README.md) · [Deutsch](../de/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [简体中文](../zh/README.md)

<p><img src="../Images/banniere-es.jpg" alt="El puerto de los gremios, un puerto medieval para explorar y el comienzo de tu propio juego" width="100%"></p>

**[Empezar](#empezar)** · **[Crea tu escena](#crea-tu-escena)** · **[Jugar](#jugar)** · **[El libro](#el-libro)** · **[Entender el código](code.md)**

</div>

El puerto de los gremios es un pequeño juego de Unity creado con la IA Astra. Claude añadió la interfaz del juego. Puedes pasear por él y luego usarlo para crear tu propia escena jugable con Claude o Astra. No necesitas saber programar.

## De la referencia al juego

El proyecto partió de la ilustración de la izquierda. A la derecha ves el mismo ángulo en el juego.

<table>
<tr>
<td width="50%"><img src="../Images/briefing.jpg" alt="Referencia: la ilustración original, con Maëlle corriendo hacia el barco"></td>
<td width="50%"><img src="../Images/meme-angle-es.jpg" alt="El juego en Unity: Maëlle corre por el muelle, desde el mismo ángulo y con la misma interfaz"></td>
</tr>
</table>

La imagen de la derecha es una captura de Unity. Solo le añadimos la etiqueta. La cámara se colocó para repetir el encuadre de la ilustración. La interfaz reproduce la de la referencia, en el mismo lugar y con el mismo tamaño. Bram y Lise tienen ahí su retrato, pero todavía no están en el muelle. Tampoco está la multitud. En las dos imágenes, los textos están en francés.

## Empezar

1. Descarga el proyecto con **Code → Download ZIP** y descomprímelo en una carpeta tuya.
2. Abre esa carpeta en Claude Code o en Astra.
3. Escribe «Hola».

<p><img src="../Images/allo-es.jpg" alt="Ejemplo de una primera conversación. Escribes Hola y tu asistente te propone un paseo, una escena a partir de tu idea o la casa del barquero." width="100%"></p>

Puedes escribir en tu idioma. Tu asistente revisa tu computadora y te ayuda a instalar Unity si falta. Su respuesta puede variar un poco respecto a este ejemplo.

> [!NOTE]
> Necesitas un Mac o un PC, unos 20 GB libres para instalar Unity y una cuenta de Unity. La licencia Unity Personal es gratuita para quienes cumplen los requisitos.

## Crea tu escena

Describes tu idea una vez y puedes adjuntar una imagen. Tu asistente se detiene tres veces para pedir tu aprobación. Al final te entrega una copia jugable.

| 1. El plano | 2. La maqueta | 3. El acabado |
|:---|:---|:---|
| Ves el lugar y el recorrido antes de la construcción. | Pruebas la escena en Unity. | Comparas la luz y los materiales con tu referencia. |

Claude y Astra llevan el mismo diario, así que puedes empezar con uno y continuar con el otro. Para una petición más detallada, pega el texto de [start.txt](start.txt).

## En el puerto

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

## Jugar

1. Instala **Unity 6000.7.1f1** y activa tu licencia. Añade la carpeta **Jeu/Projet** en Unity Hub. Espera a que termine la importación.
2. Abre **Assets/Depart/Quai.unity**. Haz clic en Play. Elige tu idioma debajo del título y pulsa Intro. El juego empieza en inglés y recuerda tu elección.
3. Haz clic cerca del barco para correr. En el cabrestante, pulsa <kbd>E</kbd> para desplegar la vela. El objetivo pasa entonces de 2/3 a 3/3.

La barra inferior responde al clic y a las teclas <kbd>1</kbd> a <kbd>8</kbd>.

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

Los demás controles usan el ratón y el teclado.

| Tecla | Acción |
|:---|:---|
| Clic, flechas, <kbd>W</kbd> <kbd>A</kbd> <kbd>S</kbd> <kbd>D</kbd> o <kbd>Z</kbd> <kbd>Q</kbd> <kbd>S</kbd> <kbd>D</kbd> | Moverse. <kbd>Mayús</kbd> hace correr. |
| Clic derecho y rueda | Girar la cámara y cambiar la distancia |
| <kbd>E</kbd> | Usar el cabrestante |
| <kbd>G</kbd> | Abrir el vestuario |
| <kbd>B</kbd> | Colocar una caja |
| <kbd>V</kbd> | Ver con los ojos de Maëlle |
| <kbd>L</kbd> y <kbd>P</kbd> | Pasar al atardecer, hacer llover |
| <kbd>F2</kbd> y <kbd>F6</kbd> | Recorrer las vistas del puerto y sus detalles |
| <kbd>M</kbd> | Quitar el sonido |
| <kbd>T</kbd> | Volver al título y cambiar de idioma |
| <kbd>Échap</kbd> | Volver a caminar |

**Assets/MonJeu/Atelier.unity** es una variante para modificar. El menú **Atelier → New quay variant** crea otras.

## El libro

Un libro de 39 páginas cuenta cómo se hizo el puerto, desde la primera imagen hasta el juego. Está en francés. Descárgalo con [la última versión](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest).

## Contenido de la carpeta

| Carpeta | Qué encontrarás |
|:---|:---|
| [Jeu/Projet](../../Jeu/Projet) | El proyecto de Unity, con dos escenas, los scripts y los recursos |
| [Atelier](../../Atelier) | Las imágenes de referencia, las ilustraciones y una receta de farol |
| [Documentation](..) | La guía del código, las páginas traducidas y las imágenes de esta página |
| [Outils](../../Outils) | La revisión de la computadora, la instalación de Unity, los controles y el diario |
| [AGENTS.md](../../AGENTS.md) y [.agents](../../.agents) | Las instrucciones y el método de trabajo del asistente |
| [CLAUDE.md](../../CLAUDE.md) y [.claude](../../.claude) | El acceso de Claude a las mismas instrucciones |

> [!IMPORTANT]
> Tu diario y tus pruebas quedan en Atelier/Essais, que Git ignora. Tus escenas están en Jeu/Projet/Assets/MonJeu. Git las sigue, y serán visibles si publicas tu copia del repositorio.

## Límites conocidos

Las barras de vida y el nivel 12 vienen de la ilustración. No cambian durante la partida.

El proyecto se compiló en Mac con Unity 6000.7.1f1. Falta comprobar la compilación en Windows de esta versión modificable.

Las traducciones las hizo una IA. La versión en inglés es la de referencia. El texto del juego se corrige en [Langues.txt](../../Jeu/Projet/Assets/Resources/Langues.txt). Los comentarios del código y los nombres de las carpetas están en francés.

## Licencia

El código tiene la [licencia MIT](../../LICENSE). Las imágenes, los modelos, las texturas y los sonidos tienen la licencia [Creative Commons Attribution 4.0](../../LICENCE-ART.md). Puedes usarlos para crear tu propio juego, incluso comercial.
