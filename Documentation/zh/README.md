<div align="center">

[English](../../README.md) · [Français](../fr/README.md) · [Español](../es/README.md) · [Português](../pt/README.md) · [Deutsch](../de/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · **简体中文**

<p><img src="../Images/banniere-zh.jpg" alt="公会之港，一座可以漫步的中世纪港口，也是你自己游戏的起点" width="100%"></p>

**[开始](#开始)** · **[创建你的场景](#创建你的场景)** · **[游玩](#游玩)** · **[书](#书)** · **[了解代码](code.md)**

</div>

《公会之港》是用 AI Astra 制作的一款 Unity 小游戏。游戏界面由 Claude 添加。你可以先在港口里走走，再和 Claude 或 Astra 一起，用它做出自己的可玩场景。你不需要会编程。

## 从原画到游戏

这个项目源自左边的插画。右边是游戏里同一角度的画面。

<table>
<tr>
<td width="50%"><img src="../Images/briefing.jpg" alt="原画：最初的插画，Maëlle 正跑向大船"></td>
<td width="50%"><img src="../Images/meme-angle-zh.jpg" alt="Unity 中的游戏：同样的角度和界面，Maëlle 在码头上奔跑"></td>
</tr>
</table>

右图是 Unity 的截图，我们只加了标签。摄像机按插画的构图摆放。界面的位置和大小都与原画一致。Bram 和 Lise 目前只有头像，还没有出现在码头上。人群也还没有。两张图里的文字都是法语。

## 开始

1. 用 **Code → Download ZIP** 下载项目，解压到你自己的文件夹。
2. 在 Claude Code 或 Astra 中打开这个文件夹。
3. 输入“你好”。

<p><img src="../Images/allo-zh.jpg" alt="第一次对话的示例。你输入你好，助手会提议散步、用你的想法做一个场景，或者打开摆渡人的家。" width="100%"></p>

你可以用自己的语言输入。助手会检查你的电脑，如果没有 Unity，会帮你安装。实际回答可能和示例略有不同。

> [!NOTE]
> 你需要一台 Mac 或 PC、约 20 GB 可用空间来安装 Unity，以及一个 Unity 账号。符合条件的人可以免费使用 Unity Personal 许可证。

## 创建你的场景

你只需描述一次想法，也可以附上图片。助手会停下三次，征得你的同意。最后，它会交给你一份可以玩的副本。

| 1. 方案 | 2. 试玩版 | 3. 完善 |
|:---|:---|:---|
| 动工之前，你先看到地点和路线。 | 你在 Unity 中试玩场景。 | 你把光线和材质与参考图对比。 |

Claude 和 Astra 使用同一份工作日志，所以你可以用其中一个开始，再用另一个继续。想提出更详细的要求，请粘贴 [start.txt](start.txt) 中的文字。

## 港口风光

<table>
<tr>
<td width="50%"><img src="../Images/port.jpg" alt="从海上看到的码头、集市、城堡和大船"><br>码头沿着集市一直通到大船和起重机。</td>
<td width="50%"><img src="../Images/maelle.jpg" alt="Maëlle 身穿盔甲站在集市前"><br>Maëlle 可以更换服装、发型和首饰。</td>
</tr>
<tr>
<td><img src="../Images/couchant.jpg" alt="日落时分，Maëlle 跑向大船"><br>按一个键，就能从白天切换到日落。</td>
<td><img src="../Images/porte.jpg" alt="水果摊和陶器摊之间的一扇木门"><br>门后的摆渡人之家，还等着你来建造。</td>
</tr>
</table>

## 游玩

1. 安装 **Unity 6000.7.1f1** 并激活许可证。在 Unity Hub 中添加 **Jeu/Projet** 文件夹，等待导入完成。
2. 打开 **Assets/Depart/Quai.unity**，点击 Play。在标题下方选择语言，然后按回车键。游戏默认以英语开始，并会记住你的选择。
3. 点击大船附近即可跑过去。在绞盘旁按 <kbd>E</kbd> 展开船帆，目标会从 2/3 变成 3/3。

底部的工具栏可以点击，也可以用 <kbd>1</kbd> 到 <kbd>8</kbd> 键操作。

| 格子 | 操作 |
|:---|:---|
| <kbd>1</kbd> 锤子 | 建造 |
| <kbd>2</kbd> 靴子 | 打开衣橱 |
| <kbd>3</kbd> 绳索 | 前往绞盘 |
| <kbd>4</kbd> 木板 | 参观港口细节 |
| <kbd>5</kbd> 船帆 | 前往绞盘升帆，或降帆 |
| <kbd>6</kbd> 哨子 | 关闭或打开声音 |
| <kbd>7</kbd> 苹果 | 查看集市 |
| <kbd>8</kbd> 马 | 查看海湾 |

其他操作使用鼠标和键盘。

| 按键 | 操作 |
|:---|:---|
| 点击、方向键、<kbd>W</kbd> <kbd>A</kbd> <kbd>S</kbd> <kbd>D</kbd> 或 <kbd>Z</kbd> <kbd>Q</kbd> <kbd>S</kbd> <kbd>D</kbd> | 移动。按住 <kbd>Shift</kbd> 奔跑。 |
| 右键和滚轮 | 转动摄像机，调整距离 |
| <kbd>E</kbd> | 使用绞盘 |
| <kbd>G</kbd> | 打开衣橱 |
| <kbd>B</kbd> | 放置木箱 |
| <kbd>V</kbd> | 用 Maëlle 的视角观看 |
| <kbd>L</kbd> 和 <kbd>P</kbd> | 切换到日落，下雨 |
| <kbd>F2</kbd> 和 <kbd>F6</kbd> | 浏览港口的各个视角和细节 |
| <kbd>M</kbd> | 关闭声音 |
| <kbd>T</kbd> | 返回标题并更换语言 |
| <kbd>Échap</kbd> | 回到行走 |

**Assets/MonJeu/Atelier.unity** 是供你修改的变体场景。菜单 **Atelier → New quay variant** 可以创建更多。

## 书

一本 39 页的书，讲述港口从第一张图到游戏的制作过程。书是法语的。请从[最新版本](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest)下载。

## 文件夹内容

| 文件夹 | 里面有什么 |
|:---|:---|
| [Jeu/Projet](../../Jeu/Projet) | Unity 项目，包括两个场景、脚本和资源 |
| [Atelier](../../Atelier) | 参考图、插画和一个灯笼示例 |
| [Documentation](..) | 代码指南、翻译页面和本页的图片 |
| [Outils](../../Outils) | 电脑检查、Unity 安装、项目检查和工作日志 |
| [AGENTS.md](../../AGENTS.md) 和 [.agents](../../.agents) | 助手的说明和工作方法 |
| [CLAUDE.md](../../CLAUDE.md) 和 [.claude](../../.claude) | 让 Claude 读取同一份说明的入口 |

> [!IMPORTANT]
> 你的工作日志和试验结果保存在 Atelier/Essais 中，Git 会忽略它们。你的场景在 Jeu/Projet/Assets/MonJeu 中，由 Git 跟踪。如果你公开自己的仓库副本，别人就能看到这些场景。

## 已知限制

生命条和 12 级来自插画，在游戏过程中不会变化。

项目在 Mac 上用 Unity 6000.7.1f1 构建成功。这个可修改版本的 Windows 构建还有待检查。

翻译由 AI 完成，以英文版为准。游戏文字可以在 [Langues.txt](../../Jeu/Projet/Assets/Resources/Langues.txt) 中修改。代码注释和文件夹名称是法语。

## 许可证

代码采用 [MIT 许可证](../../LICENSE)。图片、模型、贴图和声音采用 [Creative Commons Attribution 4.0](../../LICENCE-ART.md) 许可证。你可以用它们制作自己的游戏，包括商业游戏。
