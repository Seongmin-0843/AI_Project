# NUMB 타이틀 · 설정 UI

디자인 시안(타이틀 화면 + 설정 화면)을 uGUI로 옮긴 파일들입니다. 기준 해상도는 1920×1080입니다.

## 씬 만들기

1. 유니티에서 이 파일들의 가져오기(import)가 끝날 때까지 기다립니다.
2. 상단 메뉴 **NUMB > Build Title Scene**을 누릅니다.
3. `Assets/Scenes/Title.unity`가 만들어집니다. 이 씬은 빌드 씬 목록의 맨 앞에 들어가므로 게임이 타이틀 화면부터 시작합니다.

씬을 만든 뒤에는 씬이 기준입니다. 위치, 색, 글자는 씬에서 직접 고치세요.
메뉴를 다시 누르면 씬을 새로 만들기 때문에, 직접 고친 내용은 사라집니다.

## 폴더 구성

| 폴더 | 내용 |
|---|---|
| `Images/` | 배경(TitleBackground), 로고(NUMB_Logo, 배경 투명), 어둡게 처리용 그라데이션, 불빛, 테두리(Frame, 9-slice), 사각형(Box), 원(Circle) |
| `Scripts/` | `TitleMenu` 타이틀 메뉴 · `SettingsMenu` 설정 화면 · `GameSettings` 설정 저장·적용 · `MenuLineHover` 메뉴 금색 선 · `RowHighlight` 설정 줄 강조 · `OptionSelector` ‹ 값 › 선택 칸 · `HoverColors` 버튼 색 변화 · `Breathe` 불빛 깜빡임 |
| `Editor/` | `TitleSceneBuilder` (NUMB > Build Title Scene 메뉴) |

폰트는 프로젝트에 이미 있는 `Assets/Font/Noto_Serif_KR/static/`의 Regular, Medium, SemiBold를 씁니다.

## 동작

- **새 게임 / 이어하기**: `TitleMenu`의 `newGameScene` / `continueScene` 씬을 불러옵니다. 기본값은 `Desk`입니다.
- **이어하기 켜기**: PlayerPrefs에 `NUMB_Save` 키가 있을 때만 누를 수 있습니다. 없으면 흐리게 표시됩니다.
  저장할 때 아래처럼 넣으면 메뉴 옆에 저장 정보가 표시됩니다.
  ```csharp
  PlayerPrefs.SetString("NUMB_Save", "1");
  PlayerPrefs.SetString("NUMB_Save_Info", "챕터 2 · 11/30 14:20");
  ```
- **설정**: 화면 모드(전체 화면 / 테두리 없는 창 / 창 모드), 해상도(모니터가 지원하는 목록), 밝기, 볼륨을 고를 수 있습니다.
  - 밝기와 볼륨은 슬라이더를 움직이는 즉시 미리 적용됩니다.
  - **적용**을 눌러야 저장됩니다.
  - **뒤로**를 누르거나 ESC(패드는 B)로 나가면 저장하지 않은 변경을 되돌립니다.
  - 저장한 값은 다음에 게임을 켤 때 자동으로 적용됩니다.
- **밝기**: 화면 전체에 얇은 막을 씌우는 방식입니다. 50이 원래 밝기이고, 50보다 낮으면 어두워지고 높으면 밝아집니다.
- **볼륨**: `AudioListener.volume`(전체 소리)을 조절합니다. 나중에 음악과 효과음을 나누려면 AudioMixer로 바꾸세요.

## 확인할 것

- 해상도와 화면 모드는 에디터의 Game 뷰에서는 바뀌지 않습니다. **빌드한 게임**에서 확인하세요.
- Game 뷰를 1920×1080, 2560×1440, 16:10, 21:9로 바꿔 보면서 배치가 무너지지 않는지 확인하세요.
- 메뉴에 마우스를 올렸을 때 금색 선이 나오고 글자가 밀리지 않는지 확인하세요. 방향키나 패드로 이동했을 때도 같은지 확인하세요.

## 시안과 다른 점

- 유니티 기본 Text는 자간 조절을 지원하지 않아서, 메뉴 글자 간격은 시안보다 조금 좁습니다.
- 설정 화면 뒤의 흐림(blur)은 넣지 않았고, 대신 배경을 어둡게 가렸습니다.


---

# 엔딩 크레딧

게임을 모두 클리어하면 나오는 크레딧 화면입니다. 디자인 시안과 같은 1920×1080 기준으로 만들었습니다.

## 씬 만들기

