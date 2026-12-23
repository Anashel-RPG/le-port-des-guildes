# 了解代码

<p><img src="../Images/port.jpg" alt="从海上看到的公会之港" width="100%"></p>

这份指南写给想亲手修改港口的人。如果有助手帮忙，你可以跳过它，直接描述想要的改动。

[返回首页](README.md)

## 启动时搭建的场景

Unity 场景里只有少量物体。启动时，C# 脚本会搭建港口的大部分形体。因此，要改店面或大船，就修改脚本。贴图和着色器在 **Assets/Resources** 中。

脚本在 **Jeu/Projet/Assets** 中。尺寸以米为单位，只有面部和部分盔甲零件以毫米为单位。

## 在哪里修改

| 你想修改 | 打开 |
|:---|:---|
| 按键、摄像机和玩家动作 | PortTest.cs |
| 标题画面和进入港口的过程 | Ouverture.cs, Enseigne.cs |
| 点击移动和绕行 | Trajet.cs |
| 整个港口、海面、光线和雨 | Rade.cs |
| 集市和番茄旁的门 | Marche.cs |
| 集市的屋顶和提灯 | [ToitsEtLanternes.cs](../../Jeu/Projet/Assets/ToitsEtLanternes.cs), [Editor/FanalPrimeurs.cs](../../Jeu/Projet/Assets/Editor/FanalPrimeurs.cs) |
| 码头一侧的建筑正面和对面的街道 | Logis.cs, ContreQuai.cs |
| 城堡和悬崖 | Citadelle.cs, Corniche.cs |
| Maëlle 的身体、步态和面部 | Maelle.cs, Visage.cs |
| 发型 | Coiffure.cs, Coiffe.cs |
| 盔甲和披风 | Harnais.cs, PlastronGarde.cs, CapeGarde.cs |
| 游戏界面，包括地图、目标和底部工具栏 | Tableau.cs |
| 工具栏的操作和通往绞盘的路线 | Conduite.cs |
| 衣橱和其他面板 | Panneau.cs |
| 声音 | Sons.cs |
| 游戏文字及其翻译 | Langue.cs, Resources/Langues.txt |

## 在不破坏原版的情况下工作

**Assets/Depart/Quai.unity** 是参考场景。请保持原样，以便对比。用菜单 **Atelier → New quay variant** 创建你自己的场景，它会保存在 **Assets/MonJeu** 中。

两个场景共用同一套脚本。修改共用脚本后，也要试一下参考场景。每个 .meta 文件都要留在对应文件旁边，因为 Unity 靠它找到资源。

示例 [FeuDuQuai.cs](../../Atelier/Recettes/FeuDuQuai.cs) 展示了一条完整的小规则：灯笼随船帆的状态亮起。

## 添加或修改语言

**Resources/Langues.txt** 中每种语言占一列，fr 列用作键。添加新语言时，在这个文件里加一列，并在 Langue.cs 中加一项。标题和目标是图片，保存在 **Resources/Langues** 中。

## 检查项目

在 Unity 中关闭项目，然后在文件夹根目录运行这些命令。在 Windows 上，把 python3 换成 py -3。

| 命令 | 检查内容 |
|:---|:---|
| `python3 Outils/preparer.py` | 电脑的状态，不做任何改动 |
| `python3 Outils/atelier.py sources` | 项目文件是否齐全 |
| `python3 Outils/atelier.py verifier` | Unity 中的两个场景 |
| `python3 Outils/atelier.py broche` | 宝石的渲染效果 |

修改形体后如何重新计算阴影，请看 [Blender 说明](../../Outils/BLENDER.md)。

## 制作应用程序

运行 `python3 Outils/atelier.py construire --scene Assets/MonJeu/Atelier.unity --lancer`。Unity 在后台工作，完成后游戏会自动打开。加上 `--pour windows` 或 `--pour mac` 可以选择平台。可以玩的副本在 Jeu/Sorties 中。
