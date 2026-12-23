<div align="center">

[English](../../README.md) · [Français](../fr/README.md) · [Español](../es/README.md) · [Português](../pt/README.md) · [Deutsch](../de/README.md) · <strong>한국어</strong> · [日本語](../ja/README.md) · [简体中文](../zh/README.md)

</div>

# 길드의 항구

그림 한 장을 직접 거닐 수 있는 항구로 만들었습니다. 같은 Unity 프로젝트로 <strong>여러분의 그림이나 아이디어를 직접 플레이할 수 있는 장면</strong>으로 만들어 보세요. 원하는 장면을 말로 설명하면 코딩 도우미가 함께 만듭니다.

**[Mac에서 플레이](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest/download/Harbor-of-the-Guilds-Mac.zip)<strong> · </strong>[Windows에서 플레이](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest/download/Harbor-of-the-Guilds-Windows.zip)<strong> · </strong>[장면 만들기](#나만의-장면-만들기)**

<table>
<tr>
<td width="50%"><img src="../Images/briefing.jpg" alt="원화: Maëlle이 배를 향해 달리는 최초의 그림"></td>
<td width="50%"><img src="../Images/meme-angle-ko.jpg" alt="Unity 게임 화면: 같은 각도와 같은 인터페이스에서 부두를 달리는 Maëlle"></td>
</tr>
</table>

<em>원화와 같은 구도에서 본 Unity 화면입니다.</em> [데모 1.1](https://github.com/Anashel-RPG/le-port-des-guildes/releases/tag/v1.1)에서는 사진 속 지붕과 등불, 절벽 위의 성을 직접 볼 수 있습니다.

## 데모 플레이하기

압축을 풀고 <strong>The Harbor of the Guilds</strong>를 실행하세요. 언어를 선택하고 <strong>Enter</strong>를 누르세요. Unity를 설치하거나 AI 도우미를 사용하지 않아도 플레이할 수 있습니다.

배 근처를 클릭하면 달려갑니다. 윈치 앞에서 <kbd>E</kbd>를 누르면 돛이 펴지고 목표가 2/3에서 3/3으로 바뀝니다.

<details>
<summary>조작법과 첫 실행 안내, 데모의 범위</summary>

게임은 전체 화면으로 열립니다. Mac에서는 <strong>Cmd + Q</strong>, Windows에서는 <strong>Alt + F4</strong>로 종료합니다. 처음 실행할 때 게시자 관련 경고가 나타날 수 있습니다. Mac에서 실행을 확인했습니다. Windows 버전은 아직 Windows PC에서 테스트하지 않았습니다.

Bram과 Lise의 초상화, 체력 막대와 레벨 12는 원화에서 가져왔습니다. 수치는 바뀌지 않습니다. Maëlle은 혼자 부두를 탐험합니다.

| 칸 | 동작 |
|:---|:---|
| <kbd>1</kbd> 망치 | 건설하기 |
| <kbd>2</kbd> 장화 | 옷장 열기 |
| <kbd>3</kbd> 밧줄 | 윈치로 가기 |
| <kbd>4</kbd> 널빤지 | 항구 구석구석 보기 |
| <kbd>5</kbd> 돛 | 윈치로 가서 돛을 올리거나 내리기 |
| <kbd>6</kbd> 호루라기 | 소리를 끄거나 켜기 |
| <kbd>7</kbd> 사과 | 시장 보기 |
| <kbd>8</kbd> 말 | 만 전경 보기 |

<strong>마우스와 키보드</strong>

| 키 | 동작 |
|:---|:---|
| 클릭, 화살표, <kbd>W</kbd> <kbd>A</kbd> <kbd>S</kbd> <kbd>D</kbd> 또는 <kbd>Z</kbd> <kbd>Q</kbd> <kbd>S</kbd> <kbd>D</kbd> | 이동합니다. <kbd>Shift</kbd>를 누르면 달립니다. |
| 오른쪽 클릭과 휠 | 카메라를 돌리고 거리를 바꾸기 |
| <kbd>E</kbd> | 윈치 쓰기 |
| <kbd>G</kbd> | 옷장 열기 |
| <kbd>B</kbd> | 건설 모드로 전환한 뒤 클릭해서 상자 놓기 |
| <kbd>V</kbd> | Maëlle의 눈으로 보기 |
| <kbd>L</kbd>, <kbd>P</kbd> | 노을로 바꾸기, 비 내리기 |
| <kbd>F2</kbd>, <kbd>F6</kbd> | 항구의 여러 장면과 세부 보기 |
| <kbd>M</kbd> | 소리 켜기 또는 끄기 |
| <kbd>T</kbd> | 탐험 중에는 타이틀 화면으로 돌아가기. 옷장에서는 옷 갈아입기 |
| <kbd>Esc</kbd> | 걷기로 돌아가기 |

</details>

## 나만의 장면 만들기

데모에서는 토마토 옆의 문이 닫혀 있습니다. 그 문 뒤에 어떤 공간을 만들고 싶으세요?

<img src="../Images/porte.jpg" width="480" alt="과일 가게와 도자기 가게 사이의 나무 문">

1. [편집할 수 있는 Unity 프로젝트를 다운로드](https://github.com/Anashel-RPG/le-port-des-guildes/archive/refs/heads/main.zip)하고 압축을 푸세요. 소스 파일과 도우미용 지침이 들어 있습니다.
2. <strong>Codex</strong> 또는 <strong>Claude Code</strong>에서 <strong>le-port-des-guildes-main</strong> 폴더를 여세요. <strong>안녕하세요</strong>라고 인사하면 도우미가 컴퓨터를 확인하고 Unity 설정을 도와줍니다. 코드를 직접 작성할 필요는 없습니다.
3. 그림을 첨부하거나 아이디어를 설명해 보세요. 아래 요청으로 시작해도 됩니다.

> 토마토 옆 문 뒤에 뱃사공의 집을 만들어 줘. 안으로 들어가 등불을 켜고 다시 밖으로 나올 수 있게 해 줘. 부두로 돌아왔을 때 창문에 불빛이 보이면 좋겠어.

먼저 <strong>설계안</strong>을 승인하고 <strong>시제품</strong>을 직접 플레이한 뒤 <strong>완성된 장면</strong>을 참고 이미지와 비교합니다. 마지막으로 승인하면 도우미가 원래 항구를 점검한 뒤 실행 가능한 게임을 전달합니다. [전체 요청문 보기](start.txt)

<details>
<summary>장면을 만드는 데 필요한 것</summary>

Mac이나 Windows PC를 사용하세요. Unity를 새로 설치하려면 약 20GB의 여유 공간이 필요합니다. 도우미가 백그라운드에서 Unity를 실행합니다. Unity 로그인과 약관 동의는 직접 해야 합니다. 일부 모델링 작업에는 Blender도 필요합니다.

도우미는 별도의 장면에서 작업합니다. Git은 `Atelier/Essais`의 로컬 작업 기록을 무시하지만 `Jeu/Projet/Assets/MonJeu`의 장면은 추적합니다. 프로젝트를 공개하기 전에 이 장면들을 확인하세요.

</details>

## 항구를 만든 과정

Codex에서 Astra와 함께 항구를 만들고 Claude로 게임 인터페이스를 추가했습니다. 그림 한 장에서 플레이 가능한 부두를 완성하기까지의 실험과 시행착오, 비용을 책에 담았습니다.

**[영어판 읽기](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest/download/The-Harbor-of-the-Guilds.pdf)<strong> · </strong>[프랑스어판 읽기](https://github.com/Anashel-RPG/le-port-des-guildes/releases/latest/download/Le-port-des-guildes.pdf)** · 각 39쪽, PDF

<details>
<summary>항구의 다른 모습</summary>

<table>
<tr>
<td width="50%"><img src="../Images/port.jpg" alt="바다에서 바라본 부두와 시장, 성채와 배"><br>부두는 시장을 따라 배와 기중기까지 이어집니다.</td>
<td width="50%"><img src="../Images/maelle.jpg" alt="시장 앞에 선 갑옷 차림의 Maëlle"><br>Maëlle의 옷과 머리 모양, 장신구를 바꿔 보세요.</td>
</tr>
<tr>
<td><img src="../Images/couchant.jpg" alt="노을 속에서 배를 향해 달리는 Maëlle"><br>키 하나로 낮이 노을로 바뀝니다.</td>
<td><img src="../Images/porte.jpg" alt="과일 가게와 도자기 가게 사이의 나무 문"><br>이 문 뒤에 뱃사공의 집을 지을 차례입니다.</td>
</tr>
</table>

</details>

## 프로젝트 살펴보기

[코드 안내서](code.md) · [Unity 프로젝트](../../Jeu/Projet) · [참고 이미지](../../Atelier) · [빌드 도구](../../Outils) · [도우미용 지침](../../AGENTS.md)

게임은 영어로 시작하며 8개 언어를 지원합니다. 폴더 이름과 코드 주석은 프랑스어입니다. 번역은 [Langues.txt](../../Jeu/Projet/Assets/Resources/Langues.txt)에서 수정할 수 있습니다.

[코드에는 MIT 라이선스](../../LICENSE)가 적용됩니다. [그림, 모델, 텍스처 및 소리에는 CC BY 4.0](../../LICENCE-ART.md)이 적용됩니다.
