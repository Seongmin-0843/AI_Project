using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

// 메뉴 NUMB > Build Credits Scene: 엔딩 크레딧 씬(Assets/Scenes/Credits.unity)을 처음부터 생성한다 (초기 생성용).
// NUMB 로고 → 금색 선 → 프로그래밍·아트 → 감사 문구·회사 로고 → [타이틀로 돌아가기] 순서로 나타나도록 CreditsSequence에 연결한다.
// 생성 후에는 씬이 기준이다. 위치·문구·나타나는 시간은 씬에서 직접 조정한다.
public static class CreditsSceneBuilder
{
    const string ScenePath = "Assets/Scenes/Credits.unity";
    const string ImageDir = "Assets/UI/Images/";
    const string FontDir = "Assets/Font/Noto_Serif_KR/static/";

    static readonly Color Night = Hex("#05070C");
    static readonly Color GoldLight = Hex("#F3D9AE");
    static readonly Color GoldLabel = Hex("#C9A876");
    static readonly Color Gold = Hex("#E2C08F");
    static readonly Color TextSoft = Hex("#D6CEC0");
    static readonly Color TextMuted = Hex("#9AA3B5");

    static Font regular, medium, semiBold;

    [MenuItem("NUMB/Build Credits Scene", true)]
    static bool CanBuild() => !EditorApplication.isPlayingOrWillChangePlaymode;

