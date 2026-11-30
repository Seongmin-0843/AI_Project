using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

// 메뉴 NUMB > Build Title Scene: 타이틀 씬(Assets/Scenes/Title.unity)을 처음부터 생성한다 (초기 생성용).
// 타이틀 화면(로고 + 새 게임/이어하기/설정/게임 종료)과 설정 화면(화면 모드/해상도/밝기/볼륨)을 1920×1080 기준으로 배치한다.
// 생성 후에는 씬이 기준이다. 위치·색·글자는 씬에서 직접 조정한다.
public static class TitleSceneBuilder
{
    const string ScenePath = "Assets/Scenes/Title.unity";
    const string ImageDir = "Assets/UI/Images/";
    const string FontDir = "Assets/Font/Noto_Serif_KR/static/";

    // 색 (디자인 시안과 같은 값)
    static readonly Color Ink = Hex("#080B14");
    static readonly Color Gold = Hex("#E2C08F");
    static readonly Color GoldLight = Hex("#F3D9AE");
    static readonly Color TextMain = Hex("#E9E4DA");
    static readonly Color TextMenu = Hex("#C9CDD6");
    static readonly Color TextMuted = Hex("#9AA3B5");
    static readonly Color Candle = Hex("#F3B86A");
    static readonly Color Yellow = Hex("#FFD54A"); // 타이틀 메뉴 강조 (글자·막대)

    static Font regular, medium, semiBold;
    static Sprite bg, logo, gradLeft, gradBottom, glow, frame, box, circle;

    [MenuItem("NUMB/Build Title Scene", true)]
    static bool CanBuild() => !EditorApplication.isPlayingOrWillChangePlaymode;

