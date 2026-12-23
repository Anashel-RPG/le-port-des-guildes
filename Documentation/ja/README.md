<div align="center">

[English](../../README.md) · [Français](../fr/README.md) · [Español](../es/README.md) · [Português](../pt/README.md) · [Deutsch](../de/README.md) · [한국어](../ko/README.md) · **日本語** · [简体中文](../zh/README.md)

<p><img src="../Images/banniere-ja.jpg" alt="ギルドの港、歩いて楽しむ中世の港であり、自分のゲームの出発点" width="100%"></p>

**[遊ぶ](#遊ぶ)** · **[はじめる](#はじめる)** · **[自分のシーンを作る](#自分のシーンを作る)** · **[本](#本)** · **[コードを理解する](code.md)**

</div>

「ギルドの港」は、AIのAstraで作った小さなUnityゲームです。ゲーム画面の表示はClaudeが加えました。港を散歩したあと、ClaudeやAstraと一緒に、自分で遊べるシーンを作れます。プログラミングの知識は要りません。

<div align="center">

**[Macで遊ぶ](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest/download/Harbor-of-the-Guilds-Mac.zip)** · **[Windowsで遊ぶ](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest/download/Harbor-of-the-Guilds-Windows.zip)** · **[本を読む](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest/download/The-Harbor-of-the-Guilds.pdf)**

</div>

## 原画からゲームへ

このプロジェクトは左のイラストから始まりました。右は、同じ角度から見たゲームの画面です。

<table>
<tr>
<td width="50%"><img src="../Images/briefing.jpg" alt="原画：船に向かって走るMaëlleを描いた最初のイラスト"></td>
<td width="50%"><img src="../Images/meme-angle-ja.jpg" alt="Unityのゲーム画面：同じ角度と同じ表示で埠頭を走るMaëlle"></td>
</tr>
</table>

右の画像はUnityの画面をそのまま撮ったものです。加えたのはラベルだけです。カメラはイラストの構図に合わせて置きました。画面の表示も、原画と同じ位置と大きさにしています。BramとLiseは肖像だけで、まだ埠頭にはいません。人混みもまだありません。どちらの画像も文字はフランス語です。

## 本

最初の一枚からゲームになるまでの港づくりを語る、39ページの絵入りの本です。試したこと、見つかった欠点とその直し方がわかります。使ったトークン数と費用も載っています。

<p><a href="https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest/download/The-Harbor-of-the-Guilds.pdf"><img src="../Images/livre-en.jpg" alt="本の表紙と中の4ページ" width="100%"></a></p>

**[本をダウンロード](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest/download/The-Harbor-of-the-Guilds.pdf)**（PDF、38MB）。無料で、英語で書かれています。[フランス語版](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest/download/Le-port-des-guildes.pdf)もあります。

## はじめる

1. **Code → Download ZIP** でプロジェクトをダウンロードし、好きなフォルダーに展開します。
2. そのフォルダーをClaude CodeまたはAstraで開きます。
3. 「こんにちは」と入力します。

<p><img src="../Images/allo-ja.jpg" alt="最初のやり取りの例。こんにちはと入力すると、アシスタントが散歩、自分のアイデアから作るシーン、渡し守の家のどれかを提案します。" width="100%"></p>

ふだん使う言語で入力できます。実際の返事はこの例と少し違うことがあります。

### インストールされるもの

アシスタントがUnityをインストールし、裏側で動かします。**自分でUnityを開くことはありません。** 50Mb/s以上の回線なら30分以内に終わります。そのほとんどは、約5GBのダウンロードにかかる時間です。

| プログラム | 使いみち | あなたがすること |
|:---|:---|:---|
| Unity | ゲームを組み立てます。 | Unityアカウントを作ってサインインし、規約に同意します。 |
| Blender（必要なときだけ） | 新しい形を作るときに使います。 | インストールに同意します。あとはアシスタントが行います。 |

> [!NOTE]
> MacまたはPCと、約20GBの空き容量が必要です。Unity Personalライセンスは、条件を満たす人は無料です。Blenderは無料です。

## 自分のシーンを作る

アイデアの説明は一度だけで済みます。画像を添えてもかまいません。アシスタントは三回止まって確認を求めます。最後に、遊べるコピーを受け取れます。

| 1. 計画 | 2. 試作 | 3. 仕上げ |
|:---|:---|:---|
| 作り始める前に、場所と道筋を確かめます。 | アシスタントがゲームを開くので、シーンを試します。 | 光と素材を参考画像と見比べます。 |

ClaudeとAstraは同じ作業記録を使うので、片方で始めて、もう片方で続けられます。もっと詳しく頼むときは、[start.txt](start.txt) の文章を貼り付けてください。

## 港の風景

<table>
<tr>
<td width="50%"><img src="../Images/port.jpg" alt="海から見た埠頭、市場、城塞、船"><br>埠頭は市場に沿って、船とクレーンまで続きます。</td>
<td width="50%"><img src="../Images/maelle.jpg" alt="市場の前に立つ鎧姿のMaëlle"><br>Maëlleは服、髪型、装身具を替えられます。</td>
</tr>
<tr>
<td><img src="../Images/couchant.jpg" alt="夕暮れの中を船へ走るMaëlle"><br>キー一つで昼から夕暮れに変わります。</td>
<td><img src="../Images/porte.jpg" alt="果物の屋台と陶器の屋台の間にある木の扉"><br>この扉の奥に、これから渡し守の家を建てます。</td>
</tr>
</table>

## 遊ぶ

1. [Mac](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest/download/Harbor-of-the-Guilds-Mac.zip)版または[Windows](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest/download/Harbor-of-the-Guilds-Windows.zip)版のゲームをダウンロードし、ファイルを展開します。ほかにインストールするものはありません。
2. **The Harbor of the Guilds** を開きます。タイトルの下で言語を選び、Enterキーを押してください。ゲームは英語で始まり、選んだ言語を覚えます。
3. 船の近くをクリックすると走ります。ウインチの前で <kbd>E</kbd> を押すと帆が広がり、目標が2/3から3/3に変わります。

> [!NOTE]
> 有料の証明書がないため、初回はパソコンがゲームをブロックすることがあります。Macでは **システム設定 → プライバシーとセキュリティ** を開き、**このまま開く** を押します。Windowsでは **詳細情報** を押し、続けて **実行** を押します。

ゲームは全画面で開きます。終了するには、Macでは <kbd>Cmd</kbd> <kbd>Q</kbd>、Windowsでは <kbd>Alt</kbd> <kbd>F4</kbd> を押します。

下のバーは、クリックか <kbd>1</kbd> から <kbd>8</kbd> のキーで使います。

| 枠 | 動作 |
|:---|:---|
| <kbd>1</kbd> ハンマー | 建築する |
| <kbd>2</kbd> ブーツ | 衣装を開く |
| <kbd>3</kbd> ロープ | ウインチへ行く |
| <kbd>4</kbd> 板 | 港の細部を見る |
| <kbd>5</kbd> 帆 | ウインチへ行って帆を上げる、または下ろす |
| <kbd>6</kbd> 笛 | 音を消す、または出す |
| <kbd>7</kbd> りんご | 市場を見る |
| <kbd>8</kbd> 馬 | 入り江を見る |

そのほかの操作にはマウスとキーボードを使います。

| キー | 動作 |
|:---|:---|
| クリック、矢印、<kbd>W</kbd> <kbd>A</kbd> <kbd>S</kbd> <kbd>D</kbd> または <kbd>Z</kbd> <kbd>Q</kbd> <kbd>S</kbd> <kbd>D</kbd> | 移動します。<kbd>Shift</kbd> で走ります。 |
| 右クリックとホイール | カメラを回し、距離を変える |
| <kbd>E</kbd> | ウインチを使う |
| <kbd>G</kbd> | 衣装を開く |
| <kbd>B</kbd> | 木箱を置く |
| <kbd>V</kbd> | Maëlleの目で見る |
| <kbd>L</kbd> と <kbd>P</kbd> | 夕暮れにする、雨を降らせる |
| <kbd>F2</kbd> と <kbd>F6</kbd> | 港の眺めと細部を順に見る |
| <kbd>M</kbd> | 音を消す |
| <kbd>T</kbd> | タイトルに戻って言語を変える |
| <kbd>Échap</kbd> | 歩行に戻る |

## フォルダーの中身

| フォルダー | 入っているもの |
|:---|:---|
| [Jeu/Projet](../../Jeu/Projet) | 二つのシーン、スクリプト、リソースを含むUnityプロジェクト |
| [Atelier](../../Atelier) | 参考画像、イラスト、ランタンの作例 |
| [Documentation](..) | コードの案内、翻訳ページ、このページの画像 |
| [Outils](../../Outils) | パソコンの確認、Unityのインストール、プロジェクトの点検、作業記録 |
| [AGENTS.md](../../AGENTS.md) と [.agents](../../.agents) | アシスタントへの指示と作業の進め方 |
| [CLAUDE.md](../../CLAUDE.md) と [.claude](../../.claude) | Claudeが同じ指示を読むための入口 |

> [!IMPORTANT]
> 作業記録と試作は、Gitが無視するAtelier/Essaisに残ります。自分のシーンはJeu/Projet/Assets/MonJeuにあります。こちらはGitの管理対象なので、リポジトリのコピーを公開すると見えるようになります。

## わかっている制限

体力バーとレベル12はイラストから取ったものです。ゲーム中は変わりません。

どちらの版もMacのUnity 6000.7.1f1でビルドしました。Mac版は動作を試しました。Windows版は、まだPCで試していません。

翻訳はAIによるもので、英語版が基準です。ゲーム内の文章は [Langues.txt](../../Jeu/Projet/Assets/Resources/Langues.txt) で直せます。コードのコメントとフォルダー名はフランス語です。

## ライセンス

コードは [MITライセンス](../../LICENSE)です。画像、モデル、テクスチャ、音は [Creative Commons Attribution 4.0](../../LICENCE-ART.md) ライセンスです。商用も含めて、自分のゲーム作りに使えます。