    [MenuItem("NUMB/Build Credits Scene")]
    static void Build()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null &&
            !EditorUtility.DisplayDialog("크레딧 씬 다시 만들기",
                $"{ScenePath}가 이미 있습니다.\n다시 만들면 씬에서 직접 조정한 배치와 설정이 모두 사라집니다.\n계속할까요?",
                "다시 만들기", "취소"))
            return;
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        foreach (var f in new[] { "TitleBackground", "NUMB_Logo", "THEO_Logo", "Vignette" })
            if (!MakeSprite(f)) return;
        regular = AssetDatabase.LoadAssetAtPath<Font>(FontDir + "NotoSerifKR-Regular.ttf");
        medium = AssetDatabase.LoadAssetAtPath<Font>(FontDir + "NotoSerifKR-Medium.ttf");
        semiBold = AssetDatabase.LoadAssetAtPath<Font>(FontDir + "NotoSerifKR-SemiBold.ttf");
        if (regular == null || medium == null || semiBold == null)
        {
            EditorUtility.DisplayDialog("크레딧 씬 만들기", $"{FontDir}에 Noto Serif KR 폰트(Regular/Medium/SemiBold)가 필요합니다.", "확인");
            return;
        }

        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var cam = new GameObject("Main Camera") { tag = "MainCamera" }.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Night;

        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        var canvasGo = new GameObject("Canvas");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 1f;
        canvasGo.AddComponent<GraphicRaycaster>();
        var root = canvasGo.transform;

        // 배경: 타이틀 그림을 어둡게 (CreditsSequence가 0 → 0.35로 서서히 밝힘)
        var bgImg = Img(root, "Background", LoadSprite("TitleBackground"), Color.white);
        Stretch(bgImg.rectTransform);
        var fitter = bgImg.gameObject.AddComponent<AspectRatioFitter>();
        fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        fitter.aspectRatio = (float)bgImg.sprite.texture.width / bgImg.sprite.texture.height;
        var bgGroup = bgImg.gameObject.AddComponent<CanvasGroup>();
        bgGroup.alpha = 0f;

        // 가장자리를 어둡게 (가운데는 조금 밝게)
        var vignette = Img(root, "Vignette", LoadSprite("Vignette"), Night);
        Stretch(vignette.rectTransform);

        // 가운데 기둥: 위에서부터 차례로
        var logo = Img(root, "Logo", LoadSprite("NUMB_Logo"), Color.white);
        float logoH = 420f * logo.sprite.texture.height / logo.sprite.texture.width;
        PlaceTop(logo.rectTransform, -200f, new Vector2(420f, logoH));
        var shadow = logo.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.6f);
        shadow.effectDistance = new Vector2(0f, -8f);

        float y = -200f - logoH - 44f;
        var line = Img(root, "Line", null, Gold);
        PlaceTop(line.rectTransform, y, new Vector2(120f, 1f));

        // 프로그래밍 | 아트
        y -= 80f;
        var credits = Rect(root, "Credits");
        PlaceTop(credits, y, new Vector2(841f, 110f));
        var programming = Credit(credits, "Programming", "프로그래밍", "김성민", -210.5f);
        var divider = Img(credits, "Divider", null, new Color(Gold.r, Gold.g, Gold.b, 0.3f));
        Place(divider.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(1f, 0f));
        var art = Credit(credits, "Art", "아트", "정채현", 210.5f);

        // 감사 문구 + 회사 로고
        y -= 110f + 130f;
        var thanks = Rect(root, "Thanks");
        PlaceTop(thanks, y, new Vector2(800f, 120f));
        var thanksText = MakeText(thanks, "Text", "플레이해 주셔서 감사합니다.", regular, 24, TextSoft, TextAnchor.UpperCenter);
        Place(thanksText.rectTransform, new Vector2(0f, 1f), Vector2.one, Vector2.zero, new Vector2(0f, 40f));
        thanksText.rectTransform.pivot = new Vector2(0.5f, 1f);
        var theo = Img(thanks, "TheoLogo", LoadSprite("THEO_Logo"), new Color(1f, 1f, 1f, 0.85f));
        float theoW = 52f * theo.sprite.texture.width / theo.sprite.texture.height;
        Place(theo.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(theoW, 52f));
        theo.rectTransform.pivot = new Vector2(0.5f, 0f);

        // 오른쪽 아래: 타이틀로 돌아가기
        var back = new GameObject("BackButton", typeof(RectTransform), typeof(Image), typeof(Button));
        back.transform.SetParent(root, false);
        var brt = (RectTransform)back.transform;
        Place(brt, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-140f, 64f), new Vector2(280f, 48f));
        brt.pivot = new Vector2(1f, 0f);
        back.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0f);
        var backText = MakeText(brt, "Label", "타이틀로 돌아가기  →", regular, 20, TextMuted, TextAnchor.MiddleRight);
        Stretch(backText.rectTransform);
        var backButton = back.GetComponent<Button>();
        backButton.transition = Selectable.Transition.None;
        back.AddComponent<HoverColors>().entries = new[]
        {
            new HoverColors.Entry { graphic = backText, normal = TextMuted, hover = GoldLight }
        };

        // 연출 연결: 시안과 같은 시간표
        var seq = canvasGo.AddComponent<CreditsSequence>();
        seq.background = bgGroup;
        seq.backButton = backButton;
        seq.steps = new[]
        {
            Step("NUMB 로고", logo.gameObject, 1.0f, 1.6f, 28f, false),
            Step("금색 선", line.gameObject, 2.2f, 1.2f, 0f, true),
            Step("프로그래밍", programming, 3.0f, 1.6f, 28f, false),
            Step("가운데 세로선", divider.gameObject, 2.2f, 1.2f, 0f, false),
            Step("아트", art, 4.6f, 1.6f, 28f, false),
            Step("감사 문구 + 회사 로고", thanks.gameObject, 7.0f, 1.8f, 28f, false),
            Step("타이틀로 돌아가기", back, 9.5f, 1.4f, 28f, false),
        };

        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), ScenePath);
        AddToBuildScenes();
        Debug.Log($"[NUMB] 크레딧 씬 생성 완료: {ScenePath}");
    }

    // 역할(작은 금색) + 이름(큰 글씨) 한 묶음
    static GameObject Credit(RectTransform parent, string name, string role, string person, float x)
    {
        var block = Rect(parent, name);
        Place(block, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(x, 0f), new Vector2(420f, 110f));
        block.pivot = new Vector2(0.5f, 1f);
        var roleText = MakeText(block, "Role", role, medium, 20, GoldLabel, TextAnchor.UpperCenter);
        Place(roleText.rectTransform, new Vector2(0f, 1f), Vector2.one, Vector2.zero, new Vector2(0f, 30f));
        roleText.rectTransform.pivot = new Vector2(0.5f, 1f);
        var nameText = MakeText(block, "Name", person, semiBold, 46, GoldLight, TextAnchor.UpperCenter);
        Place(nameText.rectTransform, new Vector2(0f, 1f), Vector2.one, new Vector2(0f, -48f), new Vector2(0f, 60f));
        nameText.rectTransform.pivot = new Vector2(0.5f, 1f);
        return block.gameObject;
    }

    static CreditsSequence.Step Step(string note, GameObject go, float delay, float duration, float rise, bool drawLine)
    {
        var cg = go.GetComponent<CanvasGroup>();
        if (cg == null) cg = go.AddComponent<CanvasGroup>();
        return new CreditsSequence.Step { note = note, target = cg, delay = delay, duration = duration, rise = rise, drawLine = drawLine };
    }

    static bool MakeSprite(string file)
    {
        var path = ImageDir + file + ".png";
        if (!(AssetImporter.GetAtPath(path) is TextureImporter ti))
        {
            EditorUtility.DisplayDialog("크레딧 씬 만들기", $"{path}를 찾을 수 없습니다.", "확인");
            return false;
        }
        if (ti.textureType == TextureImporterType.Sprite && !ti.mipmapEnabled) return true;
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.mipmapEnabled = false;
        ti.alphaIsTransparency = true;
        ti.wrapMode = TextureWrapMode.Clamp;
        ti.SaveAndReimport();
        return true;
    }

    static Sprite LoadSprite(string file) => AssetDatabase.LoadAssetAtPath<Sprite>(ImageDir + file + ".png");

    // 크레딧 씬을 빌드 씬 목록에 추가 (기존 순서 유지, 맨 뒤에)
    static void AddToBuildScenes()
    {
        var scenes = EditorBuildSettings.scenes.ToList();
        if (scenes.Any(s => s.path == ScenePath)) return;
        scenes.Add(new EditorBuildSettingsScene(ScenePath, true));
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
        img.raycastTarget = false;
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

    // 화면 위쪽 가운데 기준으로 배치 (y는 위에서 아래로 음수)
    static void PlaceTop(RectTransform rt, float y, Vector2 size)
    {
        Place(rt, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, y), size);
        rt.pivot = new Vector2(0.5f, 1f);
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

    static Color Hex(string hex) => ColorUtility.TryParseHtmlString(hex, out var c) ? c : Color.magenta;
}
