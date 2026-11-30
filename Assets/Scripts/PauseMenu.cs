using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// 게임 도중 ESC: 일시 정지 메뉴 (계속하기 / 환경 설정 / 현재 스테이지 다시 시작 / 메인 화면으로).
// 열려 있는 동안 게임은 멈춘다. ESC를 다시 누르면 닫힌다. 환경 설정에서 [뒤로]·ESC로 나오면 이 메뉴로 돌아온다.
public class PauseMenu : MonoBehaviour
{
    public GameObject panel;
    public Button resumeButton, settingsButton, restartButton, titleButton;
    public SettingsMenu settings;
    public DeskFlow flow;
    [Tooltip("[메인 화면으로]를 누르면 불러올 씬")]
    public string titleScene = "Title";
    [Tooltip("[다시 시작]·[메인 화면으로]를 누르면 묻는 확인 창 (NUMB > Add Missing Objects). 비어 있으면 묻지 않고 바로 진행")]
    public GameObject confirmBox;
    public Text confirmText;
    public Button yesButton, noButton;

    static bool open;
    // 일시 정지 메뉴나 설정 화면이 열려 있음 → 게임 쪽 클릭·스페이스(컷씬, 오틸리아 대사)를 무시
    public static bool Blocking => open || SettingsMenu.IsOpen;

    int skipFrame = -1;
    bool leaving;
    Action pending; // 확인 창에서 [예]를 누르면 할 일

    void Awake()
    {
        open = false;
        resumeButton.onClick.AddListener(Close);
        settingsButton.onClick.AddListener(OpenSettings);
        restartButton.onClick.AddListener(() => Ask("현재 스테이지를 처음부터 다시 시작할까요?\n지금 스테이지에서 처리한 내용은 사라집니다.", flow.RestartStage));
        titleButton.onClick.AddListener(() => Ask("메인 화면으로 나갈까요?\n지금까지의 진행은 저장되지 않습니다.", () => SceneFader.Load(titleScene)));
        if (confirmBox != null)
        {
            yesButton.onClick.AddListener(() => { var go = pending; HideConfirm(); Leave(go); });
            noButton.onClick.AddListener(HideConfirm);
            confirmBox.SetActive(false);
        }
        Sound.ClickOn(resumeButton, settingsButton, restartButton, titleButton, yesButton, noButton);
        panel.SetActive(false);
    }

    void Update()
    {
        // 설정 화면이 ESC를 처리하는 중이거나, 설정 화면을 ESC로 막 닫은 프레임이면 무시
        if (leaving || SettingsMenu.IsOpen || Time.frameCount == skipFrame) return;
        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;
        if (confirmBox != null && confirmBox.activeSelf) HideConfirm(); // 확인 창에서 ESC = [아니오]
        else if (panel.activeSelf) Close();
        else Open();
    }

    void Open()
    {
        Time.timeScale = 0f;
        panel.SetActive(true);
        open = true;
    }

    public void Close()
    {
        panel.SetActive(false);
        open = false;
        Time.timeScale = 1f;
        EventSystem.current?.SetSelectedGameObject(null);
    }

    void OpenSettings()
    {
        panel.SetActive(false);
        settings.Open(() => { panel.SetActive(true); skipFrame = Time.frameCount; });
    }

    void Ask(string question, Action yes)
    {
        if (confirmBox == null) { Leave(yes); return; }
        pending = yes;
        confirmText.text = question;
        confirmBox.SetActive(true);
        EventSystem.current?.SetSelectedGameObject(null);
    }

    void HideConfirm()
    {
        confirmBox.SetActive(false);
        pending = null;
    }

    // 씬을 떠남: 메뉴를 연 채로 검게 페이드 (SceneFader가 새 씬에서 시간을 다시 흐르게 함)
    void Leave(Action go)
    {
        leaving = true;
        foreach (var b in new[] { resumeButton, settingsButton, restartButton, titleButton }) b.interactable = false;
        go();
    }
}
