<div align="center">

[English](../../README.md) · [Français](../fr/README.md) · [Español](../es/README.md) · [Português](../pt/README.md) · [Deutsch](../de/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · <strong>简体中文</strong>

</div>

# 公会之港

我们把一幅画变成了一座可以漫步探索的港口。你可以用同一个 Unity 项目，把<strong>自己的图片或想法变成可玩的场景</strong>。用自己的话描述你想做的事，编程助手会和你一起完成。

**[在 Mac 上玩](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest/download/Harbor-of-the-Guilds-Mac.zip)<strong> · </strong>[在 Windows 上玩](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest/download/Harbor-of-the-Guilds-Windows.zip)<strong> · </strong>[制作场景](#创建你的场景)**

<table>
<tr>
<td width="50%"><img src="../Images/briefing.jpg" alt="原画：最初的插画，Maëlle 正跑向大船"></td>
<td width="50%"><img src="../Images/meme-angle-zh.jpg" alt="Unity 中的游戏：同样的角度和界面，Maëlle 在码头上奔跑"></td>
</tr>
</table>

<em>最初的画作和 Unity 中同一视角的画面。</em> 在[演示版 1.1](https://github.com/Anashel-RPG/le-port-des-guildes/releases/tag/v1.1) 中，你可以看到画面里的新屋顶、提灯和崖顶城堡。

## 体验演示版

解压游戏，打开 <strong>The Harbor of the Guilds</strong>，选择语言并按 <strong>Enter</strong>。体验游戏无需安装 Unity，也无需使用 AI 助手。

点击大船附近即可跑过去。在绞盘旁按 <kbd>E</kbd> 展开船帆，目标会从 2/3 变成 3/3。

<details>
<summary>操作、首次启动和演示版的范围</summary>

游戏以全屏模式启动。Mac 上按 <strong>Cmd + Q</strong> 退出，Windows 上按 <strong>Alt + F4</strong> 退出。首次启动时，系统可能会显示有关发布者的提示。我们在 Mac 上做了测试，Windows 版尚未在 Windows 电脑上测试。

Bram 和 Lise的头像、生命条和 12 级的标记都来自原画。这些数值保持不变。Maëlle独自探索码头。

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

<strong>鼠标和键盘</strong>

| 按键 | 操作 |
|:---|:---|
| 点击、方向键、<kbd>W</kbd> <kbd>A</kbd> <kbd>S</kbd> <kbd>D</kbd> 或 <kbd>Z</kbd> <kbd>Q</kbd> <kbd>S</kbd> <kbd>D</kbd> | 移动。按住 <kbd>Shift</kbd> 奔跑。 |
| 右键和滚轮 | 转动摄像机，调整距离 |
| <kbd>E</kbd> | 使用绞盘 |
| <kbd>G</kbd> | 打开衣橱 |
| <kbd>B</kbd> | 进入建造模式，点击放置木箱 |
| <kbd>V</kbd> | 用 Maëlle 的视角观看 |
| <kbd>L</kbd> 和 <kbd>P</kbd> | 切换到日落，下雨 |
| <kbd>F2</kbd> 和 <kbd>F6</kbd> | 浏览港口的各个视角和细节 |
| <kbd>M</kbd> | 开启或关闭声音 |
| <kbd>T</kbd> | 探索时返回标题画面。在衣橱中切换服装 |
| <kbd>Esc</kbd> | 回到行走 |

</details>

## 创建你的场景

演示版里，番茄旁边的门是关着的。你希望门后有什么？

<img src="../Images/porte.jpg" width="480" alt="水果摊和陶器摊之间的一扇木门">

1. [下载可编辑的 Unity 项目](https://github.com/Anashel-RPG/le-port-des-guildes/archive/refs/heads/main.zip)并解压。压缩包里有源文件和给助手的操作说明。
2. 在 <strong>Codex</strong> 或 <strong>Claude Code</strong> 中打开 <strong>le-port-des-guildes-main</strong> 文件夹，用自己的语言说一声<strong>你好</strong>。助手会检查电脑并帮你设置 Unity。你无需编写代码。
3. 附上一张图片，描述你的想法，或者试试下面这段话。

> 请在番茄旁边的门后建一座摆渡人的房子。我想走进去，点亮一盏灯，再走回码头。从码头上应该能看到窗户里的灯光。

先确认<strong>设计方案</strong>，再试玩<strong>原型</strong>，最后把<strong>完成的场景</strong>和参考图进行对比。你最终确认后，助手会检查原来的港口，交给你一份可以直接玩的游戏。[查看完整提示词](start.txt)

<details>
<summary>制作场景需要什么</summary>

请使用 Mac 或 Windows 电脑。全新安装 Unity 需要约 20 GB 可用空间。助手会在后台运行 Unity。你需要自己登录 Unity 账号并接受条款。部分建模工作还需要 Blender。

助手会在单独的场景里工作。Git 会忽略 `Atelier/Essais` 里的本地日志，但会跟踪 `Jeu/Projet/Assets/MonJeu` 里的场景。发布项目前请检查这些场景。

</details>

## 港口是怎样建成的

我们在 Codex 中与 Astra 一起建造了港口，Claude 添加了游戏界面。这本图文并茂的书记录了从第一幅画到可玩码头的过程，包括尝试、错误和成本。

**[阅读英文版](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest/download/The-Harbor-of-the-Guilds.pdf)<strong> · </strong>[阅读法文版](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest/download/Le-port-des-guildes.pdf)** · PDF，每本 39 页

<details>
<summary>港口的其他风景</summary>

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

</details>

## 浏览项目

[代码指南](code.md) · [Unity 项目](../../Jeu/Projet) · [参考图片](../../Atelier) · [构建工具](../../Outils) · [助手说明](../../AGENTS.md)

游戏默认以英语启动，支持八种语言。文件夹名称和代码注释使用法语。你可以在 [Langues.txt](../../Jeu/Projet/Assets/Resources/Langues.txt) 中修改译文。

[代码采用 MIT 许可证](../../LICENSE)，[图片、模型、纹理和声音采用 CC BY 4.0 许可](../../LICENCE-ART.md)。
