<div align="center">

[English](../../README.md) · [Français](../fr/README.md) · [Español](../es/README.md) · **Português** · [Deutsch](../de/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [简体中文](../zh/README.md)

</div>

# O porto das guildas

Transformamos uma ilustração em um porto que você pode explorar. Com o mesmo projeto do Unity, você pode transformar **uma imagem ou ideia sua em uma cena jogável**. Descreva o que imaginou com suas palavras. Um assistente de programação cria a cena com você.

**[Jogar no Mac](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest/download/Harbor-of-the-Guilds-Mac.zip)** · **[Jogar no Windows](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest/download/Harbor-of-the-Guilds-Windows.zip)** · **[Criar uma cena](#crie-a-sua-cena)**

<table>
<tr>
<td width="50%"><img src="../Images/briefing.jpg" alt="Referência: a ilustração original, com Maëlle correndo em direção ao navio"></td>
<td width="50%"><img src="../Images/meme-angle-pt.jpg" alt="O jogo no Unity: Maëlle corre pelo cais, do mesmo ângulo e com a mesma interface"></td>
</tr>
</table>

*A ilustração original e a mesma vista no Unity.* Na [demo 1.1](https://github.com/Anashel-RPG/le-port-des-guildes/releases/tag/v1.1), você encontra os telhados curvos, os novos lampiões e o castelo no alto da falésia que aparecem na imagem.

## Jogue a demo

Descompacte o jogo e abra **The Harbor of the Guilds**. Escolha seu idioma e pressione **Enter**. Você pode jogar sem instalar o Unity nem usar um assistente de IA.

Clique perto do navio para correr. No guincho, pressione <kbd>E</kbd> para abrir a vela. O objetivo passa então de 2/3 para 3/3.

<details>
<summary>Controles, primeira execução e limites da demo</summary>

O jogo abre em tela cheia. Para sair, pressione **Cmd + Q** no Mac ou **Alt + F4** no Windows. Na primeira vez, o computador pode mostrar um aviso sobre o desenvolvedor. Testamos a versão para Mac. Falta testar a versão para Windows em um PC.

Os retratos de Bram e Lise, as barras de vida e o nível 12 vêm da ilustração. Os valores são fixos. Maëlle explora o cais sozinha.

| Espaço | Ação |
|:---|:---|
| <kbd>1</kbd> Martelo | Construir |
| <kbd>2</kbd> Bota | Abrir o guarda-roupa |
| <kbd>3</kbd> Corda | Ir ao guincho |
| <kbd>4</kbd> Tábuas | Ver os detalhes do porto |
| <kbd>5</kbd> Vela | Ir ao guincho e içar a vela, ou baixá-la |
| <kbd>6</kbd> Apito | Desligar ou ligar o som |
| <kbd>7</kbd> Maçã | Ver o mercado |
| <kbd>8</kbd> Cavalo | Ver a baía |

**Mouse e teclado**

| Tecla | Ação |
|:---|:---|
| Clique, setas, <kbd>W</kbd> <kbd>A</kbd> <kbd>S</kbd> <kbd>D</kbd> ou <kbd>Z</kbd> <kbd>Q</kbd> <kbd>S</kbd> <kbd>D</kbd> | Mover-se. <kbd>Shift</kbd> faz correr. |
| Clique direito e roda | Girar a câmera e mudar a distância |
| <kbd>E</kbd> | Usar o guincho |
| <kbd>G</kbd> | Abrir o guarda-roupa |
| <kbd>B</kbd> | Entre no modo de construção e clique para colocar um caixote |
| <kbd>V</kbd> | Ver pelos olhos de Maëlle |
| <kbd>L</kbd> e <kbd>P</kbd> | Passar ao pôr do sol, fazer chover |
| <kbd>F2</kbd> e <kbd>F6</kbd> | Percorrer as vistas do porto e os seus detalhes |
| <kbd>M</kbd> | Ativar ou desativar o som |
| <kbd>T</kbd> | Volte ao título durante o passeio. No guarda-roupa, troque de roupa. |
| <kbd>Esc</kbd> | Voltar a caminhar |

</details>

## Crie a sua cena

Na demo, a porta ao lado dos tomates está fechada. O que você colocaria atrás dela?

<img src="../Images/porte.jpg" width="480" alt="Uma porta de madeira entre uma banca de frutas e uma de cerâmica">

1. [Baixe o projeto editável do Unity](https://github.com/Anashel-RPG/le-port-des-guildes/archive/refs/heads/main.zip) e descompacte o arquivo. Ele inclui os arquivos de origem e as instruções para seu assistente.
2. Abra a pasta **le-port-des-guildes-main** no **Codex** ou no **Claude Code**. Diga **Olá** no seu idioma. O assistente verifica seu computador e ajuda a configurar o Unity. Você não precisa saber programar.
3. Anexe uma imagem, descreva sua ideia ou experimente o pedido abaixo.

> Construa a casa do barqueiro atrás da porta ao lado dos tomates. Quero entrar, acender um lampião e sair de novo. Quero ver a luz na janela quando voltar ao cais.

Você aprova o **plano**, testa a **maquete jogável** e compara a **cena pronta** com sua referência. Depois da sua aprovação final, o assistente verifica o porto original e entrega uma cópia jogável. [Veja o pedido completo](start.txt).

<details>
<summary>O que você precisa para criar uma cena</summary>

Use um Mac ou um PC com Windows. Reserve cerca de 20 GB para instalar o Unity. O assistente usa o Unity em segundo plano. Você entra na sua conta do Unity e aceita os termos. Certas tarefas de modelagem também exigem o Blender.

O assistente trabalha em uma cena separada. O Git ignora o diário local em `Atelier/Essais` e acompanha as cenas em `Jeu/Projet/Assets/MonJeu`. Confira essas cenas antes de publicar sua cópia.

</details>

## Como construímos o porto

Construímos o porto com a Astra no Codex. O Claude criou a interface do jogo. O livro ilustrado mostra o caminho da primeira imagem ao cais jogável, com os testes, os erros e os custos.

**[Livro em inglês](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest/download/The-Harbor-of-the-Guilds.pdf)** · **[Livro em francês](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest/download/Le-port-des-guildes.pdf)** · PDF com 39 páginas em cada idioma

<details>
<summary>Outras vistas do porto</summary>

<table>
<tr>
<td width="50%"><img src="../Images/port.jpg" alt="O cais, o mercado, a cidadela e o navio vistos do mar"><br>O cais acompanha o mercado até o navio e o seu guindaste.</td>
<td width="50%"><img src="../Images/maelle.jpg" alt="Retrato de Maëlle de armadura diante do mercado"><br>Maëlle muda de roupa, de penteado e de joias.</td>
</tr>
<tr>
<td><img src="../Images/couchant.jpg" alt="Maëlle corre em direção ao navio ao pôr do sol"><br>Uma tecla leva você do dia ao pôr do sol.</td>
<td><img src="../Images/porte.jpg" alt="Uma porta de madeira entre uma banca de frutas e uma de cerâmica"><br>A casa do barqueiro ainda está por construir atrás desta porta.</td>
</tr>
</table>

</details>

## Explore o projeto

[Guia do código](code.md) · [Projeto do Unity](../../Jeu/Projet) · [Referências visuais](../../Atelier) · [Ferramentas de compilação](../../Outils) · [Instruções para o assistente](../../AGENTS.md)

O jogo começa em inglês e oferece oito idiomas. Os nomes das pastas e os comentários do código estão em francês. Você pode corrigir as traduções em [Langues.txt](../../Jeu/Projet/Assets/Resources/Langues.txt).

O [código usa a licença MIT](../../LICENSE). As [imagens, os modelos, as texturas e os sons usam a licença CC BY 4.0](../../LICENCE-ART.md).
