# 코드 이해하기

<p><img src="../Images/port.jpg" alt="바다에서 본 길드의 항구" width="100%"></p>

항구를 직접 고치고 싶은 분을 위한 안내서입니다. 도우미와 함께라면 읽지 않고 원하는 변화를 말로 설명해도 됩니다.

[첫 페이지로 돌아가기](README.md)

## 실행할 때 지어지는 장면

Unity 장면에는 물체가 거의 없습니다. 항구의 형태는 대부분 실행할 때 C# 스크립트가 만듭니다. 그래서 건물 앞면이나 배를 바꾸려면 스크립트를 고칩니다. 텍스처와 셰이더는 **Assets/Resources**에 있습니다.

스크립트는 **Jeu/Projet/Assets**에 있습니다. 치수는 미터 단위이고 얼굴과 일부 갑옷 조각만 밀리미터 단위입니다.

## 어디를 고칠까

| 바꾸고 싶은 것 | 열 파일 |
|:---|:---|
| 키, 카메라, 플레이어 동작 | PortTest.cs |
| 제목 화면과 항구 도착 장면 | Ouverture.cs, Enseigne.cs |
| 클릭 이동과 우회 | Trajet.cs |
| 항구 전체, 바다, 빛, 비 | Rade.cs |
| 시장과 토마토 옆의 문 | Marche.cs |
| 시장 지붕과 등불 | [ToitsEtLanternes.cs](../../Jeu/Projet/Assets/ToitsEtLanternes.cs), [Editor/FanalPrimeurs.cs](../../Jeu/Projet/Assets/Editor/FanalPrimeurs.cs) |
| 부두 쪽 건물 앞면과 맞은편 거리 | Logis.cs, ContreQuai.cs |
| 성채와 절벽 | Citadelle.cs, Corniche.cs |
| Maëlle의 몸, 걸음, 얼굴 | Maelle.cs, Visage.cs |
| 머리 모양 | Coiffure.cs, Coiffe.cs |
| 갑옷과 망토 | Harnais.cs, PlastronGarde.cs, CapeGarde.cs |
| 지도, 목표, 아래쪽 막대를 포함한 게임 화면 | Tableau.cs |
| 막대의 동작과 윈치까지 가는 길 | Conduite.cs |
| 옷장과 다른 창 | Panneau.cs |
| 소리 | Sons.cs |
| 게임 글과 번역 | Langue.cs, Resources/Langues.txt |

## 원본을 지키며 작업하기

**Assets/Depart/Quai.unity**는 기준 장면입니다. 비교할 수 있도록 그대로 두세요. 내 장면은 **Atelier → New quay variant** 메뉴로 만듭니다. 만든 장면은 **Assets/MonJeu**에 저장됩니다.

두 장면은 같은 스크립트를 씁니다. 공용 스크립트를 고쳤다면 기준 장면도 실행해 보세요. .meta 파일은 원래 파일 옆에 그대로 두세요. Unity가 리소스를 찾을 때 씁니다.

예제 [FeuDuQuai.cs](../../Atelier/Recettes/FeuDuQuai.cs)는 돛에 따라 켜지는 등불로 작은 규칙 하나를 끝까지 보여 줍니다.

## 언어를 더하거나 고치기

**Resources/Langues.txt**에는 언어마다 열이 하나씩 있습니다. fr 열이 기준 키입니다. 새 언어를 넣으려면 이 파일에 열을 더하고 Langue.cs에 항목을 추가합니다. 제목과 목표는 그림이며 **Resources/Langues**에 있습니다.

## 프로젝트 점검하기

Unity에서 프로젝트를 닫고 폴더 최상위에서 다음 명령을 실행합니다. Windows에서는 python3 대신 py -3를 씁니다.

| 명령 | 확인하는 것 |
|:---|:---|
| `python3 Outils/preparer.py` | 컴퓨터 상태(아무것도 바꾸지 않음) |
| `python3 Outils/atelier.py sources` | 프로젝트 파일이 모두 있는지 |
| `python3 Outils/atelier.py verifier` | Unity의 두 장면 |
| `python3 Outils/atelier.py broche` | 보석의 렌더링 |

형태를 바꾼 뒤 그림자를 다시 계산하는 방법은 [Blender 안내](../../Outils/BLENDER.md)에 있습니다.

## 앱으로 만들기

`python3 Outils/atelier.py construire --scene Assets/MonJeu/Atelier.unity --lancer`를 실행합니다. Unity가 뒤에서 작업한 뒤 게임이 열립니다. 플랫폼을 고르려면 `--pour windows`나 `--pour mac`을 덧붙이세요. 플레이할 수 있는 사본은 Jeu/Sorties에 있습니다.
