<div align="center">

[English](../../README.md) · [Français](../fr/README.md) · [Español](../es/README.md) · [Português](../pt/README.md) · [Deutsch](../de/README.md) · [한국어](../ko/README.md) · <strong>日本語</strong> · [简体中文](../zh/README.md)

</div>

# ギルドの港

一枚の絵から、歩いて探索できる港を作りました。同じ Unity プロジェクトを使えば、<strong>自分の絵やアイデアを実際に遊べるシーンにできます</strong>。作りたいものを言葉で伝え、コーディングアシスタントと一緒に形にしましょう。

**[Mac で遊ぶ](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest/download/Harbor-of-the-Guilds-Mac.zip)<strong> · </strong>[Windows で遊ぶ](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest/download/Harbor-of-the-Guilds-Windows.zip)<strong> · </strong>[シーンを作る](#自分のシーンを作る)**

<table>
<tr>
<td width="50%"><img src="../Images/briefing.jpg" alt="原画：船に向かって走るMaëlleを描いた最初のイラスト"></td>
<td width="50%"><img src="../Images/meme-angle-ja.jpg" alt="Unityのゲーム画面：同じ角度と同じ表示で埠頭を走るMaëlle"></td>
</tr>
</table>

<em>最初の絵と、同じ角度から見た Unity の画面です。</em> [体験版 1.1](https://github.com/Anashel-RPG/le-port-des-guildes/releases/tag/v1.1) では、画面に写っている新しい屋根やランタン、崖の上の城を見られます。

## 体験版で遊ぶ

ファイルを解凍し、<strong>The Harbor of the Guilds</strong> を開きます。言語を選んで <strong>Enter</strong> キーを押してください。Unity をインストールしたり、AI アシスタントを使ったりせずに遊べます。

船の近くをクリックすると走ります。ウインチの前で <kbd>E</kbd> を押すと帆が広がり、目標が2/3から3/3に変わります。

<details>
<summary>操作方法、初回起動と体験版の範囲</summary>

ゲームは全画面で起動します。終了するには Mac では <strong>Cmd + Q</strong>、Windows では <strong>Alt + F4</strong> を押します。初回起動時に発行元についての警告が出る場合があります。Mac 版は動作を確認しました。Windows 版はまだ Windows PC で確認していません。

Bram と Liseの肖像、体力ゲージ、レベル 12 は元の絵に描かれていたものです。数値は変わりません。Maëlle は一人で波止場を歩きます。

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

<strong>マウスとキーボード</strong>

| キー | 動作 |
|:---|:---|
| クリック、矢印、<kbd>W</kbd> <kbd>A</kbd> <kbd>S</kbd> <kbd>D</kbd> または <kbd>Z</kbd> <kbd>Q</kbd> <kbd>S</kbd> <kbd>D</kbd> | 移動します。<kbd>Shift</kbd> で走ります。 |
| 右クリックとホイール | カメラを回し、距離を変える |
| <kbd>E</kbd> | ウインチを使う |
| <kbd>G</kbd> | 衣装を開く |
| <kbd>B</kbd> | 建築モードに切り替え、クリックして木箱を置く |
| <kbd>V</kbd> | Maëlleの目で見る |
| <kbd>L</kbd> と <kbd>P</kbd> | 夕暮れにする、雨を降らせる |
| <kbd>F2</kbd> と <kbd>F6</kbd> | 港の眺めと細部を順に見る |
| <kbd>M</kbd> | 音のオンとオフを切り替える |
| <kbd>T</kbd> | 散策中はタイトルに戻る。衣装画面では服を着替える |
| <kbd>Esc</kbd> | 歩行に戻る |

</details>

## 自分のシーンを作る

体験版ではトマトの隣の扉は閉まっています。その向こうにどんな場所を作りますか？

<img src="../Images/porte.jpg" width="480" alt="果物の屋台と陶器の屋台の間にある木の扉">

1. [編集用の Unity プロジェクトをダウンロード](https://github.com/Anashel-RPG/le-port-des-guildes/archive/refs/heads/main.zip)して解凍します。ソースファイルとアシスタント用の手順が入っています。
2. <strong>Codex</strong> または <strong>Claude Code</strong> で <strong>le-port-des-guildes-main</strong> フォルダーを開き、<strong>こんにちは</strong> と入力します。アシスタントがコンピューターの状態を確認し、Unity の設定を手伝います。自分でコードを書く必要はありません。
3. 画像を添付するか、アイデアを説明します。次の依頼から始めても構いません。

> トマトの隣の扉の奥に渡し守の家を作ってください。中に入ってランタンを灯し、外に戻れるようにしてください。波止場に戻ったとき、窓に明かりが見えるようにしたいです。

<strong>設計案</strong>を確認し、<strong>試作版</strong>で遊んでから、<strong>完成したシーン</strong>を参考画像と比べます。最後に承認すると、アシスタントが元の港を確認して、遊べるゲームを渡します。[依頼文の全文を読む](start.txt)

<details>
<summary>シーンの制作に必要なもの</summary>

Mac または Windows PC を使います。Unity の新規インストールには約 20 GB の空き容量が必要です。アシスタントがバックグラウンドで Unity を実行します。Unity へのログインと規約への同意は自分で行います。モデリングの内容によっては Blender も必要です。

アシスタントは別のシーンで作業します。Git は `Atelier/Essais` の作業記録を無視し、`Jeu/Projet/Assets/MonJeu` のシーンを追跡します。公開前にシーンの内容を確認してください。

</details>

## 港ができるまで

Codex で Astra と港を作り、Claude でゲームのインターフェースを追加しました。最初の一枚から遊べる波止場になるまでの試行錯誤と費用を、図版を交えて本にまとめました。

**[英語版を読む](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest/download/The-Harbor-of-the-Guilds.pdf)<strong> · </strong>[フランス語版を読む](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest/download/Le-port-des-guildes.pdf)** · 各 39 ページの PDF

<details>
<summary>港のほかの風景</summary>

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

</details>

## プロジェクトを見る

[コードガイド](code.md) · [Unity プロジェクト](../../Jeu/Projet) · [参考画像](../../Atelier) · [ビルドツール](../../Outils) · [アシスタントへの指示](../../AGENTS.md)

ゲームは英語で起動し、8 言語に対応しています。フォルダー名とコードのコメントはフランス語です。翻訳は [Langues.txt](../../Jeu/Projet/Assets/Resources/Langues.txt) で修正できます。

[コードは MIT ライセンス](../../LICENSE)、[画像、モデル、テクスチャ、音声は CC BY 4.0](../../LICENCE-ART.md) で公開しています。
