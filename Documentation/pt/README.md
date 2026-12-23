<div align="center">

[English](../../README.md) · [Français](../fr/README.md) · [Español](../es/README.md) · **Português** · [Deutsch](../de/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [简体中文](../zh/README.md)

<p><img src="../Images/banniere-pt.jpg" alt="O porto das guildas, um porto medieval para explorar e o começo do seu próprio jogo" width="100%"></p>

**[Começar](#começar)** · **[Crie a sua cena](#crie-a-sua-cena)** · **[Jogar](#jogar)** · **[O livro](#o-livro)** · **[Entender o código](code.md)**

</div>

O porto das guildas é um pequeno jogo Unity feito com a IA Astra. O Claude acrescentou a interface do jogo. Você pode passear por ele e depois usá-lo para criar a sua própria cena jogável com o Claude ou a Astra. Você não precisa saber programar.

## Da referência ao jogo

O projeto partiu da ilustração da esquerda. À direita, você vê o mesmo ângulo no jogo.

<table>
<tr>
<td width="50%"><img src="../Images/briefing.jpg" alt="Referência: a ilustração original, com Maëlle correndo em direção ao navio"></td>
<td width="50%"><img src="../Images/meme-angle-pt.jpg" alt="O jogo no Unity: Maëlle corre pelo cais, do mesmo ângulo e com a mesma interface"></td>
</tr>
</table>

A imagem da direita é uma captura do Unity. Só acrescentamos a etiqueta. A câmera foi posicionada para repetir o enquadramento da ilustração. A interface reproduz a da referência, no mesmo lugar e no mesmo tamanho. Bram e Lise têm ali o seu retrato, mas ainda não estão no cais. A multidão também não está. Nas duas imagens, os textos estão em francês.

## Começar

1. Baixe o projeto com **Code → Download ZIP** e descompacte-o em uma pasta sua.
2. Abra essa pasta no Claude Code ou na Astra.
3. Escreva “Olá”.

<p><img src="../Images/allo-pt.jpg" alt="Exemplo de uma primeira conversa. Você escreve Olá e o seu assistente propõe um passeio, uma cena a partir da sua ideia ou a casa do barqueiro." width="100%"></p>

Você pode escrever no seu idioma. O seu assistente verifica o computador e ajuda a instalar o Unity se ele faltar. A resposta pode variar um pouco em relação a este exemplo.

> [!NOTE]
> Você precisa de um Mac ou um PC, cerca de 20 GB livres para instalar o Unity e uma conta Unity. A licença Unity Personal é gratuita para quem atende aos requisitos.

## Crie a sua cena

Você descreve a sua ideia uma vez e pode anexar uma imagem. O seu assistente para três vezes para pedir a sua aprovação. No fim, ele entrega uma cópia jogável.

| 1. O plano | 2. A maquete | 3. O acabamento |
|:---|:---|:---|
| Você vê o lugar e o trajeto antes da construção. | Você experimenta a cena no Unity. | Você compara a luz e os materiais com a sua referência. |

O Claude e a Astra mantêm o mesmo diário, então você pode começar com um e continuar com o outro. Para um pedido mais detalhado, cole o texto de [start.txt](start.txt).

## No porto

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

## Jogar

1. Instale o **Unity 6000.7.1f1** e ative a sua licença. Adicione a pasta **Jeu/Projet** no Unity Hub. Espere o fim da importação.
2. Abra **Assets/Depart/Quai.unity**. Clique em Play. Escolha o seu idioma abaixo do título e pressione Enter. O jogo começa em inglês e lembra a sua escolha.
3. Clique perto do navio para correr. No guincho, pressione <kbd>E</kbd> para abrir a vela. O objetivo passa então de 2/3 para 3/3.

A barra de baixo responde ao clique e às teclas <kbd>1</kbd> a <kbd>8</kbd>.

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

Os outros comandos usam o mouse e o teclado.

| Tecla | Ação |
|:---|:---|
| Clique, setas, <kbd>W</kbd> <kbd>A</kbd> <kbd>S</kbd> <kbd>D</kbd> ou <kbd>Z</kbd> <kbd>Q</kbd> <kbd>S</kbd> <kbd>D</kbd> | Mover-se. <kbd>Shift</kbd> faz correr. |
| Clique direito e roda | Girar a câmera e mudar a distância |
| <kbd>E</kbd> | Usar o guincho |
| <kbd>G</kbd> | Abrir o guarda-roupa |
| <kbd>B</kbd> | Colocar um caixote |
| <kbd>V</kbd> | Ver pelos olhos de Maëlle |
| <kbd>L</kbd> e <kbd>P</kbd> | Passar ao pôr do sol, fazer chover |
| <kbd>F2</kbd> e <kbd>F6</kbd> | Percorrer as vistas do porto e os seus detalhes |
| <kbd>M</kbd> | Desligar o som |
| <kbd>T</kbd> | Voltar ao título e mudar de idioma |
| <kbd>Échap</kbd> | Voltar a caminhar |

**Assets/MonJeu/Atelier.unity** é uma variante para modificar. O menu **Atelier → New quay variant** cria outras.

## O livro

Um livro de 39 páginas conta como o porto foi feito, da primeira imagem ao jogo. Ele está em francês. Baixe-o com [a versão mais recente](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest).

## Conteúdo da pasta

| Pasta | O que você vai encontrar |
|:---|:---|
| [Jeu/Projet](../../Jeu/Projet) | O projeto Unity, com duas cenas, os scripts e os recursos |
| [Atelier](../../Atelier) | As imagens de referência, as ilustrações e uma receita de lanterna |
| [Documentation](..) | O guia do código, as páginas traduzidas e as imagens desta página |
| [Outils](../../Outils) | A verificação do computador, a instalação do Unity, os controles e o diário |
| [AGENTS.md](../../AGENTS.md) e [.agents](../../.agents) | As instruções e o método de trabalho do assistente |
| [CLAUDE.md](../../CLAUDE.md) e [.claude](../../.claude) | O acesso do Claude às mesmas instruções |

> [!IMPORTANT]
> O seu diário e os seus testes ficam em Atelier/Essais, que o Git ignora. As suas cenas estão em Jeu/Projet/Assets/MonJeu. O Git as acompanha, e elas ficarão visíveis se você publicar a sua cópia do repositório.

## Limites conhecidos

As barras de vida e o nível 12 vêm da ilustração. Eles não mudam durante a partida.

O projeto foi compilado no Mac com o Unity 6000.7.1f1. Falta verificar a compilação para Windows desta versão modificável.

As traduções foram feitas por uma IA. A versão em inglês é a referência. O texto do jogo pode ser corrigido em [Langues.txt](../../Jeu/Projet/Assets/Resources/Langues.txt). Os comentários do código e os nomes das pastas estão em francês.

## Licença

O código segue a [licença MIT](../../LICENSE). As imagens, os modelos, as texturas e os sons seguem a licença [Creative Commons Attribution 4.0](../../LICENCE-ART.md). Você pode usá-los para criar o seu próprio jogo, mesmo comercial.
