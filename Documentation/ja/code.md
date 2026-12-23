# コードを理解する

<p><img src="../Images/port.jpg" alt="海から見たギルドの港" width="100%"></p>

港を自分で変更したい人のための案内です。アシスタントと一緒なら、読まずに、変えたいことを言葉で伝えるだけでもかまいません。

[最初のページに戻る](README.md)

## 起動時に組み立てられるシーン

Unityのシーンに入っているオブジェクトは少しだけです。港の形のほとんどは、起動時にC#スクリプトが作ります。そのため、建物の正面や船を変えるときはスクリプトを編集します。テクスチャとシェーダーは **Assets/Resources** にあります。

スクリプトは **Jeu/Projet/Assets** にあります。寸法の単位はメートルで、顔と一部の鎧の部品だけがミリメートルです。

## どこを変更するか

| 変えたいもの | 開くファイル |
|:---|:---|
| キー、カメラ、プレイヤーの動作 | PortTest.cs |
| タイトル画面と港への到着 | Ouverture.cs, Enseigne.cs |
| クリックでの移動と回り道 | Trajet.cs |
| 港全体、海、光、雨 | Rade.cs |
| 市場とトマトのそばの扉 | Marche.cs |
| 市場の屋根とランタン | [ToitsEtLanternes.cs](../../Jeu/Projet/Assets/ToitsEtLanternes.cs), [Editor/FanalPrimeurs.cs](../../Jeu/Projet/Assets/Editor/FanalPrimeurs.cs) |
| 埠頭側の建物の正面と向かいの通り | Logis.cs, ContreQuai.cs |
| 城塞と崖 | Citadelle.cs, Corniche.cs |
| Maëlleの体、歩き方、顔 | Maelle.cs, Visage.cs |
| 髪型 | Coiffure.cs, Coiffe.cs |
| 鎧とマント | Harnais.cs, PlastronGarde.cs, CapeGarde.cs |
| 地図、目標、下のバーを含むゲーム画面の表示 | Tableau.cs |
| バーの動作とウインチまでの道筋 | Conduite.cs |
| 衣装とそのほかのパネル | Panneau.cs |
| 音 | Sons.cs |
| ゲーム内の文章と翻訳 | Langue.cs, Resources/Langues.txt |

## 元のシーンを守って作業する

**Assets/Depart/Quai.unity** は基準となるシーンです。比較できるように、変更しないでください。自分のシーンはメニューの **Atelier → New quay variant** で作ります。保存先は **Assets/MonJeu** です。

二つのシーンは同じスクリプトを使います。共通のスクリプトを変更したら、基準のシーンも試してください。.metaファイルは元のファイルの隣に置いておきます。Unityがリソースを見つけるために使います。

作例の [FeuDuQuai.cs](../../Atelier/Recettes/FeuDuQuai.cs) は、帆の状態で変わるランタンを使った、小さく完結したルールです。

## 言語を追加、修正する

**Resources/Langues.txt** には言語ごとに一列あります。fr列がキーです。新しい言語を加えるには、このファイルに列を足し、Langue.csに項目を加えます。タイトルと目標は画像で、**Resources/Langues** にあります。

## プロジェクトを点検する

Unityでプロジェクトを閉じ、フォルダーの最上位で次のコマンドを実行します。Windowsでは python3 を py -3 に置き換えます。

| コマンド | 確認する内容 |
|:---|:---|
| `python3 Outils/preparer.py` | パソコンの状態（何も変更しません） |
| `python3 Outils/atelier.py sources` | プロジェクトのファイルがそろっているか |
| `python3 Outils/atelier.py verifier` | Unityの二つのシーン |
| `python3 Outils/atelier.py broche` | 宝石の描画 |

形を変えたあとに影を計算し直す方法は、[Blenderの説明](../../Outils/BLENDER.md)にあります。

## アプリを作る

`python3 Outils/atelier.py construire --scene Assets/MonJeu/Atelier.unity --lancer` を実行します。Unityが裏側で作業し、終わるとゲームが開きます。プラットフォームを選ぶには `--pour windows` か `--pour mac` を付けます。遊べるコピーはJeu/Sortiesにできます。
