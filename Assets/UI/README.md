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
