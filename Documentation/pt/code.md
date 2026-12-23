# Entender o código

<p><img src="../Images/port.jpg" alt="O porto das guildas visto do mar" width="100%"></p>

Este guia é para quem quer modificar o porto por conta própria. Com um assistente, você pode dispensá-lo e simplesmente descrever a mudança que deseja.

[Voltar à página principal](README.md)

## Uma cena construída ao iniciar

A cena do Unity contém poucos objetos. Ao iniciar, os scripts C# constroem a maior parte dos volumes do porto. Por isso, para mudar uma fachada ou o navio, você modifica um script. As texturas e os shaders estão em **Assets/Resources**.

Os scripts estão em **Jeu/Projet/Assets**. As medidas são em metros, exceto o rosto e algumas peças da armadura, que são em milímetros.

## Onde fazer uma mudança

| Você quer mudar | Abra |
|:---|:---|
| As teclas, as câmeras e as ações do jogador | PortTest.cs |
| A tela de título e a chegada ao porto | Ouverture.cs, Enseigne.cs |
| O movimento por clique e os desvios | Trajet.cs |
| O conjunto do porto, o mar, a luz e a chuva | Rade.cs |
| O mercado e a porta dos tomates | Marche.cs |
| Os telhados e os lampiões do mercado | [ToitsEtLanternes.cs](../../Jeu/Projet/Assets/ToitsEtLanternes.cs), [Editor/FanalPrimeurs.cs](../../Jeu/Projet/Assets/Editor/FanalPrimeurs.cs) |
| As fachadas do cais e a rua em frente | Logis.cs, ContreQuai.cs |
| A cidadela e o seu penhasco | Citadelle.cs, Corniche.cs |
| O corpo, o andar e o rosto de Maëlle | Maelle.cs, Visage.cs |
| Os penteados | Coiffure.cs, Coiffe.cs |
| A armadura e a capa | Harnais.cs, PlastronGarde.cs, CapeGarde.cs |
| A interface do jogo, com o mapa, o objetivo e a barra de baixo | Tableau.cs |
| As ações da barra e o trajeto até o guincho | Conduite.cs |
| O guarda-roupa e os outros painéis | Panneau.cs |
| Os sons | Sons.cs |
| Os textos do jogo e as suas traduções | Langue.cs, Resources/Langues.txt |

## Trabalhar sem estragar o original

**Assets/Depart/Quai.unity** é a cena de referência. Mantenha-a intacta para poder comparar. Crie a sua com o menu **Atelier → New quay variant**. Ela será guardada em **Assets/MonJeu**.

As duas cenas compartilham os mesmos scripts. Depois de modificar um script comum, teste também a cena de referência. Mantenha cada arquivo .meta ao lado do seu arquivo, porque o Unity o usa para encontrar os recursos.

A receita [FeuDuQuai.cs](../../Atelier/Recettes/FeuDuQuai.cs) mostra uma pequena regra completa, com uma lanterna que depende da vela.

## Acrescentar ou corrigir um idioma

O arquivo **Resources/Langues.txt** tem uma coluna por idioma. A coluna fr serve de chave. Um novo idioma precisa de mais uma coluna nesse arquivo e de uma entrada em Langue.cs. O título e o objetivo são imagens guardadas em **Resources/Langues**.

## Verificar o projeto

Feche o projeto no Unity e execute estes comandos a partir da raiz da pasta. No Windows, troque python3 por py -3.

| Comando | O que ele verifica |
|:---|:---|
| `python3 Outils/preparer.py` | O estado do computador, sem modificar nada |
| `python3 Outils/atelier.py sources` | A presença dos arquivos do projeto |
| `python3 Outils/atelier.py verifier` | As duas cenas no Unity |
| `python3 Outils/atelier.py broche` | A aparência da gema |

A [ficha do Blender](../../Outils/BLENDER.md) explica como recalcular as sombras depois de uma mudança nos volumes.

## Criar um aplicativo

Execute `python3 Outils/atelier.py construire --scene Assets/MonJeu/Atelier.unity --lancer`. O Unity trabalha em segundo plano e depois o jogo se abre. Acrescente `--pour windows` ou `--pour mac` para escolher a plataforma. A cópia jogável fica em Jeu/Sorties.