1. 상단 메뉴 **NUMB > Build Credits Scene**을 누릅니다.
2. `Assets/Scenes/Credits.unity`가 만들어지고 빌드 씬 목록 맨 뒤에 추가됩니다.

타이틀 씬과 마찬가지로, 씬을 만든 뒤에는 씬이 기준입니다. 메뉴를 다시 누르면 직접 고친 내용이 사라집니다.

## 클리어하면 크레딧이 뜨게 하기

`Assets/Scripts/DeskFlow.cs`의 마지막 날 처리(234번째 줄 근처)에서 이동할 씬을 `"Title"`에서 `"Credits"`로 바꾸면 됩니다.

```csharp
// 바꾸기 전: 확인서 서명 → 타이틀
else if (confirm != null) PlayCutscene(CutId("Clear"), null, onEnding: () => confirm.Show(stage, () => SceneFader.Load("Title")));
// 바꾼 뒤: 확인서 서명 → 엔딩 크레딧 → (돌아가기) → 타이틀
else if (confirm != null) PlayCutscene(CutId("Clear"), null, onEnding: () => confirm.Show(stage, () => SceneFader.Load("Credits")));
```

다른 곳에서 크레딧을 띄우고 싶을 때도 `SceneFader.Load("Credits");` 한 줄이면 됩니다.

## 연출 순서

크레딧 씬이 시작되면 `Canvas`에 붙은 **CreditsSequence**가 아래 순서로 화면을 보여 줍니다.
각 항목은 아래에서 28px 떠오르면서 서서히 나타납니다. 금색 선은 가운데에서 양옆으로 그어지며 나타납니다.

| 시작 | 길이 | 나타나는 것 |
|---|---|---|
| 0초 | 4초 | 배경(타이틀 그림)이 1.06배에서 1배로 줄어들며 어둡게 밝아짐 (최종 35%) |
| 1.0초 | 1.6초 | NUMB 로고 |
| 2.2초 | 1.2초 | 로고 아래 금색 선, 가운데 세로선 |
| 3.0초 | 1.6초 | 프로그래밍 · 김성민 |
| 4.6초 | 1.6초 | 아트 · 정채현 |
| 7.0초 | 1.8초 | "플레이해 주셔서 감사합니다." + THEO COMPANY 로고 |
| 9.5초 | 1.4초 | 오른쪽 아래 [타이틀로 돌아가기] |

- **건너뛰기**: 연출 도중 아무 키나 누르거나 클릭하면, 남은 연출을 건너뛰고 모든 항목을 바로 보여 줍니다.
- **타이틀로 돌아가기**: 연출이 끝난 뒤 [타이틀로 돌아가기]를 누르거나 ESC·Enter·스페이스(패드는 A·B·Start)를 누르면 페이드되며 타이틀로 갑니다.
  돌아가기 버튼은 다 나타나기 전에는 눌리지 않습니다.

## 연출 고치는 법

- **시간·속도**: Canvas의 `CreditsSequence` → **Steps**에서 항목마다 `Delay`(시작 시간), `Duration`(나타나는 시간), `Rise`(떠오르는 거리)를 바꿉니다.
  `Rise`를 0으로 하면 제자리에서 나타나고, `Draw Line`을 켜면 선처럼 가로로 그어지며 나타납니다.
- **배경**: `Background Duration`(밝아지는 시간), `Background Alpha`(최종 밝기), `Background Zoom`(처음 확대 비율)
- **이름·역할 추가**: Hierarchy의 `Canvas/Credits/Programming`을 복제해 위치를 옮기고 글자를 바꾼 뒤, Steps에 새 항목을 추가해 그 오브젝트를 `Target`에 넣습니다.
  `Target`에는 CanvasGroup이 필요합니다(복제한 오브젝트에는 이미 붙어 있습니다).
- **돌아갈 씬**: `Title Scene` (기본값 `Title`)

## 추가된 파일

| 파일 | 내용 |
|---|---|
| `Images/THEO_Logo.png` | THEO COMPANY 가로형 로고 (흰색, 배경 투명) |
| `Images/Vignette.png` | 화면 가장자리를 어둡게 하는 막 |
| `Scripts/CreditsSequence.cs` | 크레딧 연출 (나타나는 순서, 건너뛰기, 돌아가기) |
| `Editor/CreditsSceneBuilder.cs` | NUMB > Build Credits Scene 메뉴 |

## 시안과 다른 점

- 배경 흐림(blur)은 넣지 않고 어둡게만 처리했습니다.
- 유니티 기본 Text는 자간 조절이 안 되어서, 역할·이름 글자 간격이 시안보다 좁습니다.