    [MenuItem("NUMB/Build Title Scene")]
    static void Build()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null &&
            !EditorUtility.DisplayDialog("타이틀 씬 다시 만들기",
                $"{ScenePath}가 이미 있습니다.\n다시 만들면 씬에서 직접 조정한 배치와 설정이 모두 사라집니다.\n계속할까요?",
                "다시 만들기", "취소"))
            return;
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        if (!LoadAssets()) return;
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // 카메라 (UI만 있는 씬이라 배경색만 채움)
        var cam = new GameObject("Main Camera") { tag = "MainCamera" }.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Hex("#0B0F1A");

        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        var canvasGo = new GameObject("Canvas");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 1f; // 세로 기준: 화면 비율이 달라도 글자·간격 크기가 유지됨
        canvasGo.AddComponent<GraphicRaycaster>();
        var root = canvasGo.transform;

        var title = BuildTitle(root);
        title.settings = BuildSettings(root);

        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), ScenePath);
        AddToBuildScenes();
        Debug.Log($"[NUMB] 타이틀 씬 생성 완료: {ScenePath}");
    }

    // ───────────────────────── 타이틀 화면 ─────────────────────────

    static TitleMenu BuildTitle(Transform root)
    {
        var screen = Rect(root, "TitleScreen");
        Stretch(screen);

        // 배경: 화면을 꽉 채우고 넘치는 부분은 잘림
        var bgImg = Img(screen, "Background", bg, Color.white);
        Stretch(bgImg.rectTransform);
        var fitter = bgImg.gameObject.AddComponent<AspectRatioFitter>();
        fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        fitter.aspectRatio = (float)bg.texture.width / bg.texture.height;
        bgImg.raycastTarget = false;

        // 왼쪽 어둡게 (메뉴 글자가 잘 보이도록) + 아래쪽 어둡게
        var left = Img(screen, "ShadeLeft", gradLeft, WithAlpha(Ink, 0.92f));
        Stretch(left.rectTransform);
        var bottom = Img(screen, "ShadeBottom", gradBottom, WithAlpha(Ink, 0.85f));
        Stretch(bottom.rectTransform);

        // 계단 쪽 불빛 (천천히 밝아졌다 어두워짐)
        var light = Img(screen, "StairGlow", glow, WithAlpha(Candle, 0.28f));
        Place(light.rectTransform, Center, Center, new Vector2(340f, -230f), new Vector2(520f, 300f));
        light.gameObject.AddComponent<Breathe>().target = light;

        // 로고
        var logoImg = Img(screen, "Logo", logo, Color.white);
        float logoW = 560f, logoH = logoW * logo.texture.height / logo.texture.width;
        Place(logoImg.rectTransform, TopLeft, TopLeft, new Vector2(140f, -170f), new Vector2(logoW, logoH));
        logoImg.rectTransform.pivot = TopLeft;
        var shadow = logoImg.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.5f);
        shadow.effectDistance = new Vector2(0f, -8f);

        // 메뉴: 글자 왼쪽 끝을 로고 왼쪽 끝(x=140)에 맞춤
        var menu = Rect(screen, "Menu");
        Place(menu, TopLeft, TopLeft, new Vector2(140f, -(170f + logoH + 110f)), new Vector2(600f, 0f));
        menu.pivot = TopLeft;
        var layout = menu.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.spacing = 26f;
        layout.childControlWidth = layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        menu.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        var group = menu.gameObject.AddComponent<CanvasGroup>();

        var newGame = MakeMenuItem(menu, "NewGameButton", "새 게임");
        var cont = MakeMenuItem(menu, "ContinueButton", "이어하기");
        var settings = MakeMenuItem(menu, "SettingsButton", "설정");
        var quit = MakeMenuItem(menu, "QuitButton", "게임 종료");

        // 이어하기 옆 저장 정보 (예: 챕터 2 · 11/30 14:20)
        var contLabel = cont.GetComponent<MenuLineHover>().label;
        var info = MakeText(cont.transform, "SaveInfo", "챕터 [N] · [저장 시간]", regular, 19, TextMuted, TextAnchor.MiddleLeft);
        Place(info.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(Mathf.Max(contLabel.preferredWidth, 120f) + 20f, 0f), new Vector2(400f, 44f));
        info.rectTransform.pivot = new Vector2(0f, 0.5f);

        // 왼쪽 아래 스튜디오 이름
        var studio = MakeText(screen, "StudioName", "THEO COMPANY", regular, 18, TextMuted, TextAnchor.LowerLeft);
        Place(studio.rectTransform, Vector2.zero, Vector2.zero, new Vector2(140f, 56f), new Vector2(600f, 30f));
        studio.rectTransform.pivot = Vector2.zero;

        var tm = screen.gameObject.AddComponent<TitleMenu>();
        tm.newGameButton = newGame;
        tm.continueButton = cont;
        tm.settingsButton = settings;
        tm.quitButton = quit;
        tm.continueInfo = info;
        tm.menuGroup = group;
        return tm;
    }

    // 메뉴 한 줄: 투명한 버튼 + 글자 + 글자 바깥 왼쪽의 금색 선
    static Button MakeMenuItem(Transform parent, string name, string label)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
        go.transform.SetParent(parent, false);
        var hit = go.GetComponent<Image>();
        hit.color = new Color(0f, 0f, 0f, 0f); // 보이지 않지만 마우스는 받음
        go.GetComponent<LayoutElement>().preferredHeight = 44f;
        var button = go.GetComponent<Button>();
        button.transition = Selectable.Transition.None; // 색 변화는 MenuLineHover가 맡음

        var text = MakeText(go.transform, "Label", label, medium, 30, TextMenu, TextAnchor.MiddleLeft);
        Stretch(text.rectTransform);

        var line = Img(go.transform, "Line", null, Yellow);
        Place(line.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(-20f, 0f), new Vector2(44f, 4f));
        line.rectTransform.pivot = new Vector2(1f, 0.5f); // 오른쪽(글자 쪽)에서 왼쪽으로 그어짐
        line.raycastTarget = false;

        var hover = go.AddComponent<MenuLineHover>();
        hover.label = text;
        hover.line = line.rectTransform;
        hover.hoverColor = Yellow;
        return button;
    }

    // ───────────────────────── 설정 화면 ─────────────────────────

    public static SettingsMenu BuildSettings(Transform root) // 책상 씬의 ESC 설정 화면도 이걸로 만든다 (SceneAdditions)
    {
        // SettingsMenu는 항상 켜져 있는 곳에 두고, 실제 화면(Panel)만 켜고 끔
        var holder = Rect(root, "Settings");
        Stretch(holder);
        var panelImg = Img(holder, "Panel", null, WithAlpha(Ink, 0.88f)); // 뒤의 타이틀을 어둡게 가리고 클릭도 막음
        Stretch(panelImg.rectTransform);
        var panel = panelImg.rectTransform;

        var header = MakeText(panel, "Header", "설정", semiBold, 48, GoldLight, TextAnchor.UpperLeft);
        Place(header.rectTransform, TopLeft, TopLeft, new Vector2(140f, -96f), new Vector2(600f, 70f));
        header.rectTransform.pivot = TopLeft;

        var smallLogo = Img(panel, "Logo", logo, new Color(1f, 1f, 1f, 0.85f));
        Place(smallLogo.rectTransform, Vector2.one, Vector2.one, new Vector2(-140f, -106f), new Vector2(150f, 150f * logo.texture.height / logo.texture.width));
        smallLogo.rectTransform.pivot = Vector2.one;

        Divider(panel, "TopDivider", true, -194f);

        // 항목 목록 (가운데, 너비 1100)
        var list = Rect(panel, "List");
        Place(list, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -250f), new Vector2(1100f, 0f));
        list.pivot = new Vector2(0.5f, 1f);
        var layout = list.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.childControlWidth = layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        list.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        Section(list, "화면", 0f);
        var mode = SelectorRow(list, "DisplayModeRow", "화면 모드");
        var res = SelectorRow(list, "ResolutionRow", "해상도");
        var bright = SliderRow(list, "BrightnessRow", "밝기", out var brightValue);
        Section(list, "소리", 48f);
        var vol = SliderRow(list, "VolumeRow", "볼륨", out var volValue);

        // 아래쪽: 구분선 + [초기화] [뒤로] [적용]
        Divider(panel, "BottomDivider", false, 140f);
        var reset = FrameButton(panel, "ResetButton", "초기화", false);
        var back = FrameButton(panel, "BackButton", "뒤로", false);
        var apply = FrameButton(panel, "ApplyButton", "적용", true);
        float x = -140f;
        foreach (var b in new[] { apply, back, reset })
        {
            var rt = (RectTransform)b.transform;
            Place(rt, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(x, 56f), new Vector2(160f, 56f));
            rt.pivot = new Vector2(1f, 0f);
            x -= 180f;
        }

        var menu = holder.gameObject.AddComponent<SettingsMenu>();
        menu.panel = panel.gameObject;
        menu.displayMode = mode;
        menu.resolution = res;
        menu.brightness = bright;
        menu.volume = vol;
        menu.brightnessValue = brightValue;
        menu.volumeValue = volValue;
        menu.resetButton = reset;
        menu.backButton = back;
        menu.applyButton = apply;
        panel.gameObject.SetActive(false);
        return menu;
    }

    // 책상 씬의 ESC 일시 정지 메뉴 (SceneAdditions에서 부름). 가운데 세로로 버튼 4개
    public static PauseMenu BuildPause(Transform root)
    {
        var holder = Rect(root, "PauseMenu");
        Stretch(holder);
        var panelImg = Img(holder, "Panel", null, WithAlpha(Ink, 0.92f)); // 게임을 어둡게 가리고 클릭도 막음
        Stretch(panelImg.rectTransform);
        var panel = panelImg.rectTransform;

        var header = MakeText(panel, "Header", "일시 정지", semiBold, 48, GoldLight, TextAnchor.MiddleCenter);
        Place(header.rectTransform, Center, Center, new Vector2(0f, 250f), new Vector2(600f, 70f));
        Divider(panel, "Divider", true, 0f);
        var divider = (RectTransform)panel.Find("Divider");
        Place(divider, Center, Center, new Vector2(0f, 190f), new Vector2(420f, 1f));

        string[] labels = { "계속하기", "환경 설정", "현재 스테이지 다시 시작", "메인 화면으로" };
        var buttons = new Button[labels.Length];
        for (int i = 0; i < labels.Length; i++)
        {
            buttons[i] = FrameButton(panel, "Button" + i, labels[i], i == 0);
            Place((RectTransform)buttons[i].transform, Center, Center, new Vector2(0f, 100f - i * 88f), new Vector2(420f, 64f));
            buttons[i].GetComponentInChildren<Text>().fontSize = 26;
        }

        var menu = holder.gameObject.AddComponent<PauseMenu>();
        menu.panel = panel.gameObject;
        menu.resumeButton = buttons[0];
        menu.settingsButton = buttons[1];
        menu.restartButton = buttons[2];
        menu.titleButton = buttons[3];
        panel.gameObject.SetActive(false);
        return menu;
    }

    // 일시 정지 메뉴의 확인 창 ([다시 시작]·[메인 화면으로]). 메뉴 위를 어둡게 덮어 뒤 버튼은 못 누름
    public static void BuildPauseConfirm(PauseMenu menu)
    {
        var blocker = Img(menu.panel.transform, "ConfirmBox", null, WithAlpha(Ink, 0.6f));
        Stretch(blocker.rectTransform);

        var dialog = Img(blocker.transform, "Box", box, Hex("#141824"));
        Place(dialog.rectTransform, Center, Center, Vector2.zero, new Vector2(720f, 300f));
        var border = Img(dialog.transform, "Frame", frame, WithAlpha(Gold, 0.5f));
        border.type = Image.Type.Sliced;
        Stretch(border.rectTransform);
        border.raycastTarget = false;

        var text = MakeText(dialog.transform, "Text", "", medium, 26, TextMain, TextAnchor.MiddleCenter);
        text.lineSpacing = 1.3f;
        Place(text.rectTransform, new Vector2(0f, 1f), Vector2.one, new Vector2(0f, -30f), new Vector2(-60f, 140f));
        text.rectTransform.pivot = new Vector2(0.5f, 1f);

        var yes = FrameButton(dialog.transform, "YesButton", "예", true);
        var no = FrameButton(dialog.transform, "NoButton", "아니오", false);
        foreach (var (b, x) in new[] { (yes, -100f), (no, 100f) })
        {
            Place((RectTransform)b.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(x, 36f), new Vector2(170f, 56f));
            ((RectTransform)b.transform).pivot = new Vector2(0.5f, 0f);
            b.GetComponentInChildren<Text>().fontSize = 24;
        }

        menu.confirmBox = blocker.gameObject;
        menu.confirmText = text;
        menu.yesButton = yes;
        menu.noButton = no;
        blocker.gameObject.SetActive(false);
    }

    static void Section(Transform list, string label, float topGap)
    {
        var go = new GameObject("Section_" + label, typeof(RectTransform), typeof(LayoutElement));
        go.transform.SetParent(list, false);
        go.GetComponent<LayoutElement>().preferredHeight = 40f + topGap;
        var text = MakeText(go.transform, "Label", label, semiBold, 16, TextMuted, TextAnchor.LowerLeft);
        Stretch(text.rectTransform);
        text.rectTransform.offsetMin = new Vector2(28f, 12f); // 왼쪽 여백 28, 아래 여백 12
    }

    // 한 줄 공통: 강조 배경 + 왼쪽 금색 막대 + 아래 구분선 + 항목 이름
    static RectTransform Row(Transform list, string name, string label)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(LayoutElement));
        go.transform.SetParent(list, false);
        go.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0f); // 마우스를 받기 위한 투명 배경
        go.GetComponent<LayoutElement>().preferredHeight = 72f;
        var rt = (RectTransform)go.transform;

        var hl = Rect(rt, "Highlight");
        Stretch(hl);
        var cg = hl.gameObject.AddComponent<CanvasGroup>();
        cg.alpha = 0f;
        cg.blocksRaycasts = false;
        var grad = Img(hl, "Gradient", gradLeft, WithAlpha(Gold, 0.15f));
        Stretch(grad.rectTransform);
        var bar = Img(hl, "Bar", null, Gold);
        Place(bar.rectTransform, Vector2.zero, new Vector2(0f, 1f), Vector2.zero, new Vector2(3f, 0f));
        bar.rectTransform.pivot = new Vector2(0f, 0.5f);
        go.AddComponent<RowHighlight>().highlight = cg;

        var line = Img(rt, "BottomLine", null, WithAlpha(Gold, 0.12f));
        Place(line.rectTransform, Vector2.zero, new Vector2(1f, 0f), Vector2.zero, new Vector2(0f, 1f));
        line.rectTransform.pivot = new Vector2(0.5f, 0f);
        line.raycastTarget = false;

        var text = MakeText(rt, "Label", label, medium, 25, TextMain, TextAnchor.MiddleLeft);
        Place(text.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(28f, 0f), new Vector2(400f, 72f));
        text.rectTransform.pivot = new Vector2(0f, 0.5f);
        return rt;
    }

    // ‹ 값 › 줄
    static OptionSelector SelectorRow(Transform list, string name, string label)
    {
        var row = Row(list, name, label);
        var next = ArrowButton(row, "Next", "›", -28f);
        var value = MakeText(row, "Value", "-", medium, 22, GoldLight, TextAnchor.MiddleCenter);
        Place(value.rectTransform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-28f - 44f - 12f, 0f), new Vector2(240f, 44f));
        value.rectTransform.pivot = new Vector2(1f, 0.5f);
        var prev = ArrowButton(row, "Prev", "‹", -28f - 44f - 12f - 240f - 12f);

        var sel = row.gameObject.AddComponent<OptionSelector>();
        sel.prevButton = prev;
        sel.nextButton = next;
        sel.valueText = value;
        return sel;
    }

    static Button ArrowButton(Transform row, string name, string glyph, float x)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(row, false);
        var rt = (RectTransform)go.transform;
        Place(rt, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(x, 0f), new Vector2(44f, 44f));
        rt.pivot = new Vector2(1f, 0.5f);
        var fill = go.GetComponent<Image>();
        fill.sprite = box;
        fill.color = new Color(0f, 0f, 0f, 0f);
        var border = Img(rt, "Frame", frame, WithAlpha(Gold, 0.35f));
        border.type = Image.Type.Sliced;
        Stretch(border.rectTransform);
        border.raycastTarget = false;
        var text = MakeText(rt, "Glyph", glyph, medium, 24, Gold, TextAnchor.MiddleCenter);
        Stretch(text.rectTransform);

        var button = go.GetComponent<Button>();
        button.transition = Selectable.Transition.None;
        var hc = go.AddComponent<HoverColors>();
        hc.entries = new[]
        {
            new HoverColors.Entry { graphic = fill, normal = new Color(0f, 0f, 0f, 0f), hover = WithAlpha(Gold, 0.12f) },
            new HoverColors.Entry { graphic = border, normal = WithAlpha(Gold, 0.35f), hover = WithAlpha(Gold, 0.7f) },
        };
        return button;
    }

    // 슬라이더 줄 (0~100)
    static Slider SliderRow(Transform list, string name, string label, out Text valueText)
    {
        var row = Row(list, name, label);
        valueText = MakeText(row, "Value", "0", medium, 22, GoldLight, TextAnchor.MiddleRight);
        Place(valueText.rectTransform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-28f, 0f), new Vector2(56f, 44f));
        valueText.rectTransform.pivot = new Vector2(1f, 0.5f);

        var go = new GameObject("Slider", typeof(RectTransform), typeof(Slider));
        go.transform.SetParent(row, false);
        var rt = (RectTransform)go.transform;
        Place(rt, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-28f - 56f - 18f, 0f), new Vector2(300f, 28f));
        rt.pivot = new Vector2(1f, 0.5f);

        var track = Img(rt, "Background", box, WithAlpha(Gold, 0.25f));
        Place(track.rectTransform, new Vector2(0f, 0.5f), new Vector2(1f, 0.5f), Vector2.zero, new Vector2(0f, 4f));

        var fillArea = Rect(rt, "Fill Area");
        Place(fillArea, new Vector2(0f, 0.5f), new Vector2(1f, 0.5f), Vector2.zero, new Vector2(0f, 4f));
        var fill = Img(fillArea, "Fill", box, Gold);
        Place(fill.rectTransform, Vector2.zero, new Vector2(0f, 1f), Vector2.zero, Vector2.zero);

        var handleArea = Rect(rt, "Handle Slide Area");
        Place(handleArea, Vector2.zero, Vector2.one, Vector2.zero, new Vector2(-24f, 0f));
        var handle = Img(handleArea, "Handle", box, GoldLight); // 네모 손잡이
        Place(handle.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(24f, -4f)); // 슬라이더가 세로를 칸 높이(28)에 맞추므로 -4 → 24×24 정사각형

        var slider = go.GetComponent<Slider>();
        slider.fillRect = fill.rectTransform;
        slider.handleRect = handle.rectTransform;
        slider.targetGraphic = handle;
        slider.direction = Slider.Direction.LeftToRight;
        slider.minValue = 0f;
        slider.maxValue = 100f;
        slider.wholeNumbers = true;
        var colors = slider.colors;
        colors.highlightedColor = new Color(1f, 1f, 1f, 1f);
        colors.normalColor = new Color(0.92f, 0.92f, 0.92f, 1f);
        slider.colors = colors;
        return slider;
    }

    // 테두리 버튼 ([초기화] [뒤로]) / 채운 버튼 ([적용])
    static Button FrameButton(Transform parent, string name, string label, bool primary)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        var fill = go.GetComponent<Image>();
        fill.sprite = box;
        var border = Img(rt, "Frame", frame, WithAlpha(Gold, 0.5f));
        border.type = Image.Type.Sliced;
        Stretch(border.rectTransform);
        border.raycastTarget = false;
        var text = MakeText(rt, "Label", label, medium, 20, primary ? Hex("#141019") : Gold, TextAnchor.MiddleCenter);
        Stretch(text.rectTransform);

        var button = go.GetComponent<Button>();
        button.transition = Selectable.Transition.None;
        var hc = go.AddComponent<HoverColors>();
        hc.entries = primary
            ? new[] { new HoverColors.Entry { graphic = fill, normal = Gold, hover = GoldLight } }
            : new[]
            {
                new HoverColors.Entry { graphic = fill, normal = WithAlpha(Hex("#0B0F1A"), 0.6f), hover = WithAlpha(Gold, 0.14f) },
                new HoverColors.Entry { graphic = text, normal = Gold, hover = GoldLight },
            };
        fill.color = hc.entries[0].normal;
        return button;
    }

    static void Divider(Transform parent, string name, bool top, float y)
    {
        var line = Img(parent, name, null, WithAlpha(Gold, 0.2f));
        var a = top ? new Vector2(0f, 1f) : Vector2.zero;
        var b = top ? Vector2.one : new Vector2(1f, 0f);
        Place(line.rectTransform, a, b, new Vector2(0f, y), new Vector2(-280f, 1f));
        line.raycastTarget = false;
    }

    // ───────────────────────── 공통 ─────────────────────────

    static readonly Vector2 TopLeft = new Vector2(0f, 1f);
    static readonly Vector2 Center = new Vector2(0.5f, 0.5f);

    public static bool LoadAssets()
    {
        // 이미지를 UI용 Sprite로 설정 (Frame은 9-slice 테두리)
        foreach (var file in new[] { "TitleBackground", "NUMB_Logo", "Gradient_Left", "Gradient_Bottom", "Glow", "Frame", "Box", "Circle" })
        {
            var path = ImageDir + file + ".png";
            if (!(AssetImporter.GetAtPath(path) is TextureImporter ti))
            {
                EditorUtility.DisplayDialog("타이틀 씬 만들기", $"{path}를 찾을 수 없습니다.", "확인");
                return false;
            }
            bool changed = ti.textureType != TextureImporterType.Sprite || ti.mipmapEnabled ||
                           (file == "Frame" && ti.spriteBorder != new Vector4(4, 4, 4, 4));
            if (!changed) continue;
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.mipmapEnabled = false;
            ti.alphaIsTransparency = true;
            ti.wrapMode = TextureWrapMode.Clamp;
            if (file == "Frame") ti.spriteBorder = new Vector4(4, 4, 4, 4);
            if (file == "Frame" || file == "Box") ti.filterMode = FilterMode.Point;
            ti.SaveAndReimport();
        }
        bg = Load("TitleBackground"); logo = Load("NUMB_Logo");
        gradLeft = Load("Gradient_Left"); gradBottom = Load("Gradient_Bottom"); glow = Load("Glow");
        frame = Load("Frame"); box = Load("Box"); circle = Load("Circle");

        regular = AssetDatabase.LoadAssetAtPath<Font>(FontDir + "NotoSerifKR-Regular.ttf");
        medium = AssetDatabase.LoadAssetAtPath<Font>(FontDir + "NotoSerifKR-Medium.ttf");
        semiBold = AssetDatabase.LoadAssetAtPath<Font>(FontDir + "NotoSerifKR-SemiBold.ttf");
        if (regular == null || medium == null || semiBold == null)
        {
            EditorUtility.DisplayDialog("타이틀 씬 만들기", $"{FontDir}에 Noto Serif KR 폰트(Regular/Medium/SemiBold)가 필요합니다.", "확인");
            return false;
        }
        return true;
    }

    static Sprite Load(string file) => AssetDatabase.LoadAssetAtPath<Sprite>(ImageDir + file + ".png");

    // 타이틀 씬을 빌드 씬 목록 맨 앞에 넣어 게임이 타이틀부터 시작하게 함 (기존 씬 순서는 유지)
    static void AddToBuildScenes()
    {
        var scenes = EditorBuildSettings.scenes.Where(s => s.path != ScenePath).ToList();
        scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
        const string desk = "Assets/Scenes/Desk.unity";
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(desk) != null && scenes.All(s => s.path != desk))
            scenes.Add(new EditorBuildSettingsScene(desk, true));
        EditorBuildSettings.scenes = scenes.ToArray();
    }

    static RectTransform Rect(Transform parent, string name)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    static Image Img(Transform parent, string name, Sprite sprite, Color color)
    {
        var img = new GameObject(name, typeof(RectTransform)).AddComponent<Image>();
        img.transform.SetParent(parent, false);
        img.sprite = sprite;
        img.color = color;
        return img;
    }

    static Text MakeText(Transform parent, string name, string content, Font f, int size, Color color, TextAnchor anchor)
    {
        var text = new GameObject(name, typeof(RectTransform)).AddComponent<Text>();
        text.transform.SetParent(parent, false);
        text.font = f;
        text.fontSize = size;
        text.color = color;
        text.alignment = anchor;
        text.text = content;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.raycastTarget = false;
        return text;
    }

    static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = Vector2.zero;
    }

    static void Place(RectTransform rt, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size)
    {
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    static Color WithAlpha(Color c, float a) => new Color(c.r, c.g, c.b, a);

    static Color Hex(string hex) => ColorUtility.TryParseHtmlString(hex, out var c) ? c : Color.magenta;
}
