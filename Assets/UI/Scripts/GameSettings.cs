using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

// 화면 모드·해상도·밝기·볼륨을 PlayerPrefs에 저장하고 게임에 적용한다.
// 게임이 시작되면 저장된 값을 자동으로 불러와 적용하므로, 다른 씬에서 따로 부를 필요는 없다.
public static class GameSettings
{
    public const int DefaultBrightness = 50; // 50 = 원래 밝기
    public const int DefaultVolume = 80;

    public static readonly FullScreenMode[] Modes =
        { FullScreenMode.ExclusiveFullScreen, FullScreenMode.FullScreenWindow, FullScreenMode.Windowed };
    public static readonly string[] ModeNames = { "전체 화면", "테두리 없는 창", "창 모드" };

    const string KeyMode = "NUMB_DisplayMode", KeyWidth = "NUMB_ResWidth", KeyHeight = "NUMB_ResHeight",
                 KeyBrightness = "NUMB_Brightness", KeyVolume = "NUMB_Volume";

    public static FullScreenMode Mode;
    public static int Width, Height, Brightness, Volume;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void ApplyOnStart()
    {
        Load();
        if (PlayerPrefs.HasKey(KeyWidth)) ApplyDisplay(); // 저장한 적이 있을 때만 화면을 바꿈
        ApplyVolume(Volume);
        ApplyBrightness(Brightness);
    }

    public static void Load()
    {
        Mode = (FullScreenMode)PlayerPrefs.GetInt(KeyMode, (int)Screen.fullScreenMode);
        Width = PlayerPrefs.GetInt(KeyWidth, Screen.currentResolution.width);
        Height = PlayerPrefs.GetInt(KeyHeight, Screen.currentResolution.height);
        Brightness = PlayerPrefs.GetInt(KeyBrightness, DefaultBrightness);
        Volume = PlayerPrefs.GetInt(KeyVolume, DefaultVolume);
    }

    public static void Save()
    {
        PlayerPrefs.SetInt(KeyMode, (int)Mode);
        PlayerPrefs.SetInt(KeyWidth, Width);
        PlayerPrefs.SetInt(KeyHeight, Height);
        PlayerPrefs.SetInt(KeyBrightness, Brightness);
        PlayerPrefs.SetInt(KeyVolume, Volume);
        PlayerPrefs.Save();
    }

    // 에디터의 Game 뷰에서는 해상도·화면 모드가 바뀌지 않는다. 빌드한 게임에서 확인할 것.
    public static void ApplyDisplay() => Screen.SetResolution(Width, Height, Mode);

    public static void ApplyVolume(int volume) => AudioListener.volume = volume / 100f;

    public static void ApplyBrightness(int brightness) => BrightnessOverlay.Set(brightness);

    // 모니터가 지원하는 해상도 (가로×세로 중복 제거, 큰 것부터)
    public static List<Vector2Int> Resolutions()
    {
        var list = Screen.resolutions.Select(r => new Vector2Int(r.width, r.height)).Distinct()
            .OrderByDescending(r => r.x).ThenByDescending(r => r.y).ToList();
        var current = new Vector2Int(Width, Height);
        if (!list.Contains(current)) list.Insert(0, current);
        return list;
    }
}

// 화면 전체에 얇은 막을 씌워 밝기를 조절한다. 50보다 낮으면 검은 막, 높으면 흰 막.
// 씬이 바뀌어도 남아 있도록 DontDestroyOnLoad로 둔다.
public static class BrightnessOverlay
{
    static Image image;

    public static void Set(int brightness)
    {
        if (image == null) Create();
        float t = (brightness - GameSettings.DefaultBrightness) / 50f; // -1 ~ 1
        image.color = t < 0f ? new Color(0f, 0f, 0f, -t * 0.6f) : new Color(1f, 1f, 1f, t * 0.15f);
    }

    static void Create()
    {
        var go = new GameObject("BrightnessOverlay");
        Object.DontDestroyOnLoad(go);
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = short.MaxValue; // 모든 UI 위
        var img = new GameObject("Overlay", typeof(RectTransform)).AddComponent<Image>();
        img.transform.SetParent(go.transform, false);
        var rt = img.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.sizeDelta = Vector2.zero;
        img.raycastTarget = false; // 클릭을 막지 않음
        image = img;
    }
}
