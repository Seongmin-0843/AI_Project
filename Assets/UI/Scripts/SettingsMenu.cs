using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// 설정 화면: 화면 모드 / 해상도 / 밝기 / 볼륨.
// 밝기·볼륨은 움직이는 즉시 미리 보여 주고, [적용]을 눌러야 저장된다.
// [뒤로]나 ESC로 나가면 저장하지 않은 변경은 되돌린다.
public class SettingsMenu : MonoBehaviour
{
    public GameObject panel;
    public OptionSelector displayMode, resolution;
    public Slider brightness, volume;
    public Text brightnessValue, volumeValue;
    public Button resetButton, backButton, applyButton;
    // 설정 화면이 열려 있으면 게임 쪽 클릭·스페이스(컷씬, 오틸리아 대사)를 무시한다 (PauseMenu.Blocking)
    public static bool IsOpen;

    List<Vector2Int> resolutions = new List<Vector2Int>();
    Action onClosed;

    void Awake()
    {
        IsOpen = false;
        brightness.onValueChanged.AddListener(v =>
        {
            brightnessValue.text = ((int)v).ToString();
            GameSettings.ApplyBrightness((int)v);
        });
        volume.onValueChanged.AddListener(v =>
        {
            volumeValue.text = ((int)v).ToString();
            GameSettings.ApplyVolume((int)v);
        });
        resetButton.onClick.AddListener(ResetToDefaults);
        backButton.onClick.AddListener(Back);
        applyButton.onClick.AddListener(Apply);
        Sound.ClickOn(resetButton, backButton, applyButton,
                      displayMode.prevButton, displayMode.nextButton, resolution.prevButton, resolution.nextButton);
        panel.SetActive(false);
    }

    void Update()
    {
        if (!panel.activeSelf) return;
        bool back = (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) ||
                    (Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame);
        if (back) Back();
    }

    public void Open(Action closed = null)
    {
        onClosed = closed;
        GameSettings.Load();
        Show(GameSettings.Mode, new Vector2Int(GameSettings.Width, GameSettings.Height),
             GameSettings.Brightness, GameSettings.Volume);
        panel.SetActive(true);
        IsOpen = true;
    }

    void Show(FullScreenMode mode, Vector2Int size, int bright, int vol)
    {
        int modeIndex = Array.IndexOf(GameSettings.Modes, mode);
        displayMode.SetOptions(GameSettings.ModeNames, modeIndex < 0 ? 1 : modeIndex);

        resolutions = GameSettings.Resolutions();
        var names = new string[resolutions.Count];
        for (int i = 0; i < names.Length; i++) names[i] = $"{resolutions[i].x} × {resolutions[i].y}";
        resolution.SetOptions(names, Mathf.Max(0, resolutions.IndexOf(size)));

        brightness.value = bright;
        volume.value = vol;
        brightnessValue.text = bright.ToString();
        volumeValue.text = vol.ToString();
    }

    // 기본값으로 화면의 값만 바꾼다. 저장은 [적용]을 눌러야 된다.
    public void ResetToDefaults()
    {
        var native = new Vector2Int(Screen.currentResolution.width, Screen.currentResolution.height);
        Show(FullScreenMode.FullScreenWindow, native, GameSettings.DefaultBrightness, GameSettings.DefaultVolume);
    }

    public void Apply()
    {
        GameSettings.Mode = GameSettings.Modes[displayMode.Index];
        var size = resolutions[resolution.Index];
        GameSettings.Width = size.x;
        GameSettings.Height = size.y;
        GameSettings.Brightness = (int)brightness.value;
        GameSettings.Volume = (int)volume.value;
        GameSettings.Save();
        GameSettings.ApplyDisplay();
        GameSettings.ApplyBrightness(GameSettings.Brightness);
        GameSettings.ApplyVolume(GameSettings.Volume);
    }

    public void Back()
    {
        // 미리 보기로 바뀐 밝기·볼륨을 저장된 값으로 되돌림
        GameSettings.Load();
        GameSettings.ApplyBrightness(GameSettings.Brightness);
        GameSettings.ApplyVolume(GameSettings.Volume);
        EventSystem.current?.SetSelectedGameObject(null);
        panel.SetActive(false);
        IsOpen = false;
        onClosed?.Invoke();
        onClosed = null;
    }
}
